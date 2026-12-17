using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using CustomizableDifficulty.Core;
using ExiledToolkit.Game;
using GameCore.HotUpdate;
using GameCore.HotUpdate.Battle.Logic;

namespace CustomizableDifficulty.Adapters;

/// <summary>
/// Carries <see cref="Difficulty"/>'s decisions into the game: the rows at a world's start and close, Struggling
/// Survivor's values, the global defaults when they change, the extra-waves tag, and the world rules the Toolkit plays.
/// All on the game's main thread; a world rule change may come from any thread, so it waits in a queue for the next
/// frame.
/// </summary>
internal sealed class WorldRun
{
    private readonly Difficulty _difficulty;
    private readonly GameRows _rows;
    private readonly WorldLink _link;
    private readonly PrepFile _prep;
    private readonly EndlessRows _endless;
    private readonly Func<EndlessRules> _endlessRules;
    private readonly Action<float[]?> _useExtras;
    private readonly Action<string> _log;
    private readonly ConcurrentQueue<(string Id, int? Stored)> _changes = new();
    private GameSaveData? _save;

    /// <param name="endlessRules">The endless settings in play: the world's own where it sets them, else global.</param>
    /// <param name="useExtras">Takes Struggling Survivor's values as the running world sets them (<see cref="Difficulty.ExtraOverrides"/>).</param>
    public WorldRun(Difficulty difficulty, GameRows rows, WorldLink link, PrepFile prep, EndlessRows endless, Func<EndlessRules> endlessRules, Action<float[]?> useExtras, Action<string> log)
    {
        _difficulty = difficulty;
        _rows = rows;
        _link = link;
        _prep = prep;
        _endless = endless;
        _endlessRules = endlessRules;
        _useExtras = useExtras;
        _log = log;
        _link.Listen((id, stored) => _changes.Enqueue((id, stored)));
    }

    public Difficulty Difficulty => _difficulty;

    public bool IsInWorld => _difficulty.World != null;

    public void Start(GameSaveData save, WorldFacts facts)
    {
        _save = null;
        _changes.Clear();

        var table = _rows.Table();

        if (table == null)
        {
            _difficulty.Leave();
            UseExtras();
            _link.End();
            _endless.Reset();
            _log("the game's difficulty table is not loaded, so this world gets the game's values");

            return;
        }

        var writes = _difficulty.Start(facts, new SaveCounters(save), table);

        _rows.Write(writes);
        UseExtras();

        if (_difficulty.World is not { } world)
        {
            _link.End();
            _endless.Reset();
            _log(facts.IsChallenge ? "a challenge world: the game's values" : "the tutorial: the game's values");

            return;
        }

        _save = save;
        _link.Begin(_difficulty.WorldRuleValues()!);
        _prep.Set(save.FileName, _difficulty.WorldPrep());
        _log($"world started with {world.Rules.Count} values of its own and {world.Others.Count} for other mods, {_difficulty.Global.Count} global defaults (levels {Levels(facts.Levels)})");

        // Now, not on the next frame as the settings' watch would: EndlessManager.Initialize runs later in this same
        // BattleLogicWorld.Initialize and drops the map points of every tier reached so far.
        UseEndless();
    }

    /// <summary>The endless settings in play go into the endless rows; outside a world the mod runs, the rows keep the game's values.</summary>
    public void UseEndless()
    {
        if (_difficulty.World == null) return;

        var rules = _endlessRules();

        _endless.Apply(rules);

        if (rules != EndlessRules.Game) _log($"endless: {rules}");
    }

    /// <summary>Called each frame: stores each world rule change in the save and, for this mod's own values, the rows. True when there was one.</summary>
    public bool TakeChanges()
    {
        var took = false;

        while (_changes.TryDequeue(out var change))
        {
            Change(change.Id, change.Stored);
            took = true;
        }

        return took;
    }

    /// <summary>
    /// New levels for the world being played, from the Difficulty tab. The game reads the levels from the save each
    /// time it needs one, so they go there, with the id of the game's preset they match (Custom when none), and the
    /// rows follow. Only the six levels change: Time Flow and the slot before it stay as the game saved them. False
    /// when nothing changed.
    /// </summary>
    public bool ChangeLevels(IReadOnlyList<int> levels, IReadOnlyList<GamePreset> presets)
    {
        if (_save == null || !IsLoaded(_save) || _save.DifficultyLevels is not { Count: >= Knobs.Types } saved) return false;

        if (_rows.Table() is not { } table || _difficulty.ChangeLevels(levels, table) is not { } writes) return false;

        for (var i = 0; i < Knobs.Types; i++) saved[i] = levels[i];

        _save.DifficultyPresetId = WorldEdit.MatchPreset(levels, ActionTimePace.GetLevel(_save), presets, WorldEdit.SaveExtra(SavedLevels(saved)));
        _rows.Write(writes);
        SyncWaves(GameSingleton.Existing<BattleLogicWorld>());
        _log($"levels changed to {Levels(levels)}, preset {_save.DifficultyPresetId} (Prep Time and starting money from the next restart)");

        return true;
    }

    // The save this world started with is still the one the game has loaded, so the levels go into the right save.
    private static bool IsLoaded(GameSaveData save) => GameSingleton.Existing<GameSaveManager>()?.gameSave is { } loaded && loaded.Pointer == save.Pointer;

    private void Change(string id, int? stored)
    {
        if (_save == null || _difficulty.World == null) return;

        var writes = _difficulty.ChangeWorldRule(id, stored, new SaveCounters(_save), _rows.Table());

        if (writes != null)
        {
            _rows.Write(writes);
            SyncWaves(GameSingleton.Existing<BattleLogicWorld>());
        }

        // These need no rows, so they follow even when the game's table is not loaded.
        UseExtras();

        if (OwnRules.KnobOf(id) == Knobs.Prep) _prep.Set(_save.FileName, _difficulty.WorldPrep());

        _log(stored == null ? $"world rule {id}: this world now uses global" : $"world rule {id}: this world now keeps {stored}" + (OwnRules.KnobOf(id) == Knobs.Prep ? " (Prep Time from the next restart)" : ""));
    }

    public void Close()
    {
        TakeChanges();
        _changes.Clear();
        _link.End();

        if (_difficulty.World == null) return;

        _save = null;
        _endless.Reset();

        if (_rows.Table() is { } table) _rows.Write(_difficulty.Close(table));
        else _difficulty.Close(new Table());

        UseExtras();
    }

    public void UseGlobal(Rules global)
    {
        var writes = _difficulty.UseGlobal(global, _difficulty.World != null ? _rows.Table() : null);

        UseExtras();

        if (writes == null) return;

        _rows.Write(writes);
        SyncWaves(GameSingleton.Existing<BattleLogicWorld>());
        _log("the running world took the new global defaults (Prep Time from the next restart)");
    }

    private void UseExtras() => _useExtras(_difficulty.ExtraOverrides());

    /// <summary>
    /// Sets or clears the extra-waves tag after the game's code has set it from the level. Never clears it while a
    /// full horde is under way: the game would lose track of the waves it already planned.
    /// </summary>
    public void SyncWaves(BattleLogicWorld? world)
    {
        if (world == null || _save == null || _difficulty.WantedExtraWaves() is not { } wanted) return;

        var tags = world._TagManager;

        if (tags == null) return;

        var has = tags.HasTag(DifficultyTools.TAG_SIEGE_WAVES_FULL);

        if (wanted == has) return;

        if (!wanted && world.IsSaveMidFullSiege(_save)) return;

        var list = new Il2CppSystem.Collections.Generic.List<string>();

        list.Add(DifficultyTools.TAG_SIEGE_WAVES_FULL);

        if (wanted) tags.AddTags(list);
        else tags.RemoveTags(list);

        _log(wanted ? "extra major horde waves on" : "extra major horde waves off");
    }

    private static string Levels(IReadOnlyList<int>? levels) => levels == null ? "none" : string.Join(",", levels);

    private static List<int> SavedLevels(Il2CppSystem.Collections.Generic.List<int> saved)
    {
        var copy = new List<int>(saved.Count);

        for (var i = 0; i < saved.Count; i++) copy.Add(saved[i]);

        return copy;
    }
}
