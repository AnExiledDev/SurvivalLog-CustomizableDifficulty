using System;
using System.Collections.Generic;
using CustomizableDifficulty.Core;
using GameCore.HotUpdate;
using GameCounters = Il2CppSystem.Collections.Generic.Dictionary<string, int>;

namespace CustomizableDifficulty.Adapters;

/// <summary>
/// The counter maps of the save a world is starting from: its current run's and those of the runs before it. Only the
/// mod's own entries are copied out. Written straight to the save handed over, not through the game's current save,
/// which may still point at the last world.
/// </summary>
internal sealed class SaveCounters : ISaveCounters
{
    private readonly GameSaveData _save;

    public SaveCounters(GameSaveData save)
    {
        _save = save;
    }

    public IReadOnlyDictionary<string, int> Current() => Ours(_save.CurSave?.GameCounterDict) ?? new Dictionary<string, int>();

    public IReadOnlyList<IReadOnlyDictionary<string, int>?> History()
    {
        var runs = new List<IReadOnlyDictionary<string, int>?>();
        var history = _save.History;

        if (history == null) return runs;

        for (var i = 0; i < history.Count; i++) runs.Add(Ours(history[i]?.GameCounterDict));

        return runs;
    }

    public void Put(IReadOnlyDictionary<string, int> entries)
    {
        var run = _save.CurSave;

        if (run == null) return;

        var counters = run.GameCounterDict;

        if (counters == null)
        {
            counters = new GameCounters();
            run.GameCounterDict = counters;
        }

        foreach (var pair in entries) counters[pair.Key] = pair.Value;
    }

    public void Remove(string key) => _save.CurSave?.GameCounterDict?.Remove(key);

    private static Dictionary<string, int>? Ours(GameCounters? counters)
    {
        if (counters == null) return null;

        var ours = new Dictionary<string, int>();

        foreach (var counter in counters)
        {
            if (counter.Key != null && counter.Key.StartsWith(WorldCounters.Prefix, StringComparison.Ordinal)) ours[counter.Key] = counter.Value;
        }

        return ours;
    }
}
