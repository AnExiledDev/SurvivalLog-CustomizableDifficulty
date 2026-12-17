using System.Collections.Generic;

namespace CustomizableDifficulty.Core;

/// <summary>
/// Struggling Survivor's Self-Production, Prices and Power Load values. The game reads each of them through one
/// method, <c>DifficultyExtraParams.Read(type, slot)</c>, and at the standard level it hands back 1 (0 for dish
/// quality) without looking at a row, so the mod answers that method instead of writing rows. A world gets the values
/// it or the global defaults set; every other value stays the game's, from the level the world has.
/// </summary>
public static class ExtraParams
{
    private const int Count = (Knobs.LastType - Knobs.FirstExtraType + 1) * Knobs.ExtraSlots;

    /// <summary>What <c>Read</c> gives when the level is standard or has no row: 1, or 0 for dish quality.</summary>
    public static float GameDefault(int type, int slot) => type == Knobs.FirstExtraType && slot == Knobs.ExtraSlots ? 0f : 1f;

    /// <summary>
    /// The values the running world sets, its own over global, by type and slot, with NaN where the game's value
    /// stands. Null when there is no world the mod runs, or it sets none of these values.
    /// </summary>
    public static float[]? Overrides(RunningWorld? world, Rules global)
    {
        if (world == null) return null;

        float[]? values = null;

        foreach (var knob in Knobs.All)
        {
            if (!knob.IsExtra || (world.Rules.Get(knob) ?? global.Get(knob)) is not { } raw) continue;

            values ??= Empty();
            values[IndexOf(knob.Type, knob.Slot)] = (float)raw;
        }

        return values;
    }

    /// <summary>The value set for this type and slot, or NaN when the game's value stands.</summary>
    public static float Find(IReadOnlyList<float>? values, int type, int slot)
    {
        if (values == null || type < Knobs.FirstExtraType || type > Knobs.LastType || slot < 1 || slot > Knobs.ExtraSlots) return float.NaN;

        var at = IndexOf(type, slot);

        return at < values.Count ? values[at] : float.NaN;
    }

    private static int IndexOf(int type, int slot) => (type - Knobs.FirstExtraType) * Knobs.ExtraSlots + slot - 1;

    private static float[] Empty()
    {
        var values = new float[Count];

        for (var i = 0; i < values.Length; i++) values[i] = float.NaN;

        return values;
    }
}
