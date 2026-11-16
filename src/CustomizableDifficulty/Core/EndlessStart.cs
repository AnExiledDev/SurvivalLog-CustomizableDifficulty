using System;

namespace CustomizableDifficulty.Core;

/// <summary>
/// The game skips its difficulty screen when a pure endless world starts from the character select screen. This
/// decides when that start waits for the screen instead, when the screen's confirm starts endless after all, and which
/// select screen its Back button opens. Every pick on the select screen starts over from nothing, so a screen left open
/// some other way can't change a later start.
/// </summary>
public sealed class EndlessStart
{
    /// <summary>The select screen's open mode for a challenge. The game opens the challenge setup for it, not a world.</summary>
    public const int ChallengeMode = 2;

    private readonly Func<bool> _isOn;
    private Step _step;
    private int _selectMode;

    /// <param name="isOn">Read at each pick, so turning the setting on or off applies to the next start.</param>
    public EndlessStart(Func<bool> isOn) => _isOn = isOn;

    private enum Step
    {
        Idle,
        Picking,
        ScreenOpen,
        GoingBack,
    }

    /// <summary>The player pressed start on the select screen, opened in <paramref name="selectMode"/>.</summary>
    public void PickStarting(int selectMode, bool isEndlessMode)
    {
        _step = selectMode != ChallengeMode && isEndlessMode ? Step.Picking : Step.Idle;
        _selectMode = selectMode;
    }

    /// <summary>The select screen is done with the pick. A pick that didn't open the screen leaves nothing behind.</summary>
    public void PickDone()
    {
        if (_step == Step.Picking) _step = Step.Idle;
    }

    /// <summary>For when reading the pick failed: nothing from an earlier pick may carry over.</summary>
    public void Cancel() => _step = Step.Idle;

    /// <summary>True when this world start should open the difficulty screen instead of starting the world.</summary>
    public bool ShowsScreen(bool isEndless) => _step == Step.Picking && isEndless && _isOn();

    public void ScreenShown() => _step = Step.ScreenOpen;

    /// <summary>
    /// A world start from the difficulty screen. True when it's the endless one, so the world starts in endless mode.
    /// The setting isn't read here: a player who turns it off while the screen is open still picked endless.
    /// </summary>
    public bool TakesConfirm(bool isEndless)
    {
        if (_step != Step.ScreenOpen || isEndless) return false;

        _step = Step.Idle;

        return true;
    }

    public void BackPressed()
    {
        if (_step == Step.ScreenOpen) _step = Step.GoingBack;
    }

    /// <summary>
    /// The select screen mode to open. Back on the endless difficulty screen opens the select screen the player came
    /// from; the game always opens the story one.
    /// </summary>
    public int SelectMode(int mode)
    {
        if (_step != Step.GoingBack) return mode;

        _step = Step.Idle;

        return _selectMode;
    }

    /// <summary>Back is done. A Back that opened no select screen leaves nothing behind.</summary>
    public void BackDone()
    {
        if (_step == Step.GoingBack) _step = Step.Idle;
    }
}
