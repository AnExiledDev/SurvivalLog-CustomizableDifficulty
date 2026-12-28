using System;
using System.IO;
using CustomizableDifficulty.Core;
using ExiledToolkit.Game;
using ExiledToolkit.Kit;
using ExiledToolkit.Web;

namespace CustomizableDifficulty.Adapters;

/// <summary>
/// Keeps page.js in the difficulty screen while it is open and hands it its data. Only runs outside a world: the screen
/// opens from the main menu. All members run on Unity's main thread; the web view's callback only stores the answer.
/// </summary>
internal sealed class DifficultyPage
{
    private const string ScriptResource = "CustomizableDifficulty.page.js";

    private readonly PageLoop _loop = new();
    private readonly ReplySlot _replies = new();
    private readonly WebKeyboard _keyboard = new();
    private readonly Func<string> _data;
    private readonly Action<string> _log;
    private readonly System.Diagnostics.Stopwatch _clock = System.Diagnostics.Stopwatch.StartNew();
    private string? _script;
    private bool _wasInstalled;
    private string? _lastFailure;

    /// <param name="data">Builds the panel's data; called only when the script is being sent.</param>
    public DifficultyPage(Func<string> data, Action<string> log)
    {
        _data = data;
        _log = log;
    }

    /// <summary>The panel's data changed; an open screen gets it again.</summary>
    public void Refresh() => _loop.Refresh();

    /// <summary>
    /// A box on the panel took focus or let it go. The game sends keys to the page only while it is told a box has
    /// focus, and its own code never says so on this screen.
    /// </summary>
    public void Typing(bool isTyping)
    {
        if (isTyping) _keyboard.Claim();
        else _keyboard.Release();
    }

    /// <summary>The screen went away (a world started, or the game dropped the page) while a box held the keyboard.</summary>
    public void ReleaseKeyboard() => _keyboard.Release();

    public void Tick()
    {
        var now = _clock.Elapsed.TotalSeconds;
        var send = _loop.Step(now, Report(_replies.Take()));

        if (_loop.IsInstalled != _wasInstalled)
        {
            _wasInstalled = _loop.IsInstalled;

            if (_wasInstalled) _log("fine-tune panel added to the difficulty screen");
            else ReleaseKeyboard();
        }

        if (send == PageSend.Nothing) return;

        // The words go with every install, like the script: an install means the frame may be new, and a refresh is rare.
        var javaScript = send == PageSend.Install ? PageCalls.Install(Script(), PanelTexts.ScreenWords.Script(GameLanguage.IsChinese()), _data()) : PageCalls.Probe;

        if (WebUi.TryRun(javaScript, _replies, out var failure)) return;

        _loop.NotSent(now);

        if (failure != null) Fail(failure.Message);
    }

    /// <summary>Anything but the expected answers is an install failure worth one line, once per distinct text.</summary>
    private string? Report(string? reply)
    {
        if (reply != null && reply != PageAnswer.Ok && reply != PageAnswer.Missing && reply != PageAnswer.NoPage) Fail(reply);

        return reply;
    }

    private void Fail(string what)
    {
        if (what == _lastFailure) return;

        _lastFailure = what;
        _log("the difficulty screen script failed: " + what);
    }

    // The Toolkit's text.js and look.js go first: the panel picks its count lines with the one and is drawn with the other.
    private string Script() => _script ??= Resource(typeof(WebPage).Assembly, WebPage.Text) + "\n;" + Resource(typeof(WebPage).Assembly, WebPage.Look) + "\n;" + Resource(typeof(DifficultyPage).Assembly, ScriptResource);

    private static string Resource(System.Reflection.Assembly assembly, string name)
    {
        using var stream = assembly.GetManifestResourceStream(name) ?? throw new InvalidOperationException(name + " is not embedded");
        using var reader = new StreamReader(stream);

        return reader.ReadToEnd();
    }
}
