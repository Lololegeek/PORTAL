using Portal.GMod.Entities.Networking;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Entities.Libraries;

/// <summary>Provides the network variables of the server, such as <c>SetGlobalInt</c>.</summary>
internal sealed class GlobalVariableFunctions(
    NetworkTypes types,
    NetworkVariables variables,
    NetworkVariables variables2) : ILuaLibrary
{
    public void Install(ILuaExecutionContext context)
    {
        InstallFamily(context, "Global", variables);
        InstallFamily(context, "Global2", variables2);
    }

    private void InstallFamily(ILuaExecutionContext context, string prefix, NetworkVariables store)
    {
        foreach (var type in types.All.Append(types.Any))
        {
            context.Register($"Get{prefix}{type.Name}", arguments => [types.Read(store, type, arguments, 0)]);
            context.Register($"Set{prefix}{type.Name}", arguments =>
            {
                store.Set(arguments.GetString(0), types.Copy(type.Read(arguments, 1)));
                return [];
            });
        }
    }
}
