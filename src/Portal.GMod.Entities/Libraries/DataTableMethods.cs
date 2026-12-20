using System.Globalization;
using Portal.GMod.Entities.Networking;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Entities.Libraries;

/// <summary>Provides the numbered variables behind <c>NetworkVar</c>, such as <c>SetDTInt</c>.</summary>
internal sealed class DataTableMethods(EntityTypes types, NetworkTypes networkTypes) : ILuaLibrary
{
    private const int StringSlots = 4;
    private const int OtherSlots = 32;

    public void Install(ILuaExecutionContext context)
    {
        foreach (var type in networkTypes.All)
        {
            types.AddMethod($"GetDT{type.Name}", (entity, arguments) =>
            {
                var value = entity.DataTable.Get(GetKey(type, arguments));
                return [value.IsNil ? type.CreateDefault() : networkTypes.Copy(value)];
            });
            types.AddMethod($"SetDT{type.Name}", (entity, arguments) =>
            {
                var value = networkTypes.Copy(type.Read(arguments, 2));
                if (type.Name == "Int" && value.TryGetNumber(out var number))
                {
                    value = ScriptValue.FromNumber(EngineInteger.From(number));
                }

                entity.DataTable.Set(GetKey(type, arguments), value);
                return [];
            });
        }
    }

    private static string GetKey(NetworkType type, HostCallArguments arguments)
    {
        var count = type.Name == "String" ? StringSlots : OtherSlots;
        var slot = arguments.GetNumber(1);
        return slot >= 0 && slot < count
            ? string.Create(CultureInfo.InvariantCulture, $"{type.Name}{(int)slot}")
            : throw arguments.BadArgument(1, $"slot from 0 to {count - 1}");
    }
}
