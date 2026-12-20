using Portal.Runtime.Abstractions;

namespace Portal.GMod.Tests.Hooks;

public sealed class HookLibraryTests
{
    [Fact]
    public void Hook_receives_the_arguments()
    {
        Assert.Equal(["1\tnil\tx"], GModFixture.Output("hook.Add('E', 'a', print) hook.Run('E', 1, nil, 'x')"));
    }

    [Fact]
    public void Hooks_run_in_insertion_order_and_replacement_keeps_the_position()
    {
        const string Source = """
            for _, id in ipairs({ "z", "a", "m" }) do hook.Add("E", id, function() print(id) end) end
            hook.Add("E", "a", function() print("a2") end)
            hook.Run("E")
            """;

        Assert.Equal(["z", "a2", "m"], GModFixture.Output(Source));
    }

    [Fact]
    public void Removed_hook_no_longer_runs()
    {
        Assert.Empty(GModFixture.Output(
            "hook.Add('E', 'a', print) hook.Remove('E', 'a') hook.Remove('E', 'a') hook.Remove('X', 'a') hook.Run('E')"));
    }

    [Fact]
    public void First_non_nil_result_stops_the_event()
    {
        const string Source = """
            hook.Add("E", "a", function() return nil, "ignored" end)
            hook.Add("E", "b", function() return false, 2, 3, 4, 5, 6, 7 end)
            hook.Add("E", "c", function() print("unreachable") end)
            print(hook.Run("E"))
            """;

        Assert.Equal(["false\t2\t3\t4\t5\t6"], GModFixture.Output(Source));
    }

    [Fact]
    public void Gamemode_function_runs_when_no_hook_returns()
    {
        const string Source = """
            local gm = { name = "sandbox", E = function(self, x) return self.name .. x end }
            print(hook.Call("E", gm, 1))
            print(hook.Run("E", 2))
            GAMEMODE = gm
            print(hook.Run("E", 3))
            hook.Add("E", "a", function() return "hook" end)
            print(hook.Run("E", 4))
            """;

        Assert.Equal(["sandbox1", "", "sandbox3", "hook"], GModFixture.Output(Source));
    }

    [Fact]
    public void Object_identifier_is_passed_first_and_removed_once_invalid()
    {
        const string Source = """
            local object = { valid = true }
            function object:IsValid() return self.valid end
            hook.Add("E", object, function(self, x) print(self == object, x) end)
            hook.Run("E", 1)
            object.valid = false
            hook.Run("E", 2)
            print(next(hook.GetTable()))
            """;

        Assert.Equal(["true\t1", "nil"], GModFixture.Output(Source));
    }

    [Fact]
    public void Callbacks_may_change_hooks_during_an_event()
    {
        const string Source = """
            hook.Add("E", "a", function()
                print("a")
                hook.Remove("E", "a")
                hook.Remove("E", "b")
                hook.Add("E", "new", function() print("new") end)
            end)
            hook.Add("E", "b", function() print("b") end)
            hook.Add("E", "c", function() print("c") end)
            hook.Run("E")
            print("--")
            hook.Run("E")
            """;

        Assert.Equal(["a", "c", "--", "c", "new"], GModFixture.Output(Source));
    }

    [Fact]
    public void GetTable_lists_hooks_by_event_and_identifier()
    {
        Assert.Equal(["true"], GModFixture.Output("hook.Add('E', 'a', print) print(hook.GetTable().E.a == print)"));
    }

    [Theory]
    [InlineData("hook.Add(1, 'a', print)", "#1")]
    [InlineData("hook.Add('E', 1, print)", "#2")]
    [InlineData("hook.Add('E', {}, print)", "#2")]
    [InlineData("hook.Add('E', 'a', 'print')", "#3")]
    [InlineData("hook.Remove('E')", "#2")]
    public void Bad_arguments_are_reported_without_stopping_the_script(string call, string argument)
    {
        using var fixture = new GModFixture();

        var result = fixture.Run($"{call} print('continues')");

        Assert.Equal(LuaExecutionStatus.Completed, result.Status);
        Assert.Equal(["continues"], result.Output);
        var error = Assert.Single(result.NonFatalErrors);
        Assert.StartsWith($"test.lua:1: bad argument {argument}", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Error_in_a_hook_reaches_the_caller()
    {
        Assert.Equal(
            ["false\ttest.lua:1: boom"],
            GModFixture.Output("hook.Add('E', 'a', function() error('boom') end) print(pcall(hook.Run, 'E'))"));
    }

    [Fact]
    public void Unloading_a_script_removes_only_its_hooks()
    {
        using var fixture = new GModFixture();
        var addon = fixture.Runtime.LoadScript("addon.lua", """
            hook.Add("E", "addon", function()
                print("addon")
                hook.Add("E", "late", function() print("late") end)
            end)
            """);
        addon.Execute();
        fixture.Run("hook.Add('E', 'other', function() print('other') end) hook.Run('E')");

        addon.Unload();

        Assert.Equal(["other"], fixture.Run("hook.Run('E')").Output);
    }

    [Fact]
    public void Reset_removes_every_hook()
    {
        using var fixture = new GModFixture();
        fixture.Run("hook.Add('E', 'a', print)");

        fixture.Runtime.Reset();

        Assert.Empty(fixture.Environment.Hooks.EventNames);
    }
}
