using System;
using System.Collections.Generic;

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
public sealed record Knob(string Key, int Type, int Slot, KnobShape Shape, double Min, double Max, double Step, string English, string Chinese, string Unit)
{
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

    /// <summary>The game's names for its settings, by type. The mod has no values for Day Length (type 7).</summary>
    public static readonly IReadOnlyList<(string English, string Chinese)> TypeNames = new[]
    {
        ("Starting Funds", "开局资本"),
        ("Prep Time", "觉醒时间"),
        ("Survival Consumption", "生存消耗"),
        ("Zombie Horde Intensity", "尸潮强度"),
        ("Extreme Weather", "极端天气"),
        ("Exploration Resources", "探索物资"),
        ("Day Length", "时间流速"),
        ("Self-Production", "自给产出"),
        ("Prices", "物价"),
        ("Power Load", "电力负担")
    };

    public static readonly IReadOnlyList<Knob> All = new[]
    {
        new Knob("StartingMoney", 1, 1, KnobShape.Plain, 0, 10, 0.05, "Starting money", "初始资金", "x"),
        new Knob("PrepHours", 2, 1, KnobShape.Hours, -9.5, 38, 0.5, "Hours added to prep time", "准备时间增减（小时）", "h"),
        new Knob("HungerSpeed", 3, 1, KnobShape.OnePlus, 0, 5, 0.05, "Hunger speed", "饱腹消耗速度", "x"),
        new Knob("Morale", 3, 2, KnobShape.Plain, -100, 100, 1, "Morale bonus", "心态加成", ""),
        new Knob("HealthRegen", 3, 3, KnobShape.OnePlus, 0, 5, 0.05, "Health regen speed", "生命自愈速度", "x"),
        new Knob("HealthFromItems", 3, 4, KnobShape.OnePlus, 0, 5, 0.05, "Health gained from items", "物品恢复生命", "x"),
        new Knob("ZombieDamage", 4, 1, KnobShape.Plain, 0, 5, 0.05, "Zombie damage", "丧尸伤害", "x"),
        new Knob("HordeSize", 4, 2, KnobShape.Plain, 0.05, 5, 0.05, "Horde size and zombie health", "尸潮数量与血量", "x"),
        new Knob("Crawlers", 4, 3, KnobShape.Crawler, 0.05, 1, 0.05, "Crawler count", "爬行者数量", "x"),
        new Knob("HarsherWeather", 5, 1, KnobShape.Plain, -1, 1, 0.05, "Daily chance of harsher weather (below 0: milder)", "每日天气变恶劣的几率（低于 0 为变温和）", ""),
        new Knob("ClearWeather", 5, 2, KnobShape.Plain, 0, 1, 0.05, "Daily chance bad weather clears", "每日坏天气转晴的几率", ""),
        new Knob("ExplorationLoot", 6, 1, KnobShape.Plain, 0, 5, 0.05, "Loot in exploration containers", "探索容器物资", "x"),
        new Knob("GroundLoot", 6, 2, KnobShape.Plain, 0, 5, 0.05, "Loot on the ground", "地面物资", "x"),
        new Knob("SeedChance", 8, 1, KnobShape.Plain, 0.05, 5, 0.05, "Seed chance from harvests", "收获时获得种子的几率", "x"),
        new Knob("GrowthTime", 8, 2, KnobShape.Plain, 0.05, 5, 0.05, "Crop growth time", "作物生长时间", "x"),
        new Knob("TrapCatch", 8, 3, KnobShape.Plain, 0.05, 5, 0.05, "Trap catch chance", "陷阱捕获概率", "x"),
        new Knob("TrapInterval", 8, 4, KnobShape.Plain, 0.05, 5, 0.05, "Time between trap catches", "陷阱捕获间隔", "x"),
        new Knob("CookTime", 8, 5, KnobShape.Plain, 0.05, 5, 0.05, "Cooking time", "烹饪时间", "x"),
        new Knob("DishQuality", 8, 6, KnobShape.Plain, -100, 100, 1, "Dish quality bonus", "料理品质加成", ""),
        new Knob("TradeValue", 9, 1, KnobShape.Plain, 0.05, 5, 0.05, "Price of goods at trading posts", "交易点商品价格", "x"),
        new Knob("TradeDiscount", 9, 2, KnobShape.Plain, 0, 5, 0.05, "Discounts trading posts give", "交易点对方让利", "x"),
        new Knob("Restock", 9, 3, KnobShape.Plain, 0, 5, 0.05, "Trading post shelf restock", "交易点货架补货", "x"),
        new Knob("PlanCost", 9, 4, KnobShape.Plain, 0, 5, 0.05, "Planning prices", "规划价格", "x"),
        new Knob("HomePower", 10, 1, KnobShape.Plain, 0.05, 5, 0.05, "Power use of furniture other than defenses", "防御设施以外的家具耗电", "x"),
        new Knob("DefensePower", 10, 2, KnobShape.Plain, 0.05, 5, 0.05, "Power use of defenses", "防御设施耗电", "x")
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
