using System.Text;
using System.Text.Json;

namespace Portal.Runtime.Sandbox;

/// <summary>The format of the messages exchanged with the worker: one JSON document each way.</summary>
internal static class SandboxProtocol
{
    /// <summary>UTF-8 without a byte order mark, whatever the console code page.</summary>
    public static readonly UTF8Encoding Encoding = new(encoderShouldEmitUTF8Identifier: false);

    public static string Serialize<T>(T message) => JsonSerializer.Serialize(message);

    public static T Deserialize<T>(string json) =>
        JsonSerializer.Deserialize<T>(json) ?? throw new JsonException("The message is empty.");
}
