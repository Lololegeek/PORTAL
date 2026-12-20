using Portal.Runtime.Abstractions;

namespace Portal.Runtime.Tests;

internal sealed class DelegateLibrary(Action<ILuaExecutionContext> install) : ILuaLibrary
{
    public void Install(ILuaExecutionContext context) => install(context);
}
