using System;
using System.Collections.Generic;
using System.Linq;
using ExiledToolkit.Kit;

namespace CustomizableDifficulty.Core;

/// <summary>A preset that ships with the mod: always listed, never saved over or deleted.</summary>
/// <param name="Name">Its name and description live in <see cref="PanelTexts"/>.</param>
public sealed record BuiltInPreset(Phrase Name, Phrase Desc, Preset Preset);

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
        Make(PanelTexts.Builder, PanelTexts.BuilderDesc, new[] { 1, 1, 1, 1, 1, 1 }, false,
            3, 3, 0.5, 20, 1.5, 1.5, 0.35, 0.5, 0.5, -0.75, 0.75, 2, 2),
        Make(PanelTexts.Scavenger, PanelTexts.ScavengerDesc, new[] { 3, 2, 4, 1, 3, 4 }, false,
            0.5, 0, 1.5, -10, 0.75, 0.75, 0.6, 0.6, 0.5, 0.5, 0, 0.4, 0.6),
        Make(PanelTexts.Nightmare, PanelTexts.NightmareDesc, new[] { 4, 4, 4, 4, 4, 4 }, true,
            0.2, -4.5, 1.75, -35, 0, 0.25, 2, 2, 1, 1, 0, 0.35, 0.35)
    };

    /// <summary>True for a built-in name in either language, any case: a player's preset may not take it.</summary>
    public static bool IsBuiltInName(string? name)
    {
        var clean = Presets.Clean(name);

        if (clean == null) return false;

        foreach (var preset in All)
        {
            if (string.Equals(clean, preset.Name.En, StringComparison.OrdinalIgnoreCase) || clean == preset.Name.Zh) return true;
        }

        return false;
    }

    /// <summary>Every built-in name in both languages, in lower case, for the panel to refuse as it is typed.</summary>
    public static IEnumerable<string> Names() => All.SelectMany(preset => new[] { preset.Name.En.ToLowerInvariant(), preset.Name.Zh.ToLowerInvariant() });

    /// <param name="values">The thirteen shown values of the six settings, in the order of <see cref="Knobs.All"/>.</param>
    private static BuiltInPreset Make(Phrase name, Phrase desc, int[] levels, bool extraWaves, params double[] values)
    {
        var knobs = Knobs.All.Where(knob => !knob.IsExtra).ToList();

        if (values.Length != knobs.Count) throw new ArgumentException($"{name.En} has {values.Length} values, not {knobs.Count}");

        var shown = new Dictionary<string, double>();

        for (var i = 0; i < values.Length; i++) shown[knobs[i].Key] = values[i];

        return new BuiltInPreset(name, desc, new Preset(name.En, levels, shown, extraWaves));
    }
}
