using System.Threading;

namespace CustomizableDifficulty.Core;

public enum PageSend
{
    Nothing,
    Probe,
    Install
}

/// <summary>
/// Keeps the panel script in the difficulty screen while it is open. A tiny probe goes every second; the script goes
/// only when the probe answers that the screen is open without it. One call is out at a time, and a call with no
/// answer after a few seconds is given up.
/// </summary>
public sealed class PageLoop
{
    public const double ProbeSeconds = 1;
    public const double AnswerWaitSeconds = 5;

    /// <summary>A script that fails to go in fails the same way every time; trying every second would only fill the log.</summary>
    public const double InstallRetrySeconds = 30;

    private PageSend _awaiting = PageSend.Nothing;
    private double _answerDueAt;
    private double _nextProbeAt;
    private double _nextInstallAt;
    private bool _isInstallWanted;

    /// <summary>True from the install that went in until the screen is gone or reloaded.</summary>
    public bool IsInstalled { get; private set; }

    /// <summary>One step per frame with whatever the page answered since the last step (null for nothing yet).</summary>
    public PageSend Step(double now, string? reply)
    {
        if (_awaiting != PageSend.Nothing)
        {
            if (reply == null && now < _answerDueAt) return PageSend.Nothing;

            Settle(reply ?? PageAnswer.NoAnswer, now);

            return PageSend.Nothing;
        }

        if (_isInstallWanted && now >= _nextInstallAt) return Send(PageSend.Install, now);

        return now >= _nextProbeAt ? Send(PageSend.Probe, now) : PageSend.Nothing;
    }

    /// <summary>The panel's data changed (global defaults, presets): the script is handed it again at the next step, if the screen is open.</summary>
    public void Refresh()
    {
        if (!IsInstalled) return;

        _isInstallWanted = true;
        _nextInstallAt = 0;
    }

    /// <summary>The call from the last step never left (no web view yet, or it threw).</summary>
    public void NotSent(double now)
    {
        _awaiting = PageSend.Nothing;
        _nextProbeAt = now + ProbeSeconds;
    }

    private PageSend Send(PageSend send, double now)
    {
        _awaiting = send;
        _answerDueAt = now + AnswerWaitSeconds;

        return send;
    }

    private void Settle(string answer, double now)
    {
        var sent = _awaiting;
        _awaiting = PageSend.Nothing;
        _nextProbeAt = now + ProbeSeconds;

        if (answer == PageAnswer.NoAnswer) return;

        if (sent == PageSend.Install && answer != PageAnswer.NoPage)
        {
            IsInstalled = answer == PageAnswer.Ok;
            _isInstallWanted = !IsInstalled;

            if (!IsInstalled) _nextInstallAt = now + InstallRetrySeconds;

            return;
        }

        IsInstalled = answer == PageAnswer.Ok;
        _isInstallWanted = answer == PageAnswer.Missing;
    }
}

/// <summary>
/// Holds the page's answer to the call now out. An answer to an older call is dropped instead of being taken for the
/// newer call's. Safe to offer to from the web view's callback.
/// </summary>
public sealed class ReplySlot
{
    private int _current;
    private string? _reply;

    public int Open()
    {
        var call = Interlocked.Increment(ref _current);
        Interlocked.Exchange(ref _reply, null);

        return call;
    }

    public void Offer(int call, string reply)
    {
        if (call == Volatile.Read(ref _current)) Interlocked.Exchange(ref _reply, reply);
    }

    public string? Take() => Interlocked.Exchange(ref _reply, null);
}
