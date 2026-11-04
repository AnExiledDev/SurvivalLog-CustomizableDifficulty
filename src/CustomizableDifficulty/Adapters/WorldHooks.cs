using System;
using System.Collections.Generic;
using CustomizableDifficulty.Core;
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
    private static WorldRun? _run;
    private static PrepMemory? _prep;
    private static Action<string> _log = _ => { };
    private static GameMode _mode;
    private static int _levelsBefore;
    private static bool _isNewGame;
    private static readonly HashSet<string> Reported = new();

    public static void Apply(Harmony harmony, WorldRun run, PrepMemory prep, Action<string> log)
    {
        _run = run;
        _prep = prep;
        _log = log;

        Patch(harmony, AccessTools.Method(typeof(BattleLogicWorld), nameof(BattleLogicWorld.Initialize)), nameof(BeforeInitialize), null, "world start");
        Patch(harmony, AccessTools.Method(typeof(DifficultySelectContext), nameof(DifficultySelectContext.TryConsume)), nameof(BeforeLevels), nameof(AfterLevels), "new game levels");
        Patch(harmony, AccessTools.Method(typeof(ChallengeSetupContext), nameof(ChallengeSetupContext.TryConsume)), null, nameof(AfterChallenge), "world start");
        Patch(harmony, AccessTools.Method(typeof(BattleLogicWorld), nameof(BattleLogicWorld.StartBattle)), null, nameof(AfterWaves), "extra major horde waves");
        Patch(harmony, AccessTools.Method(typeof(BattleLogicWorld), "ApplySiegeWavesTag"), null, nameof(AfterWaves), "extra major horde waves");
        Patch(harmony, AccessTools.Method(typeof(BattleLogicWorld), "OnDestroy"), null, nameof(AfterDestroy), "world close");
        Patch(harmony, AccessTools.Method(typeof(Reducer_Web_MainUI), "FillSaveInfoFromHistory"), null, nameof(AfterSaveInfo), "prep time in the save list");
    }

    private static void Patch(Harmony harmony, System.Reflection.MethodBase? target, string? prefix, string? postfix, string what)
    {
        try
        {
            if (target == null) throw new MissingMethodException("not found");

            harmony.Patch(target,
                prefix: prefix == null ? null : new HarmonyMethod(typeof(WorldHooks), prefix),
                postfix: postfix == null ? null : new HarmonyMethod(typeof(WorldHooks), postfix));
        }
        catch (Exception ex)
        {
            _log($"could not hook {target?.DeclaringType?.Name}.{target?.Name} ({what} will not work): {ex.Message}");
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
            ReportOnce("new game levels", ex);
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
            ReportOnce("new game levels", ex);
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
            ReportOnce("world start", ex);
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
            ReportOnce("extra major horde waves", ex);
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
            ReportOnce("world close", ex);
        }
    }

    /// <summary>The game's own sum (FillSaveInfoFromHistory), with the Prep Time change the save will really start with.</summary>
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
            ReportOnce("prep time in the save list", ex);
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

    private static void ReportOnce(string what, Exception ex)
    {
        if (Reported.Add(what)) _log($"{what} failed (reported once): {ex}");
    }
}
