using System;
using System.IO;
using CustomizableDifficulty.Core;
using Jint;

namespace CustomizableDifficulty.Tests;

/// <summary>
/// page.js exactly as the plugin embeds it, run in Jint on top of FakeScreen.js, a difficulty screen with only the parts
/// the script touches, then handed the plugin's page data. Tests talk to it in JavaScript expressions and read back
/// plain strings, numbers and booleans.
/// </summary>
internal sealed class PageScript
{
    private readonly Engine _engine = new();

    private PageScript(string screenSpec, string data)
    {
        _engine.Execute(Resource("CustomizableDifficulty.Tests.FakeScreen.js"));
        _engine.Execute("buildScreen(" + screenSpec + ");");
        _engine.Execute(Resource("CustomizableDifficulty.page.js"));
        _engine.Execute("window.__slcdiff.init(" + data + ");");
    }

    /// <summary>The panel on a screen drawn from a buildScreen spec, given the page data the plugin would send.</summary>
    public static PageScript On(string screenSpec, bool isOpen = false, string? held = null) =>
        new(screenSpec, PageData.Build(Tables.Distinct(), Rules.None, Array.Empty<Preset>(), false, isOpen, held: held));

    public void Run(string statements) => _engine.Execute(statements);

    public string Text(string expression) => _engine.Evaluate($"String({expression})").AsString();

    public bool Is(string expression) => _engine.Evaluate($"!!({expression})").AsBoolean();

    public double Number(string expression) => _engine.Evaluate($"Number({expression})").AsNumber();

    private static string Resource(string name)
    {
        using var stream = typeof(PageScript).Assembly.GetManifestResourceStream(name) ?? throw new InvalidOperationException(name + " is not embedded in the test assembly");
        using var reader = new StreamReader(stream);

        return reader.ReadToEnd();
    }
}
