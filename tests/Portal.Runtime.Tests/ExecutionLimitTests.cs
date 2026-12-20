using Portal.Runtime.Abstractions;

namespace Portal.Runtime.Tests;

public sealed class ExecutionLimitTests
{
    private static readonly LuaExecutionLimits _limits = new() { MaxInstructions = 100_000 };

    [Theory]
    [InlineData("while true do end")]
    [InlineData("while true do pcall(function() while true do end end) end")]
    [InlineData("while true do xpcall(function() while true do end end, function() while true do end end) end")]
    [InlineData("while true do coroutine.resume(coroutine.create(function() while true do end end)) end")]
    [InlineData("local f = coroutine.wrap(function() while true do coroutine.yield() end end) while true do f() end")]
    [InlineData("table.sort({3, 2, 1}, function() while true do end end)")]
    [InlineData("string.gsub('abc', '.', function() while true do end end)")]
    [InlineData("print(setmetatable({}, { __tostring = function() while true do end end }))")]
    [InlineData("return setmetatable({}, { __index = function() while true do end end }).x")]
    public void Infinite_loop_is_stopped_wherever_it_runs(string source)
    {
        var result = RuntimeFixture.Run(source, _limits);

        Assert.Equal(LuaExecutionStatus.LimitExceeded, result.Status);
        Assert.Equal(LuaErrorKind.LimitExceeded, result.Error?.Kind);
        Assert.Contains("instruction limit", result.Error?.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Time_limit_stops_a_script()
    {
        var limits = new LuaExecutionLimits
        {
            MaxDuration = TimeSpan.FromMilliseconds(50),
            MaxInstructions = long.MaxValue,
        };

        var result = RuntimeFixture.Run("while true do end", limits);

        Assert.Contains("time limit", result.Error?.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Allocation_limit_stops_a_script()
    {
        var limits = new LuaExecutionLimits { MaxAllocatedBytes = 10 * 1024 * 1024 };

        var result = RuntimeFixture.Run("local t = {} for i = 1, 1e7 do t[i] = { i } end", limits);

        Assert.Contains("allocation limit", result.Error?.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Output_limit_stops_a_script_and_cannot_be_caught()
    {
        var limits = new LuaExecutionLimits { MaxOutputCharacters = 100 };

        var result = RuntimeFixture.Run("while true do pcall(print, 'some text') end", limits);

        Assert.Contains("output limit", result.Error?.Message, StringComparison.Ordinal);
        Assert.Equal(10, result.Output.Count);
    }

    [Fact]
    public void String_rep_refuses_huge_results()
    {
        var result = RuntimeFixture.Run("return ('x'):rep(3, '-'), (pcall(string.rep, 'x', 1e12))");

        Assert.Equal([ScriptValue.FromText("x-x-x"), ScriptValue.FromBoolean(false)], result.ReturnValues);
    }

    [Fact]
    public void Oversized_source_is_rejected()
    {
        var result = RuntimeFixture.Run("return 12345", new LuaExecutionLimits { MaxSourceLength = 5 });

        Assert.Equal(LuaErrorKind.Syntax, result.Error?.Kind);
    }

    [Theory]
    [InlineData("local function f() return (f()) end f()")]
    [InlineData("local t = setmetatable({}, { __index = function(t, k) return t[k + 1] end }) return t[1]")]
    [InlineData("local t = setmetatable({}, { __tostring = function(t) print(t) end }) print(t)")]
    public void Runaway_recursion_is_an_error_instead_of_a_crash(string source)
    {
        var result = RuntimeFixture.Run(source);

        Assert.Equal(LuaExecutionStatus.Failed, result.Status);
        Assert.Contains("stack overflow", result.Error?.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Faulted_runtime_must_be_reset()
    {
        using var runtime = RuntimeFixture.Create(_limits);
        runtime.Run("a.lua", "while true do end");

        Assert.Equal(LuaRuntimeState.Faulted, runtime.State);
        Assert.Throws<InvalidOperationException>(() => runtime.LoadScript("b.lua", ""));

        runtime.Reset();

        Assert.True(runtime.Run("b.lua", "return 1").IsSuccess);
    }

    [Fact]
    public void Each_execution_gets_a_fresh_budget()
    {
        using var runtime = RuntimeFixture.Create(_limits);
        var script = runtime.LoadScript("a.lua", "for i = 1, 60000 do end");

        Assert.True(script.Execute().IsSuccess);
        Assert.True(script.Execute().IsSuccess);
    }
}
