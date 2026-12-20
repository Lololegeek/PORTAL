namespace Portal.Runtime.Tests;

public sealed class SandboxTests
{
    [Theory]
    [InlineData("io")]
    [InlineData("package")]
    [InlineData("require")]
    [InlineData("dofile")]
    [InlineData("loadfile")]
    [InlineData("load")]
    [InlineData("loadstring")]
    [InlineData("collectgarbage")]
    [InlineData("os.execute")]
    [InlineData("os.exit")]
    [InlineData("os.getenv")]
    [InlineData("os.remove")]
    [InlineData("os.rename")]
    [InlineData("os.tmpname")]
    [InlineData("string.dump")]
    public void Dangerous_function_is_absent(string name)
    {
        Assert.Equal(["nil"], RuntimeFixture.Run($"print({name})").Output);
    }

    [Fact]
    public void Calling_a_forbidden_library_fails()
    {
        var result = RuntimeFixture.Run("io.open('secrets.txt')");

        Assert.Contains("global 'io'", result.Error?.Message, StringComparison.Ordinal);
    }

    /// <summary>Fails when an engine upgrade adds a member, so that someone reviews it.</summary>
    [Fact]
    public void Global_environment_contains_only_reviewed_members()
    {
        const string Source = """
            local names = {}
            for name, value in pairs(_G) do
                names[#names + 1] = name
                if type(value) == "table" and name ~= "_G" then
                    for member in pairs(value) do names[#names + 1] = name .. "." .. member end
                end
            end
            table.sort(names)
            print(table.concat(names, " "))
            """;

        const string Expected =
            "_G _VERSION assert coroutine coroutine.create coroutine.resume coroutine.running coroutine.status "
            + "coroutine.wrap coroutine.yield debug debug.getinfo debug.traceback error getmetatable ipairs math math.abs math.acos math.asin math.atan "
            + "math.atan2 math.ceil math.cos math.cosh math.deg math.exp math.floor math.fmod math.frexp math.huge "
            + "math.ldexp math.log math.log10 math.max math.min math.modf math.pi math.pow math.rad math.random "
            + "math.randomseed math.sin math.sinh math.sqrt math.tan math.tanh next os os.clock os.date os.difftime "
            + "os.time pairs pcall print rawequal rawget rawset select setmetatable string string.byte string.char "
            + "string.find string.format string.gmatch string.gsub string.len string.lower string.match string.rep "
            + "string.reverse string.sub string.upper table table.concat table.insert table.remove table.sort "
            + "tonumber tostring type unpack xpcall";
        Assert.Equal([Expected], RuntimeFixture.Run(Source).Output);
    }

    /// <summary>Scripts may inspect the stack, but nothing that changes it or reads the host.</summary>
    [Fact]
    public void Debug_library_keeps_only_getinfo_and_traceback()
    {
        Assert.Equal(["getinfo\ttraceback"], RuntimeFixture.Run(
            "local names = {} for name in pairs(debug) do names[#names + 1] = name end table.sort(names) print(table.concat(names, '\\t'))")
            .ThrowIfFailed().Output);
    }

    [Fact]
    public void Lua_51_unpack_is_available()
    {
        Assert.Equal(["1\t2"], RuntimeFixture.Run("print(unpack({1, 2}))").Output);
    }
}
