using Lua;
using Lua.CodeAnalysis;
using Lua.Runtime;
using Portal.Runtime.Abstractions;

namespace Portal.Runtime.Lua.Engine;

/// <summary>
/// Works around a defect of Lua-CSharp 0.5.8. Where all variable arguments are used (<c>f(...)</c>, <c>{...}</c>,
/// <c>return ...</c>), the engine does not lower the top of its stack, so values left by earlier statements follow
/// the arguments. Calling a function without results right before lowers the top to the correct position.
/// </summary>
internal static class OpenVarArgRepair
{
    /// <summary>The instructions inserted before the faulty one: load the function, then call it.</summary>
    private const int InsertedCount = 2;

    private static readonly LuaFunction _lowerTop = new("(lower top)", (context, _) => new(context.Return()));

    /// <summary>Returns a repaired copy of a compiled function, or the same one if it needs no repair.</summary>
    /// <param name="prototype">The compiled function.</param>
    public static Prototype Apply(Prototype prototype)
    {
        var children = prototype.ChildPrototypes.ToArray();
        var hasChangedChild = false;
        for (var i = 0; i < children.Length; i++)
        {
            var repaired = Apply(children[i]);
            hasChangedChild |= !ReferenceEquals(repaired, children[i]);
            children[i] = repaired;
        }

        var positions = MapPositions(prototype.Code);
        if (positions[^1] == prototype.Code.Length && !hasChangedChild)
        {
            return prototype;
        }

        var lines = new int[positions[^1]];
        for (var i = 0; i < prototype.LineInfo.Length; i++)
        {
            lines.AsSpan(positions[i]..positions[i + 1]).Fill(prototype.LineInfo[i]);
        }

        var variables = prototype.LocalVariables.ToArray();
        for (var i = 0; i < variables.Length; i++)
        {
            variables[i].StartPc = positions[variables[i].StartPc];
            variables[i].EndPc = positions[variables[i].EndPc];
        }

        return new Prototype(
            prototype.ChunkName,
            prototype.LineDefined,
            prototype.LastLineDefined,
            prototype.ParameterCount,
            prototype.MaxStackSize,
            prototype.HasVariableArguments,
            [.. prototype.Constants, _lowerTop],
            RewriteCode(prototype.Code, positions, prototype.Constants.Length),
            children,
            lines,
            variables,
            prototype.UpValues.ToArray());
    }

    /// <summary>Finds the new position of each instruction. The last entry is the new length.</summary>
    private static int[] MapPositions(ReadOnlySpan<Instruction> code)
    {
        var positions = new int[code.Length + 1];
        for (var i = 0; i < code.Length; i++)
        {
            positions[i + 1] = positions[i] + 1 + (IsOpenVarArg(code[i]) ? InsertedCount : 0);
        }

        return positions;
    }

    private static Instruction[] RewriteCode(ReadOnlySpan<Instruction> code, int[] positions, int functionConstant)
    {
        var output = new Instruction[positions[^1]];
        for (var i = 0; i < code.Length; i++)
        {
            var instruction = code[i];
            var position = positions[i];
            if (IsOpenVarArg(instruction))
            {
                if (functionConstant > Instruction.MaxArgBx)
                {
                    throw new LuaExecutionException(LuaErrorKind.Syntax, "function has too many constants");
                }

                output[position] = Instruction.CreateABx(OpCode.LoadK, instruction.A, functionConstant);
                output[position + 1] = Instruction.CreateABC(OpCode.Call, instruction.A, 1, 1);
                position += InsertedCount;
            }
            else if (instruction.OpCode is OpCode.Jmp or OpCode.ForLoop or OpCode.ForPrep or OpCode.TForLoop)
            {
                // Jumps are relative to the instruction that follows them.
                var target = positions[i + 1 + instruction.SBx];
                instruction = Instruction.CreateABx(
                    instruction.OpCode,
                    instruction.A,
                    target - (position + 1) + Instruction.MaxArgSBx);
            }

            output[position] = instruction;
        }

        return output;
    }

    private static bool IsOpenVarArg(Instruction instruction) =>
        instruction.OpCode == OpCode.VarArg && instruction.B == 0;
}
