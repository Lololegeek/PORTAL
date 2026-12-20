using Portal.Runtime.Abstractions;

namespace Portal.GMod.Utilities;

/// <summary>
/// Provides the <c>language</c> library of clients. Only the phrases that scripts add are known: the translations
/// that ship with the game are not.
/// </summary>
/// <param name="realm">The side scripts run on. Servers do not have the library.</param>
public sealed class LanguageLibrary(ScriptRealm realm) : ILuaLibrary
{
    /// <summary>The engine returns at most this many bytes.</summary>
    private const int MaxPhraseBytes = 4000;

    private readonly Dictionary<string, string> _phrases = new(StringComparer.Ordinal);

    /// <inheritdoc />
    public void Install(ILuaExecutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _phrases.Clear();
        if (realm != ScriptRealm.Client)
        {
            return;
        }

        context.Register("language.Add", arguments =>
        {
            _phrases[arguments.GetString(0)] = arguments.GetString(1);
            return [];
        });
        context.Register("language.GetPhrase", arguments =>
        {
            var phrase = arguments.GetString(0);
            var text = _phrases.GetValueOrDefault(phrase.StartsWith('#') ? phrase[1..] : phrase) ?? phrase;
            return [ScriptValue.FromByteString(text.Length > MaxPhraseBytes ? text[..MaxPhraseBytes] : text)];
        });
    }
}
