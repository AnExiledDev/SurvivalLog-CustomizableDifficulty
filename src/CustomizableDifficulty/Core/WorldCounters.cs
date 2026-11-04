using System;
using System.Collections.Generic;

namespace CustomizableDifficulty.Core;

/// <summary>
/// A world's values as entries in the save's counter map (the game keeps it with the run): <c>CD.On</c> marks a
/// world the mod has written, <c>CD.&lt;type&gt;.&lt;slot&gt;</c> holds a value times 1000, <c>CD.Waves</c> is 1 or
/// 0, and <c>CD.R.&lt;rule id&gt;</c> holds the stored number of another mod's world rule. A value not in the map was
/// not set for the world.
/// </summary>
public static class WorldCounters
{
    public const string Prefix = "CD.";
    public const string MarkKey = "CD.On";
    public const string WavesKey = "CD.Waves";
    public const string RulePrefix = "CD.R.";
    public const double Scale = 1000;

    public static string KeyOf(Knob knob) => $"{Prefix}{knob.Type}.{knob.Slot}";

    public static int Store(double raw) => (int)Math.Round(raw * Scale);

    public static Dictionary<string, int> Encode(Rules world, IReadOnlyDictionary<string, int>? others = null)
    {
        var entries = new Dictionary<string, int> { [MarkKey] = 1 };

        foreach (var knob in Knobs.All)
        {
            if (world.Get(knob) is { } raw) entries[KeyOf(knob)] = Store(raw);
        }

        if (world.ExtraWaves is { } waves) entries[WavesKey] = waves ? 1 : 0;

        if (others != null)
        {
            foreach (var pair in others) entries[RulePrefix + pair.Key] = pair.Value;
        }

        return entries;
    }

    /// <summary>The world's values, each kept inside its slider in case the save was edited by hand.</summary>
    public static Rules Decode(IReadOnlyDictionary<string, int> counters)
    {
        var shown = new Dictionary<string, double>();

        foreach (var knob in Knobs.All)
        {
            if (counters.TryGetValue(KeyOf(knob), out var stored)) shown[knob.Key] = knob.ToShown(stored / Scale);
        }

        bool? waves = counters.TryGetValue(WavesKey, out var flag) ? flag != 0 : null;

        return Rules.FromShown(shown, waves);
    }

    /// <summary>The stored numbers the world keeps for other mods' world rules, by rule id.</summary>
    public static Dictionary<string, int> Others(IReadOnlyDictionary<string, int> counters)
    {
        var others = new Dictionary<string, int>();

        foreach (var pair in counters)
        {
            if (pair.Key.StartsWith(RulePrefix, StringComparison.Ordinal) && pair.Key.Length > RulePrefix.Length) others[pair.Key.Substring(RulePrefix.Length)] = pair.Value;
        }

        return others;
    }

    public static bool IsMarked(IReadOnlyDictionary<string, int> counters) => counters.ContainsKey(MarkKey);

    /// <summary>
    /// A restart starts a new run with an empty counter map; the old runs stay in the save's history with theirs. The
    /// entries to carry forward come from the newest earlier run the mod wrote, or null when the current run already
    /// has them or no earlier run does. <paramref name="history"/> is oldest first, as the save keeps it.
    /// </summary>
    public static Dictionary<string, int>? CarryForward(IReadOnlyDictionary<string, int> current, IReadOnlyList<IReadOnlyDictionary<string, int>?> history)
    {
        if (IsMarked(current)) return null;

        for (var i = history.Count - 1; i >= 0; i--)
        {
            if (history[i] is not { } run || !IsMarked(run)) continue;

            var carried = new Dictionary<string, int>();

            foreach (var pair in run)
            {
                if (pair.Key.StartsWith(Prefix, StringComparison.Ordinal)) carried[pair.Key] = pair.Value;
            }

            return carried;
        }

        return null;
    }
}
