using System;
using System.Collections.Generic;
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

    private PageScript(string screenSpec, string data, bool isChinese)
    {
        _engine.Execute(Resource("CustomizableDifficulty.Tests.FakeScreen.js"));
        _engine.Execute("buildScreen(" + screenSpec + ");");
        // The install call names the screen's frame w and hands over the words ahead of the data.
        _engine.Execute("var w = window;" + PanelTexts.ScreenWords.Script(isChinese));
        // The plugin sends the Toolkit's text.js and look.js in front of page.js.
        _engine.Execute(Resource("ExiledToolkit.text.js"));
        _engine.Execute(Resource("ExiledToolkit.look.js"));
        _engine.Execute(Resource("CustomizableDifficulty.page.js"));
        _engine.Execute("window.__slcdiff.init(" + data + ");");
    }

    /// <summary>The panel on a screen drawn from a buildScreen spec, given the page data the plugin would send.</summary>
    public static PageScript On(string screenSpec, bool isOpen = false, string? held = null, bool isChinese = false, IReadOnlyList<Preset>? presets = null) =>
        new(screenSpec, PageData.Build(Tables.Distinct(), Rules.None, presets ?? Array.Empty<Preset>(), isChinese, isOpen, held: held), isChinese);

    private PageScript(string data)
    {
        _engine.Execute(Resource("CustomizableDifficulty.Tests.FakeScreen.js"));
        _engine.Execute("window.__slcdWorld = true;");
        _engine.Execute(PanelTexts.TabWords.Script(false));
        _engine.Execute(Resource("ExiledToolkit.text.js"));
        _engine.Execute(Resource("ExiledToolkit.look.js"));
        _engine.Execute(Resource("CustomizableDifficulty.page.js"));
        _engine.Execute("window.__slcdtab.init(" + data + ");");
        _engine.Execute("var tabHost = new FakeElement('div'); window.__modmanagerTabs[0].show(tabHost, null);");
    }

    /// <summary>The Difficulty tab on the Mods screen, for a running world whose save holds these levels.</summary>
    public static PageScript InWorld(IReadOnlyList<int> levels)
    {
        var panel = PageData.Build(Tables.Distinct(), Rules.None, Array.Empty<Preset>(), false, true);
        var world = new RunningWorld(levels, Rules.None, new Dictionary<string, int>());

        return new(TabData.Build(panel, world, new Dictionary<string, string>(), new List<GameParam>(), new List<GamePreset>(), 0));
    }

    /// <summary>What the Difficulty tab drew.</summary>
    public string TabHtml() => Text("htmlOf(tabHost)");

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
