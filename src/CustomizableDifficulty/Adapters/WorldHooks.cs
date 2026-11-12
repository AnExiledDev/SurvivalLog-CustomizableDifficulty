using System;
using System.Collections.Generic;
using CustomizableDifficulty.Core;
using ExiledToolkit.Game;
using GameCore.HotUpdate;
using GameCore.HotUpdate.Battle.Logic;
using GameCore.HotUpdate.ReduxUI;
using HarmonyLib;

namespace CustomizableDifficulty.Adapters;

/// <summary>
/// Where a world starts and ends. <c>BattleLogicWorld.Initialize</c> calls <c>DifficultySelectContext.TryConsume</c>
/// (a new game's levels go into the save) and then <c>ChallengeSetupContext.TryConsume</c> (a new challenge gets its
/// id), before anything reads a difficulty value; the rows are written right after the second. Every hook fails soft:
/// a failure is logged once and the game carries on with whatever rows it has. The save list's prep time left is
/// worked out again for saves whose Prep Time the mod sets, since the game reads it from the level alone.
/// </summary>
internal static class WorldHooks
{
    private const string NewGameLevels = "reading the new game levels";
    private const string WorldStart = "starting a world";
    private const string Waves = "setting the extra major horde waves";
    private const string WorldClose = "closing a world";
    private const string SaveListPrep = "showing the prep time in the save list";
    private const string DeferredFalls = "holding the map points the game put off";

    private static WorldRun? _run;
    private static PrepMemory? _prep;
    private static PatchKit? _hooks;
    private static GameMode _mode;
    private static int _levelsBefore;
    private static bool _isNewGame;

    public static void Apply(Harmony harmony, WorldRun run, PrepMemory prep, Action<string> log)
    {
        _run = run;
        _prep = prep;

        var hooks = _hooks = new PatchKit(harmony, log);

        hooks.Patch(typeof(WorldHooks), typeof(BattleLogicWorld), nameof(BattleLogicWorld.Initialize), prefix: nameof(BeforeInitialize), consequence: "world start will not work");
        hooks.Patch(typeof(WorldHooks), typeof(DifficultySelectContext), nameof(DifficultySelectContext.TryConsume), prefix: nameof(BeforeLevels), postfix: nameof(AfterLevels), consequence: "new game levels will not work");
        hooks.Patch(typeof(WorldHooks), typeof(ChallengeSetupContext), nameof(ChallengeSetupContext.TryConsume), postfix: nameof(AfterChallenge), consequence: "world start will not work");
        hooks.Patch(typeof(WorldHooks), typeof(BattleLogicWorld), nameof(BattleLogicWorld.StartBattle), postfix: nameof(AfterWaves), consequence: "extra major horde waves will not work");
        hooks.Patch(typeof(WorldHooks), typeof(BattleLogicWorld), "ApplySiegeWavesTag", postfix: nameof(AfterWaves), consequence: "extra major horde waves will not work");
        hooks.Patch(typeof(WorldHooks), typeof(BattleLogicWorld), "OnDestroy", postfix: nameof(AfterDestroy), consequence: "world close will not work");
        hooks.Patch(typeof(WorldHooks), typeof(Reducer_Web_MainUI), "FillSaveInfoFromHistory", postfix: nameof(AfterSaveInfo), consequence: "prep time in the save list will not work");
        hooks.Patch(typeof(WorldHooks), typeof(EndlessManager), "TakeDeferredFallsUpToTier", prefix: nameof(HoldDeferredFalls), consequence: "a map point the game put off may still fall while map points are set not to fall");
    }

    /// <summary>
    /// A map point the game put off for later (a tag, <c>TradePointDeferredFall_</c>) falls through this method, not
    /// the tier rows. While falls are off it hands back none and leaves the tags, so they wait until falls are on again.
    /// </summary>
    private static bool HoldDeferredFalls(ref Il2CppSystem.Collections.Generic.List<int> __result)
    {
        try
        {
            if (!EndlessRows.FallsStopped) return true;

            __result = new Il2CppSystem.Collections.Generic.List<int>();

            return false;
        }
        catch (Exception ex)
        {
            _hooks?.Fail(DeferredFalls, ex);

            return true;
        }
    }

    private static void BeforeInitialize(GameMode gameMode) => _mode = gameMode;

    private static void BeforeLevels(GameSaveData saveData)
    {
        try
        {
            _levelsBefore = saveData?.DifficultyLevels?.Count ?? 0;
            _isNewGame = false;
        }
        catch (Exception ex)
        {
            _hooks?.Fail(NewGameLevels, ex);
        }
    }

    /// <summary>The levels went in just now: this is the new game the difficulty screen was set up for.</summary>
    private static void AfterLevels(GameSaveData saveData)
    {
        try
        {
            _isNewGame = _levelsBefore == 0 && (saveData?.DifficultyLevels?.Count ?? 0) > 0;
        }
        catch (Exception ex)
        {
            _hooks?.Fail(NewGameLevels, ex);
        }
    }

    private static void AfterChallenge(GameSaveData saveData)
    {
        try
        {
            if (_run == null || saveData == null) return;

            var facts = new WorldFacts(_mode == GameMode.Guide, saveData.ChallengeTargetId > 0, _isNewGame, Levels(saveData));

            _isNewGame = false;
            _run.Start(saveData, facts);
        }
        catch (Exception ex)
        {
            _hooks?.Fail(WorldStart, ex);
        }
    }

    private static void AfterWaves(BattleLogicWorld __instance)
    {
        try
        {
            _run?.SyncWaves(__instance);
        }
        catch (Exception ex)
        {
            _hooks?.Fail(Waves, ex);
        }
    }

    private static void AfterDestroy()
    {
        try
        {
            _run?.Close();
        }
        catch (Exception ex)
        {
            _hooks?.Fail(WorldClose, ex);
        }
    }

    /// <summary>The game's sum (FillSaveInfoFromHistory), with the Prep Time change the save will really start with.</summary>
    private static void AfterSaveInfo(Data_Web_Save data, HistoryChild item)
    {
        try
        {
            if (_run == null || _prep == null || data == null || item == null || item.InitChapterId != 1 || item.ChallengeTargetId > 0) return;

            if (_prep.ShownDelta(item.FileName, _run.Difficulty.Global) is not { } delta || data.TimeText == null) return;

            var baseSeconds = item.Turn < 2 ? GameKey.GlobalSetting_CountDownTime : GameKey.GlobalSetting_CountDownTimeRebirth;
            var total = DifficultyDisplayTools.ApplyCountDownDelta(baseSeconds, delta);

            data.TimeText.Value = Toolset.Get24TimeText(Math.Max(0, total + item.ExtraCountDownTime - item.GameTime));
        }
        catch (Exception ex)
        {
            _hooks?.Fail(SaveListPrep, ex);
        }
    }

    private static List<int>? Levels(GameSaveData save)
    {
        var levels = save.DifficultyLevels;

        if (levels == null) return null;

        var copy = new List<int>(levels.Count);

        for (var i = 0; i < levels.Count; i++) copy.Add(levels[i]);

        return copy;
    }
}
