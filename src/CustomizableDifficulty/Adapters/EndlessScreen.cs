using System;
using CustomizableDifficulty.Core;
using ExiledToolkit.Game;
using GameCore.HotUpdate.ReduxUI;
using HarmonyLib;

namespace CustomizableDifficulty.Adapters;

/// <summary>
/// Opens the game's difficulty screen before a new pure endless world, the way a story start does. The select screen's
/// <c>RA_StartGame</c> sends the start event straight away in endless mode; <c>OnSelectPeopleStartGame</c> is its only
/// listener and runs inside that call. When <see cref="EndlessStart"/> says so, the listener opens the screen with the
/// same calls the story start makes and skips the world start. The screen's confirm sends the event again with endless
/// off, and the listener turns it back on. Back on the screen asks for the story select screen, and gets the endless one.
/// Nothing else on the screen changes, so it has the same six levels and presets as a story start. If any
/// hook fails to go in, endless starts the way the game does.
/// </summary>
internal static class EndlessScreen
{
    private const string Pick = "reading the character pick";
    private const string Open = "opening the difficulty screen for endless";
    private const string Back = "going back from the endless difficulty screen";
    private const string Lost = "a new endless world starts with no difficulty screen";

    private static EndlessStart? _start;
    private static PatchKit? _hooks;
    private static State_Web_SelectPeople? _select;
    private static int _reopenBefore;

    public static void Apply(Harmony harmony, EndlessStart start, Action<string> log)
    {
        var hooks = _hooks = new PatchKit(harmony, log);
        var self = typeof(EndlessScreen);

        var isIn = hooks.Patch(self, typeof(Reducer_Web_SelectPeople), nameof(Reducer_Web_SelectPeople.RA_StartGame), prefix: nameof(BeforePick), finalizer: nameof(AfterPick), consequence: Lost);
        isIn &= hooks.Patch(self, typeof(LogicAdapter), "OnSelectPeopleStartGame", prefix: nameof(BeforeStart), consequence: Lost);
        isIn &= hooks.Patch(self, typeof(Reducer_Web_DifficultySelect), nameof(Reducer_Web_DifficultySelect.Trigger_RA_Close), prefix: nameof(BeforeBack), finalizer: nameof(AfterBack), consequence: Lost);
        isIn &= hooks.Patch(self, typeof(Ac_SelectPeople_Open), nameof(Ac_SelectPeople_Open.SendAction), prefix: nameof(PickSelectMode), consequence: Lost);

        // A half-hooked screen could open with no way back to the endless select screen, so it's all or nothing.
        if (isIn) _start = start;
    }

    private static void BeforePick(State_Web_SelectPeople state)
    {
        if (_start == null) return;

        try
        {
            _select = state;
            _start.PickStarting(state.OpenMode, state.IsEndlessMode?.Value ?? false);
        }
        catch (Exception ex)
        {
            _start.Cancel();
            _hooks?.Fail(Pick, ex);
        }
    }

    private static void AfterPick()
    {
        _select = null;
        _start?.PickDone();
    }

    /// <summary>False skips the world start because the difficulty screen opened instead.</summary>
    private static bool BeforeStart(int playerId, bool skipTutorial, ref bool endless)
    {
        if (_start == null) return true;

        try
        {
            if (_start.TakesConfirm(endless))
            {
                endless = true;
                Reducer_Web_SelectPeople.s_reopenSelectIndex = _reopenBefore;

                return true;
            }

            return !(_start.ShowsScreen(endless) && OpenScreen(playerId, skipTutorial));
        }
        catch (Exception ex)
        {
            _hooks?.Fail(Open, ex);

            return true;
        }
    }

    /// <summary>
    /// The story start's calls from <c>RA_StartGame</c>, in its order. The opening is never skipped, since an endless
    /// start never skips it either. The select index makes Back land on the same character; a confirm puts it back.
    /// </summary>
    private static bool OpenScreen(int playerId, bool skipTutorial)
    {
        if (_start == null || FindPlayer(playerId) is not { } found)
        {
            _hooks?.Fail(Open, new InvalidOperationException($"character {playerId} is not on the select screen"));

            return false;
        }

        var (index, player) = found;

        _reopenBefore = Reducer_Web_SelectPeople.s_reopenSelectIndex;
        Reducer_Web_SelectPeople.s_reopenSelectIndex = index;
        Ac_DifficultySelect_Open.SendAction(playerId, skipTutorial, false, player.BgPic?.Value);
        Ac_SelectPeople_Close.SendAction();
        _start.ScreenShown();

        return true;
    }

    private static (int Index, Data_SelectPeople_Player Player)? FindPlayer(int configId)
    {
        var players = _select?.PlayerList;

        if (players == null) return null;

        for (var i = 0; i < players.Count; i++)
        {
            if (players[i] is { } player && player.ConfigId == configId) return (i, player);
        }

        return null;
    }

    private static void BeforeBack() => _start?.BackPressed();

    private static void AfterBack() => _start?.BackDone();

    private static void PickSelectMode(ref int __0)
    {
        try
        {
            if (_start != null) __0 = _start.SelectMode(__0);
        }
        catch (Exception ex)
        {
            _hooks?.Fail(Back, ex);
        }
    }
}
