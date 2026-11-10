using System;
using System.IO;
using CustomizableDifficulty.Core;
using ExiledToolkit.Game;
using ExiledToolkit.Kit;
using GameCore.HotUpdate.ReduxUI;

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
    private readonly Func<string> _data;
    private readonly Action<string> _log;
    private readonly System.Diagnostics.Stopwatch _clock = System.Diagnostics.Stopwatch.StartNew();
    private string? _script;
    private bool _wasInstalled;
    private string? _lastFailure;

    /// <param name="data">Builds the panel's data; called only when the script is being handed it.</param>
    public DifficultyPage(Func<string> data, Action<string> log)
    {
        _data = data;
        _log = log;
    }

    /// <summary>The panel's data changed; an open screen gets it again.</summary>
    public void Refresh() => _loop.Refresh();

    public void Tick()
    {
        var now = _clock.Elapsed.TotalSeconds;
        var send = _loop.Step(now, Report(_replies.Take()));

        if (_loop.IsInstalled != _wasInstalled)
        {
            _wasInstalled = _loop.IsInstalled;

            if (_wasInstalled) _log("fine-tune panel added to the difficulty screen");
        }

        if (send == PageSend.Nothing) return;

        var webView = GameSingleton.Existing<ReduxUISystem>()?.GetWebUILayer()?.canvasWebViewPrefab?.WebView;

        if (webView == null)
        {
            _loop.NotSent(now);

            return;
        }

        var javaScript = send == PageSend.Install ? PageCalls.Install(Script(), _data()) : PageCalls.Probe;
        var call = _replies.Open();

        try
        {
            webView.ExecuteJavaScript(javaScript, (Action<string>)(result => _replies.Offer(call, result ?? "")));
        }
        catch (Exception ex)
        {
            _loop.NotSent(now);
            Fail(ex.Message);
        }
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

    private string Script()
    {
        if (_script != null) return _script;

        using var stream = typeof(DifficultyPage).Assembly.GetManifestResourceStream(ScriptResource) ?? throw new InvalidOperationException(ScriptResource + " is not embedded");
        using var reader = new StreamReader(stream);

        return _script = reader.ReadToEnd();
    }
}
