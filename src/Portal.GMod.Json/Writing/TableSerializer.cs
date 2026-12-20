using Portal.GMod.Types.Angles;
using Portal.GMod.Types.Vectors;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Json.Writing;

/// <summary>Converts one Lua table to JSON. Metamethods do not run.</summary>
internal sealed class TableSerializer(ILuaExecutionContext context, bool indented)
{
    private readonly JsonTextWriter _writer = new(indented);

    /// <summary>The tables being written, from the root to the current one.</summary>
    private readonly HashSet<ILuaTable> _ancestors = [];

    /// <summary>Returns the JSON as a Lua byte string.</summary>
    /// <exception cref="LuaExecutionException">The table contains itself or is nested too deeply.</exception>
    public string Serialize(ILuaTable table)
    {
        WriteTable(table);
        return _writer.ToString();
    }

    private void WriteTable(ILuaTable table)
    {
        if (!_ancestors.Add(table))
        {
            throw new LuaExecutionException(
                LuaErrorKind.Runtime,
                "attempt to serialize structure with cyclic reference");
        }

        if (_ancestors.Count > JsonLibrary.MaxDepth)
        {
            throw new LuaExecutionException(
                LuaErrorKind.Runtime,
                $"attempt to serialize structure nested more than {JsonLibrary.MaxDepth} levels deep");
        }

        var entries = table.Entries.Where(entry => IsSupported(entry.Value)).ToList();
        if (TryOrderAsSequence(entries, out var sequence))
        {
            WriteArray(sequence);
        }
        else
        {
            WriteObject(entries);
        }

        _ancestors.Remove(table);
    }

    private void WriteArray(ScriptValue[] values)
    {
        _writer.BeginArray();
        foreach (var value in values)
        {
            _writer.BeginItem();
            WriteValue(value);
        }

        _writer.EndArray();
    }

    private void WriteObject(List<KeyValuePair<ScriptValue, ScriptValue>> entries)
    {
        // A table whose keys cannot be written counts as empty, and Garry's Mod writes empty tables as arrays.
        var members = entries
            .Select(entry => (Name: JsonKey.Format(entry.Key), entry.Value))
            .Where(member => member.Name is not null)
            .ToList();
        if (members.Count == 0)
        {
            WriteArray([]);
            return;
        }

        _writer.BeginObject();
        foreach (var (name, value) in members)
        {
            _writer.BeginItem();
            _writer.WriteName(name!);
            WriteValue(value);
        }

        _writer.EndObject();
    }

    private void WriteValue(ScriptValue value)
    {
        // One table can appear many times, so the output can be far larger than the input.
        context.Charge(1);

        if (value.TryGetTable(out var table))
        {
            WriteTable(table);
        }
        else if (value.TryGetByteString(out var text))
        {
            context.Charge(text.Length / 64);
            _writer.WriteString(text);
        }
        else if (value.TryGetNumber(out var number))
        {
            _writer.WriteRaw(JsonNumber.Format(number));
        }
        else if (value.TryGetHostObject<VectorValue>(out var vector))
        {
            _writer.WriteString(GeometryText.Format('[', vector.Components, ']'));
        }
        else if (value.TryGetHostObject<AngleValue>(out var angle))
        {
            _writer.WriteString(GeometryText.Format('{', angle.Components, '}'));
        }
        else
        {
            _writer.WriteRaw(value.IsTruthy ? "true" : "false");
        }
    }

    /// <summary>Whether JSON can hold the value. Garry's Mod skips the others.</summary>
    private static bool IsSupported(ScriptValue value) => value.Kind switch
    {
        ScriptValueKind.Boolean or ScriptValueKind.Number or ScriptValueKind.String or ScriptValueKind.Table => true,
        _ => value.TryGetHostObject<VectorValue>(out _) || value.TryGetHostObject<AngleValue>(out _),
    };

    /// <summary>Sorts the values when the keys are exactly 1 to n.</summary>
    private static bool TryOrderAsSequence(
        List<KeyValuePair<ScriptValue, ScriptValue>> entries,
        out ScriptValue[] sequence)
    {
        sequence = new ScriptValue[entries.Count];
        foreach (var (key, value) in entries)
        {
            if (!key.TryGetNumber(out var index)
                || index < 1
                || index > sequence.Length
                || index != Math.Floor(index))
            {
                return false;
            }

            sequence[(int)index - 1] = value;
        }

        return true;
    }
}
