using System.Collections.Generic;
using CustomizableDifficulty.Core;

namespace CustomizableDifficulty.Tests;

internal sealed class FakeSave : ISaveCounters
{
    public Dictionary<string, int> CurrentRun = new();
    public List<IReadOnlyDictionary<string, int>?> Runs = new();

    public IReadOnlyDictionary<string, int> Current() => CurrentRun;

    public IReadOnlyList<IReadOnlyDictionary<string, int>?> History() => Runs;

    public void Put(IReadOnlyDictionary<string, int> entries)
    {
        foreach (var pair in entries) CurrentRun[pair.Key] = pair.Value;
    }

    public void Remove(string key) => CurrentRun.Remove(key);
}

internal static class Tables
{
    /// <summary>Every cell different, so a write landing in the wrong cell shows: type*100 + level*10 + slot, over 1000.</summary>
    public static Table Distinct()
    {
        var table = new Table();

        for (var type = 1; type <= Knobs.Types; type++)
        for (var level = 1; level <= Knobs.Levels; level++)
        for (var slot = 1; slot <= Knobs.Slots; slot++) table[type, level, slot] = (type * 100 + level * 10 + slot) / 1000f;

        for (var type = Knobs.FirstExtraType; type <= Knobs.LastType; type++)
        for (var level = 1; level <= Knobs.Levels; level++)
        for (var slot = 1; slot <= Knobs.ExtraSlots; slot++) table[type, level, slot] = (type * 100 + level * 10 + slot) / 1000f;

        return table;
    }

    public static float At(List<RowWrite> writes, int type, int level, int slot) => writes.Find(w => w.Type == type && w.Level == level && w.Slot == slot).Value;

    public static Rules Shown(string key, double value, bool? waves = null) => Rules.FromShown(new Dictionary<string, double> { [key] = value }, waves);
}
