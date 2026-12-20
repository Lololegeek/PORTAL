using Portal.Runtime.Abstractions;
using Portal.Runtime.Lua;

namespace Portal.Runtime.Tests;

public sealed class TableEntriesTests
{
    [Fact]
    public void Entries_list_every_key_without_holes()
    {
        using var runtime = new LuaRuntimeFactory().Create(new LuaRuntimeOptions());

        var result = runtime.Run("test.lua", "local t = {10, 20, 30, x = true, y = 1} t[2] = nil t.y = nil return t");

        Assert.True(result.ReturnValues[0].TryGetTable(out var table));
        Assert.Equal(
            [
                new(ScriptValue.FromNumber(1), ScriptValue.FromNumber(10)),
                new(ScriptValue.FromNumber(3), ScriptValue.FromNumber(30)),
                new(ScriptValue.FromText("x"), ScriptValue.FromBoolean(true)),
            ],
            table.Entries);
    }
}
