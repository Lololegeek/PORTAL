using Portal.Runtime.Abstractions;

namespace Portal.Runtime.Tests;

public sealed class UserDataTests
{
    [Fact]
    public void Host_object_survives_a_round_trip_through_lua()
    {
        var host = new object();
        object? received = null;
        using var runtime = RuntimeFixture.Create(null, new DelegateLibrary(context =>
        {
            var value = context.CreateUserData(host, context.CreateTable());
            context.Register("create", _ => [value]);
            context.Register("accept", arguments =>
            {
                arguments[0].TryGetHostObject(out received);
                return [];
            });
        }));

        var result = runtime.Run("test.lua", "local value = create() accept(value) return type(value), value == create()");

        Assert.Equal(
            [ScriptValue.FromText("userdata"), ScriptValue.FromBoolean(true)],
            result.ThrowIfFailed().ReturnValues);
        Assert.Same(host, received);
    }

    [Fact]
    public void Object_of_another_type_is_rejected()
    {
        var isText = true;
        using var runtime = RuntimeFixture.Create(null, new DelegateLibrary(context =>
            isText = context.CreateUserData(new object(), context.CreateTable()).TryGetHostObject<string>(out _)));

        Assert.False(isText);
    }
}
