using System;
using System.Collections.Generic;
using ExiledToolkit.Kit;

namespace CustomizableDifficulty.Core;

/// <summary>How a value is shown to the player and turned back into what the game's row holds.</summary>
public enum KnobShape
{
    /// <summary>Shown as the row holds it: a multiplier, points or a chance.</summary>
    Plain,

    /// <summary>The row holds a change on 1 (drain x (1 + value)); the player sees the speed itself.</summary>
    OnePlus,

    /// <summary>The row holds seconds; the player sees hours.</summary>
    Hours,

    /// <summary>The row holds a multiplier between 0 and 1, and 0 means no change; the player sees x1 for that.</summary>
    Crawler
}

/// <summary>One value of one difficulty setting: a slot (Value1 to Value6) of the game's row for a type.</summary>
public sealed record Knob(string Key, int Type, int Slot, KnobShape Shape, double Min, double Max, double Step, string Unit)
{
    /// <summary>The value's name, from <see cref="KnobTexts.Names"/>.</summary>
    public Phrase Name => KnobTexts.Names[Key];

    /// <summary>One of Struggling Survivor's settings (Self-Production, Prices, Power Load), which the mod sets through <see cref="ExtraParams"/>, not the rows.</summary>
    public bool IsExtra => Type >= Knobs.FirstExtraType;

    public double ToShown(double raw) => Shape switch
    {
        KnobShape.OnePlus => 1 + raw,
        KnobShape.Hours => raw / 3600,
        KnobShape.Crawler => raw <= 0 || raw >= 1 ? 1 : raw,
        _ => raw
    };

    public double ToRaw(double shown) => Shape switch
    {
        KnobShape.OnePlus => shown - 1,
        KnobShape.Hours => shown * 3600,
        KnobShape.Crawler => shown >= 1 ? 0 : shown,
        _ => shown
    };

    /// <summary>Keeps a shown value inside the slider and on its steps; anything not a number is the minimum.</summary>
    public double Clamp(double shown)
    {
        if (double.IsNaN(shown)) return Min;

        var stepped = Math.Round((Math.Max(Min, Math.Min(Max, shown)) - Min) / Step) * Step + Min;

        return Math.Round(Math.Max(Min, Math.Min(Max, stepped)), 4);
    }
}

/// <summary>
/// The values the game's difficulty sets, in the order the screen shows them. Each slider goes as far as the game's
/// code takes the value: prep time totals at least 30 minutes, hunger never turns into a gain, morale never aims
/// below 0, a horde of 0 counts as 1, crawlers are a share, and the weather values are chances. Struggling Survivor's
/// multipliers count 0 or less as 1, except discounts, restocking and planning prices, which can go to 0; dish
/// quality is points added to a roll the game keeps between 0 and 100.
/// </summary>
public static class Knobs
{
    /// <summary>The six settings every difficulty has, which the mod writes into the game's rows.</summary>
    public const int Types = 6;
    public const int Levels = 4;
    public const int Slots = 4;

    /// <summary>Struggling Survivor's settings, since Survival Log 1.2.24311: types 8 to 10, up to six values each.</summary>
    public const int FirstExtraType = 8;
    public const int LastType = 10;
    public const int ExtraSlots = 6;
    public const int StandardLevel = 2;
    public const int FundsType = 1;
    public const int PrepType = 2;
    public const int HordeType = 4;


    public static readonly IReadOnlyList<Knob> All = new[]
    {
        new Knob("StartingMoney", 1, 1, KnobShape.Plain, 0, 10, 0.05, "x"),
        new Knob("PrepHours", 2, 1, KnobShape.Hours, -9.5, 38, 0.5, "h"),
        new Knob("HungerSpeed", 3, 1, KnobShape.OnePlus, 0, 5, 0.05, "x"),
        new Knob("Morale", 3, 2, KnobShape.Plain, -100, 100, 1, ""),
        new Knob("HealthRegen", 3, 3, KnobShape.OnePlus, 0, 5, 0.05, "x"),
        new Knob("HealthFromItems", 3, 4, KnobShape.OnePlus, 0, 5, 0.05, "x"),
        new Knob("ZombieDamage", 4, 1, KnobShape.Plain, 0, 5, 0.05, "x"),
        new Knob("HordeSize", 4, 2, KnobShape.Plain, 0.05, 5, 0.05, "x"),
        new Knob("Crawlers", 4, 3, KnobShape.Crawler, 0.05, 1, 0.05, "x"),
        new Knob("HarsherWeather", 5, 1, KnobShape.Plain, -1, 1, 0.05, ""),
        new Knob("ClearWeather", 5, 2, KnobShape.Plain, 0, 1, 0.05, ""),
        new Knob("ExplorationLoot", 6, 1, KnobShape.Plain, 0, 5, 0.05, "x"),
        new Knob("GroundLoot", 6, 2, KnobShape.Plain, 0, 5, 0.05, "x"),
        new Knob("SeedChance", 8, 1, KnobShape.Plain, 0.05, 5, 0.05, "x"),
        new Knob("GrowthTime", 8, 2, KnobShape.Plain, 0.05, 5, 0.05, "x"),
        new Knob("TrapCatch", 8, 3, KnobShape.Plain, 0.05, 5, 0.05, "x"),
        new Knob("TrapInterval", 8, 4, KnobShape.Plain, 0.05, 5, 0.05, "x"),
        new Knob("CookTime", 8, 5, KnobShape.Plain, 0.05, 5, 0.05, "x"),
        new Knob("DishQuality", 8, 6, KnobShape.Plain, -100, 100, 1, ""),
        new Knob("TradeValue", 9, 1, KnobShape.Plain, 0.05, 5, 0.05, "x"),
        new Knob("TradeDiscount", 9, 2, KnobShape.Plain, 0, 5, 0.05, "x"),
        new Knob("Restock", 9, 3, KnobShape.Plain, 0, 5, 0.05, "x"),
        new Knob("PlanCost", 9, 4, KnobShape.Plain, 0, 5, 0.05, "x"),
        new Knob("HomePower", 10, 1, KnobShape.Plain, 0.05, 5, 0.05, "x"),
        new Knob("DefensePower", 10, 2, KnobShape.Plain, 0.05, 5, 0.05, "x")
    };

    /// <summary>Prep Time: the game reads it once, as a countdown starts.</summary>
    public static Knob Prep => Find("PrepHours")!;

    public static Knob? Find(string key)
    {
        foreach (var knob in All)
        {
            if (knob.Key == key) return knob;
        }

        return null;
    }

    /// <summary>
    /// The level the game reads for a type, from a level list as the save keeps it: 1 to 4, anything else is the
    /// standard level. The six come first by type; after an unused slot the save keeps Day Length and Struggling
    /// Survivor's three at the place of their own type number.
    /// </summary>
    public static int LevelOf(IReadOnlyList<int>? levels, int type)
    {
        var at = type <= Types ? type - 1 : type;
        var level = levels != null && type >= 1 && at < levels.Count ? levels[at] : StandardLevel;

        return level is >= 1 and <= Levels ? level : StandardLevel;
    }

    /// <summary>
    /// The six levels this mod changes, from a level list as the game keeps it. Since Survival Log 1.1.22650 a new
    /// save keeps two more after them (an unused slot, then Time Flow) and the game's presets keep seven. Null when
    /// there are fewer than six.
    /// </summary>
    public static int[]? Own(IReadOnlyList<int>? levels)
    {
        if (levels is not { Count: >= Types }) return null;

        var own = new int[Types];

        for (var i = 0; i < Types; i++) own[i] = levels[i];

        return own;
    }

    /// <summary>The game's rule: extra major horde waves at Zombie Horde Intensity 3 or 4.</summary>
    public static bool LevelGivesExtraWaves(IReadOnlyList<int>? levels) => LevelOf(levels, HordeType) >= 3;
}
