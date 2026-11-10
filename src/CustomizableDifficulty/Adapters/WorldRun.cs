using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using CustomizableDifficulty.Core;
using ExiledToolkit.Game;
using GameCore.HotUpdate;
using GameCore.HotUpdate.Battle.Logic;

namespace CustomizableDifficulty.Adapters;

/// <summary>
/// Carries <see cref="Difficulty"/>'s decisions into the game: the rows at a world's start and close, the global
/// defaults when they change, the extra-waves tag, and the world rules the Toolkit plays. All on the game's main
/// thread; a world rule change may come from any thread, so it waits in a queue for the next frame.
/// </summary>
internal sealed class WorldRun
{
    private readonly Difficulty _difficulty;
    private readonly GameRows _rows;
    private readonly WorldLink _link;
    private readonly PrepFile _prep;
    private readonly Action<string> _log;
    private readonly ConcurrentQueue<(string Id, int? Stored)> _changes = new();
    private GameSaveData? _save;

    public WorldRun(Difficulty difficulty, GameRows rows, WorldLink link, PrepFile prep, Action<string> log)
    {
        _difficulty = difficulty;
        _rows = rows;
        _link = link;
        _prep = prep;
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
            _log("the game's difficulty table is not loaded, so this world gets the game's values");

            return;
        }

        var writes = _difficulty.Start(facts, new SaveCounters(save), table);

        _rows.Write(writes);

        if (_difficulty.World is not { } world)
        {
            _link.End();
            _log(facts.IsChallenge ? "a challenge world: the game's values" : "the tutorial: the game's values");

            return;
        }

        _save = save;
        _link.Begin(_difficulty.WorldRuleValues()!);
        _prep.Set(save.FileName, _difficulty.WorldPrep());
        _log($"world started with {world.Rules.Count} values of its own and {world.Others.Count} for other mods, {_difficulty.Global.Count} global defaults (levels {Levels(facts.Levels)})");
    }

    /// <summary>Called each frame: stores each world rule change in the save and, for this mod's own values, the rows.</summary>
    public void TakeChanges()
    {
        while (_changes.TryDequeue(out var change)) Change(change.Id, change.Stored);
    }

    private void Change(string id, int? stored)
    {
        if (_save == null || _difficulty.World == null) return;

        var writes = _difficulty.ChangeWorldRule(id, stored, new SaveCounters(_save), _rows.Table());

        if (writes != null)
        {
            _rows.Write(writes);
            SyncWaves(GameSingleton.Existing<BattleLogicWorld>());
        }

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

        if (_rows.Table() is { } table) _rows.Write(_difficulty.Close(table));
        else _difficulty.Close(new Table());
    }

    public void UseGlobal(Rules global)
    {
        var writes = _difficulty.UseGlobal(global, _difficulty.World != null ? _rows.Table() : null);

        if (writes == null) return;

        _rows.Write(writes);
        SyncWaves(GameSingleton.Existing<BattleLogicWorld>());
        _log("the running world took the new global defaults (Prep Time from the next restart)");
    }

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
}
