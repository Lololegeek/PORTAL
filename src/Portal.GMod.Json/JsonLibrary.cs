using Portal.GMod.Json.Reading;
using Portal.GMod.Json.Writing;
using Portal.GMod.Types;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Json;

/// <summary>Provides <c>util.TableToJSON</c> and <c>util.JSONToTable</c>.</summary>
/// <param name="geometry">Creates the vectors and angles found in JSON text.</param>
public sealed class JsonLibrary(GeometryLibrary geometry) : ILuaLibrary
{
    /// <summary>The deepest nesting either function accepts. It protects the stack of the process.</summary>
    internal const int MaxDepth = 512;

    /// <inheritdoc />
    public void Install(ILuaExecutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        context.Register("util.TableToJSON", arguments =>
        {
            if (!arguments[0].TryGetTable(out var table))
            {
                throw arguments.BadArgument(0, "table");
            }

            var json = new TableSerializer(context, arguments[1].IsTruthy).Serialize(table);
            return [ScriptValue.FromByteString(json)];
        });
        context.Register("util.JSONToTable", arguments =>
        {
            var options = new JsonReadOptions(
                IgnoreLimits: arguments[1].IsTruthy,
                IgnoreConversions: arguments[2].IsTruthy);
            var table = new TableDeserializer(context, geometry, options).Deserialize(arguments.GetString(0));
            return [table is null ? ScriptValue.Nil : ScriptValue.FromTable(table)];
        });
    }
}
