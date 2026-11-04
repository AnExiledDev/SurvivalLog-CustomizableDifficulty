using System;
using System.Collections.Generic;

namespace CustomizableDifficulty.Core;

/// <summary>A preset that ships with the mod: always listed, never saved over or deleted.</summary>
public sealed record BuiltInPreset(string English, string Chinese, Preset Preset)
{
    public string Name(bool isChinese) => isChinese ? Chinese : English;
}

/// <summary>
/// The mod's own presets. Each covers something the game's five cannot: easier than its easiest, harder than its
/// hardest, and scarce supplies with weak zombies. Every one sets all thirteen values and the waves, and its levels
/// match how hard it plays, because the run score follows the levels.
/// </summary>
public static class BuiltInPresets
{
    public static readonly IReadOnlyList<BuiltInPreset> All = new[]
    {
        Make("Builder", "安心建造", new[] { 1, 1, 1, 1, 1, 1 }, false,
            3, 3, 0.5, 20, 1.5, 1.5, 0.35, 0.5, 0.5, -0.75, 0.75, 2, 2),
        Make("Scavenger", "拾荒求生", new[] { 3, 2, 4, 1, 3, 4 }, false,
            0.5, 0, 1.5, -10, 0.75, 0.75, 0.6, 0.6, 0.5, 0.5, 0, 0.4, 0.6),
        Make("Nightmare", "噩梦", new[] { 4, 4, 4, 4, 4, 4 }, true,
            0.2, -4.5, 1.75, -35, 0, 0.25, 2, 2, 1, 1, 0, 0.35, 0.35)
    };

    /// <summary>True for a built-in name in either language, any case: a player's preset may not take it.</summary>
    public static bool IsBuiltInName(string? name)
    {
        var clean = Presets.Clean(name);

        if (clean == null) return false;

        foreach (var preset in All)
        {
            if (string.Equals(clean, preset.English, StringComparison.OrdinalIgnoreCase) || clean == preset.Chinese) return true;
        }

        return false;
    }

    /// <param name="values">The thirteen shown values in the order of <see cref="Knobs.All"/>.</param>
    private static BuiltInPreset Make(string english, string chinese, int[] levels, bool extraWaves, params double[] values)
    {
        if (values.Length != Knobs.All.Count) throw new ArgumentException($"{english} has {values.Length} values, not {Knobs.All.Count}");

        var shown = new Dictionary<string, double>();

        for (var i = 0; i < values.Length; i++) shown[Knobs.All[i].Key] = values[i];

        return new BuiltInPreset(english, chinese, new Preset(english, levels, shown, extraWaves));
    }
}
