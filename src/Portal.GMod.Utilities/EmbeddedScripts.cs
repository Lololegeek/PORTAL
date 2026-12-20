using System.Reflection;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Utilities;

/// <summary>Runs the GLua files embedded in the assemblies of PORTAL.</summary>
public static class EmbeddedScripts
{
    /// <summary>Compiles and runs scripts in order.</summary>
    /// <param name="context">The environment.</param>
    /// <param name="assembly">The assembly that contains the scripts.</param>
    /// <param name="names">The paths of the scripts, with forward slashes.</param>
    /// <exception cref="InvalidOperationException">A script is missing from the assembly.</exception>
    public static void Run(ILuaExecutionContext context, Assembly assembly, IEnumerable<string> names)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(assembly);
        ArgumentNullException.ThrowIfNull(names);
        foreach (var name in names)
        {
            context.Compile($"[portal]/{name}", Read(assembly, name)).Invoke();
        }
    }

    private static string Read(Assembly assembly, string name)
    {
        // MSBuild writes the directory separator of the machine that built the assembly.
        using var stream = assembly.GetManifestResourceStream(name)
            ?? assembly.GetManifestResourceStream(name.Replace('/', '\\'))
            ?? throw new InvalidOperationException($"The embedded script '{name}' is missing.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
