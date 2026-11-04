using System;
using System.Collections.Generic;
using CustomizableDifficulty.Core;
using GameCore.HotUpdate;
using GameCore.HotUpdate.Battle.Logic;

namespace CustomizableDifficulty.Adapters;

/// <summary>
/// Carries <see cref="Difficulty"/>'s decisions into the game: the rows at a world's start and close, the global
/// defaults when they change, and the extra-waves tag. All on the game's main thread.
/// </summary>
internal sealed class WorldRun
{
    private readonly Difficulty _difficulty;
    private readonly GameRows _rows;
    private readonly Action<string> _log;
    private GameSaveData? _save;

    public WorldRun(Difficulty difficulty, GameRows rows, Action<string> log)
    {
        _difficulty = difficulty;
        _rows = rows;
        _log = log;
    }

    public Difficulty Difficulty => _difficulty;

    public bool IsInWorld => _difficulty.World != null;

    public void Start(GameSaveData save, WorldFacts facts)
    {
        _save = null;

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
            _log(facts.IsChallenge ? "a challenge world: the game's values" : "the tutorial: the game's values");

            return;
        }

        _save = save;
        _log($"world started with {world.Rules.Count} values of its own, {_difficulty.Global.Count} global defaults (levels {Levels(facts.Levels)})");
    }

    public void Close()
    {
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
    /// Sets or clears the extra-waves tag after the game's own code has set it from the level. Never clears it while a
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
