using Portal.Runtime.Abstractions;

namespace Portal.Runtime.Tests;

public sealed class RuntimeLifecycleTests
{
    [Fact]
    public void Scripts_of_one_runtime_share_globals()
    {
        using var runtime = RuntimeFixture.Create();
        runtime.Run("a.lua", "shared = 42");

        Assert.Equal(["42"], runtime.Run("b.lua", "print(shared)").Output);
    }

    [Fact]
    public void Runtimes_are_isolated_from_each_other()
    {
        using var first = RuntimeFixture.Create();
        using var second = RuntimeFixture.Create();

        first.Run("a.lua", "secret = 1; string.len = nil; getmetatable('').injected = true");

        var result = second.Run("b.lua", "print(secret, string.len('abc'), getmetatable('').injected)");
        Assert.Equal(["nil\t3\tnil"], result.Output);
    }

    [Fact]
    public void Reset_clears_globals_and_unloads_scripts()
    {
        using var runtime = RuntimeFixture.Create();
        var script = runtime.LoadScript("a.lua", "value = 1");
        script.Execute();

        runtime.Reset();

        Assert.False(script.IsLoaded);
        Assert.Empty(runtime.Scripts);
        Assert.Throws<InvalidOperationException>(() => script.Execute());
        Assert.Equal(["nil"], runtime.Run("b.lua", "print(value)").Output);
    }

    [Fact]
    public void Reset_reinstalls_libraries()
    {
        using var runtime = RuntimeFixture.Create(
            null,
            new DelegateLibrary(context => context.Register("host.answer", _ => [ScriptValue.FromNumber(42)])));
        runtime.Run("a.lua", "host = nil");

        runtime.Reset();

        Assert.Equal(["42"], runtime.Run("b.lua", "print(host.answer())").Output);
    }

    [Fact]
    public void Script_can_run_several_times_until_it_is_unloaded()
    {
        using var runtime = RuntimeFixture.Create();
        var script = runtime.LoadScript("a.lua", "count = (count or 0) + 1 print(count)");

        Assert.Equal(["1"], script.Execute().Output);
        Assert.Equal(["2"], script.Execute().Output);

        script.Unload();
        script.Unload();

        Assert.Empty(runtime.Scripts);
        Assert.Throws<InvalidOperationException>(() => script.Execute());
    }

    [Fact]
    public void Disposed_runtime_refuses_to_work()
    {
        var runtime = RuntimeFixture.Create();
        runtime.Dispose();
        runtime.Dispose();

        Assert.Equal(LuaRuntimeState.Disposed, runtime.State);
        Assert.Throws<ObjectDisposedException>(() => runtime.LoadScript("a.lua", ""));
        Assert.Throws<ObjectDisposedException>(runtime.Reset);
    }

    [Fact]
    public void Runtime_cannot_be_changed_from_inside_an_execution()
    {
        using var runtime = RuntimeFixture.Create();

        runtime.Execute(() =>
        {
            Assert.Throws<InvalidOperationException>(runtime.Reset);
            Assert.Throws<InvalidOperationException>(() => runtime.LoadScript("a.lua", ""));
        }).ThrowIfFailed();

        Assert.Equal(LuaRuntimeState.Ready, runtime.State);
    }

    [Fact]
    public void Host_bug_escapes_and_faults_the_runtime()
    {
        using var runtime = RuntimeFixture.Create();

        Assert.Throws<FormatException>(() => runtime.Execute(() => throw new FormatException()));

        Assert.Equal(LuaRuntimeState.Faulted, runtime.State);
    }

    [Fact]
    public void Invalid_limits_are_rejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => RuntimeFixture.Create(new LuaExecutionLimits { MaxInstructions = 0 }));
    }
}
