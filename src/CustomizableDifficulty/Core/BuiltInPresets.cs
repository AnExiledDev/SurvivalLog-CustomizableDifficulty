using System;
using System.Collections.Generic;
using System.Linq;

namespace CustomizableDifficulty.Core;

/// <summary>A preset that ships with the mod: always listed, never saved over or deleted.</summary>
public sealed record BuiltInPreset(string English, string Chinese, string DescEnglish, string DescChinese, Preset Preset)
{
    public string Name(bool isChinese) => isChinese ? Chinese : English;

    public string Desc(bool isChinese) => isChinese ? DescChinese : DescEnglish;
}

/// <summary>
/// The mod's own presets. Each covers something the game's five cannot: easier than its easiest, harder than its
/// hardest, and scarce supplies with weak zombies. Every one sets all thirteen values of the six settings and the waves,
/// and its levels match how hard it plays, because the run score follows the levels. None sets Struggling Survivor's
/// values, so those follow the level the world has.
/// </summary>
public static class BuiltInPresets
{
    public static readonly IReadOnlyList<BuiltInPreset> All = new[]
    {
        Make("Builder", "安心建造",
            "For building and playing the story: lots of money and prep time, weak zombies, calm weather and double loot.",
            "适合安心建造和玩剧情：资金和准备时间充足，丧尸很弱，天气平稳，物资翻倍。", new[] { 1, 1, 1, 1, 1, 1 }, false,
            3, 3, 0.5, 20, 1.5, 1.5, 0.35, 0.5, 0.5, -0.75, 0.75, 2, 2),
        Make("Scavenger", "拾荒求生",
            "Weak zombies, but half the money, fast hunger and little loot. You'll have to plan every trip out.",
            "丧尸较弱，但资金减半、饿得快、物资稀少。每次出门都要算好。", new[] { 3, 2, 4, 1, 3, 4 }, false,
            0.5, 0, 1.5, -10, 0.75, 0.75, 0.6, 0.6, 0.5, 0.5, 0, 0.4, 0.6),
        Make("Nightmare", "噩梦",
            "Harder than every level at its hardest: 5.5 hours to prepare, hordes twice as strong, and health never comes back on its own.",
            "比所有档位都调到最难还难：只有 5.5 小时准备，尸潮强度翻倍，生命不会自己恢复。", new[] { 4, 4, 4, 4, 4, 4 }, true,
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

    /// <param name="values">The thirteen shown values of the six settings, in the order of <see cref="Knobs.All"/>.</param>
    private static BuiltInPreset Make(string english, string chinese, string descEnglish, string descChinese, int[] levels, bool extraWaves, params double[] values)
    {
        var knobs = Knobs.All.Where(knob => !knob.IsExtra).ToList();

        if (values.Length != knobs.Count) throw new ArgumentException($"{english} has {values.Length} values, not {knobs.Count}");

        var shown = new Dictionary<string, double>();

        for (var i = 0; i < values.Length; i++) shown[knobs[i].Key] = values[i];

        return new BuiltInPreset(english, chinese, descEnglish, descChinese, new Preset(english, levels, shown, extraWaves));
    }
}
