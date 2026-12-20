namespace Portal.GMod.Networking.Transport;

/// <summary>How the other side reads a message.</summary>
public enum NetworkChannel
{
    /// <summary>A message of the <c>net</c> library, which starts with the number of its name.</summary>
    Net,

    /// <summary>A user message of the <c>umsg</c> library, which starts with its name.</summary>
    UserMessage,
}
