using System;
using System.Collections.Generic;

namespace CustomizableDifficulty.Core;

/// <summary>
/// Values set on one layer (the global defaults or one world), in the game's row units. A value not set here falls
/// through to the layer below. Extra major horde waves is null when it follows the level.
/// </summary>
public sealed class Rules
{
    public static readonly Rules None = new(new Dictionary<string, double>(), null);

    private readonly IReadOnlyDictionary<string, double> _raw;

    public Rules(IReadOnlyDictionary<string, double> raw, bool? extraWaves)
    {
        _raw = raw;
        ExtraWaves = extraWaves;
    }

    public bool? ExtraWaves { get; }

    public int Count => _raw.Count + (ExtraWaves.HasValue ? 1 : 0);

    public bool IsEmpty => Count == 0;

    public IReadOnlyDictionary<string, double> Raw => _raw;

    public double? Get(Knob knob) => _raw.TryGetValue(knob.Key, out var raw) ? raw : null;

    /// <summary>These rules with one value set (a shown value, kept inside its slider) or, for null, not set.</summary>
    public Rules With(Knob knob, double? shown)
    {
        var raw = new Dictionary<string, double>(_raw);

        if (shown is { } value) raw[knob.Key] = knob.ToRaw(knob.Clamp(value));
        else raw.Remove(knob.Key);

        return new Rules(raw, ExtraWaves);
    }

    public Rules WithWaves(bool? extraWaves) => new(_raw, extraWaves);

    public bool SameAs(Rules other)
    {
        if (ExtraWaves != other.ExtraWaves || _raw.Count != other._raw.Count) return false;

        foreach (var pair in _raw)
        {
            if (!other._raw.TryGetValue(pair.Key, out var value) || value != pair.Value) return false;
        }

        return true;
    }

    /// <summary>Builds rules from shown values (what sliders and the cfg hold), clamped to each slider; unknown keys are dropped.</summary>
    public static Rules FromShown(IEnumerable<KeyValuePair<string, double>> shown, bool? extraWaves)
    {
        var raw = new Dictionary<string, double>();

        foreach (var pair in shown)
        {
            if (Knobs.Find(pair.Key) is { } knob) raw[knob.Key] = knob.ToRaw(knob.Clamp(pair.Value));
        }

        return new Rules(raw, extraWaves);
    }
}

/// <summary>
/// The game's difficulty values as plain numbers: [type 1-10][level 1-4][slot 1-6], read before the mod writes any.
/// The six settings take slots 1 to 4. Struggling Survivor's three (types 8 to 10) hold what the game reads at each
/// level, which is its default where the level has no row. Day Length (type 7) stays empty.
/// </summary>
public sealed class Table
{
    private readonly float[,,] _values = new float[Knobs.LastType, Knobs.Levels, Knobs.ExtraSlots];

    public float this[int type, int level, int slot]
    {
        get => _values[type - 1, level - 1, slot - 1];
        set => _values[type - 1, level - 1, slot - 1] = value;
    }
}

/// <summary>One write into the game's rows.</summary>
public readonly record struct RowWrite(int Type, int Level, int Slot, float Value);

/// <summary>World over global over level, for every value, and the rows that carry it.</summary>
public static class Resolver
{
    public static double Value(Knob knob, IReadOnlyList<int>? levels, Rules world, Rules global, Table table) =>
        world.Get(knob) ?? global.Get(knob) ?? table[knob.Type, Knobs.LevelOf(levels, knob.Type), knob.Slot];

    public static bool ExtraWaves(IReadOnlyList<int>? levels, Rules world, Rules global) =>
        world.ExtraWaves ?? global.ExtraWaves ?? Knobs.LevelGivesExtraWaves(levels);

    /// <summary>
    /// Every row back to the game's value, then this world's values into the rows of its levels, so nothing one world
    /// wrote can reach the next. With <paramref name="keepPrep"/> the Prep Time rows are left out entirely: a running
    /// countdown reads that row again at its end and must find what it started with. Struggling Survivor's values are
    /// never written to rows (<see cref="ExtraParams"/>).
    /// </summary>
    public static List<RowWrite> Plan(IReadOnlyList<int>? levels, Rules world, Rules global, Table table, bool keepPrep)
    {
        var writes = new List<RowWrite>(Knobs.Types * Knobs.Levels * Knobs.Slots);

        for (var type = 1; type <= Knobs.Types; type++)
        {
            if (keepPrep && type == Knobs.PrepType) continue;

            for (var level = 1; level <= Knobs.Levels; level++)
            {
                for (var slot = 1; slot <= Knobs.Slots; slot++) writes.Add(new RowWrite(type, level, slot, table[type, level, slot]));
            }
        }

        foreach (var knob in Knobs.All)
        {
            if (knob.IsExtra || (keepPrep && knob.Type == Knobs.PrepType)) continue;

            var level = Knobs.LevelOf(levels, knob.Type);
            var value = (float)Value(knob, levels, world, global, table);
            var at = writes.FindIndex(w => w.Type == knob.Type && w.Level == level && w.Slot == knob.Slot);

            writes[at] = new RowWrite(knob.Type, level, knob.Slot, value);
        }

        return writes;
    }

    /// <summary>Every row back to the game's value.</summary>
    public static List<RowWrite> Reset(Table table) => Plan(null, Rules.None, Rules.None, table, keepPrep: false);
}

/// <summary>Reads the cfg's per-value text: blank means follow the level, anything else is a shown value.</summary>
public static class CfgText
{
    public const string Default = "Default";
    public const string On = "On";
    public const string Off = "Off";

    public static readonly string[] WaveChoices = { Default, On, Off };

    public static double? Number(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return null;

        var trimmed = text.Trim().TrimStart('x', 'X').TrimEnd('h', 'H').Trim();

        return double.TryParse(trimmed, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var value) && !double.IsNaN(value) && !double.IsInfinity(value) ? value : null;
    }

    public static bool? Waves(string? text) => text?.Trim() switch
    {
        On => true,
        Off => false,
        _ => null
    };

    public static string Waves(bool? waves) => waves switch
    {
        true => On,
        false => Off,
        null => Default
    };

    public static string Shown(double value) => Math.Round(value, 4).ToString(System.Globalization.CultureInfo.InvariantCulture);
}
