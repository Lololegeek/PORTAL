using System.Runtime.CompilerServices;
using Lua;

namespace Portal.Runtime.Lua.Limits;

/// <summary>Charges the budget at regular intervals. Coroutines inherit the hook.</summary>
internal static class InstructionHook
{
    /// <summary>The number of instructions between two checks.</summary>
    public const int Interval = 100;

    public static void Attach(LuaState state, Func<ExecutionBudget?> getBudget)
    {
        var hook = new LuaFunction("portal_instruction_hook", (context, _) =>
        {
            getBudget()?.Charge(Interval);

            // Throws before recursion through engine frames can overflow the CLR stack and kill the process.
            RuntimeHelpers.EnsureSufficientExecutionStack();
            return new(context.Return());
        });
        state.SetHook(hook, string.Empty, Interval);
    }
}
