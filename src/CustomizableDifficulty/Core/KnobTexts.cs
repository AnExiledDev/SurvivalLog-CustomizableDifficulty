using System.Collections.Generic;
using ExiledToolkit.Kit;

namespace CustomizableDifficulty.Core;

/// <summary>The names of the difficulty settings and their values, in English and Simplified Chinese.</summary>
public static class KnobTexts
{
    /// <summary>The game's names for its settings, by type (type 1 first). The mod has no values for Day Length (type 7).</summary>
    public static readonly Phrase[] Types =
    {
        new("Starting Funds", "开局资本"),
        new("Prep Time", "觉醒时间"),
        new("Survival Consumption", "生存消耗"),
        new("Zombie Horde Intensity", "尸潮强度"),
        new("Extreme Weather", "极端天气"),
        new("Exploration Resources", "探索物资"),
        new("Day Length", "时间流速"),
        new("Self-Production", "自给产出"),
        new("Prices", "物价"),
        new("Power Load", "电力负担")
    };

    /// <summary>Each value's name, by its key. The config shows these.</summary>
    public static readonly IReadOnlyDictionary<string, Phrase> Names = new Dictionary<string, Phrase>
    {
        ["StartingMoney"] = new("Starting money", "初始资金"),
        ["PrepHours"] = new("Hours added to prep time", "准备时间增减（小时）"),
        ["HungerSpeed"] = new("Hunger speed", "饱腹消耗速度"),
        ["Morale"] = new("Morale bonus", "心态加成"),
        ["HealthRegen"] = new("Health regen speed", "生命自愈速度"),
        ["HealthFromItems"] = new("Health gained from items", "物品恢复生命"),
        ["ZombieDamage"] = new("Zombie damage", "丧尸伤害"),
        ["HordeSize"] = new("Horde size and zombie health", "尸潮数量与血量"),
        ["Crawlers"] = new("Crawler count", "爬行者数量"),
        ["HarsherWeather"] = new("Daily chance of harsher weather (below 0: milder)", "每日天气变恶劣的几率（低于 0 为变温和）"),
        ["ClearWeather"] = new("Daily chance bad weather clears", "每日坏天气转晴的几率"),
        ["ExplorationLoot"] = new("Loot in exploration containers", "探索容器物资"),
        ["GroundLoot"] = new("Loot on the ground", "地面物资"),
        ["SeedChance"] = new("Seed chance from harvests", "收获时获得种子的几率"),
        ["GrowthTime"] = new("Crop growth time", "作物生长时间"),
        ["TrapCatch"] = new("Trap catch chance", "陷阱捕获概率"),
        ["TrapInterval"] = new("Time between trap catches", "陷阱捕获间隔"),
        ["CookTime"] = new("Cooking time", "烹饪时间"),
        ["DishQuality"] = new("Dish quality bonus", "料理品质加成"),
        ["TradeValue"] = new("Price of goods at trading posts", "交易点商品价格"),
        ["TradeDiscount"] = new("Discounts trading posts give", "交易点对方让利"),
        ["Restock"] = new("Trading post shelf restock", "交易点货架补货"),
        ["PlanCost"] = new("Planning prices", "规划价格"),
        ["HomePower"] = new("Power use of furniture other than defenses", "防御设施以外的家具耗电"),
        ["DefensePower"] = new("Power use of defenses", "防御设施耗电")
    };

    /// <summary>The panel shows Prep Time as total hours and the weather values as two-way sliders, so their rows say that.</summary>
    public static readonly IReadOnlyDictionary<string, Phrase> PanelNames = new Dictionary<string, Phrase>
    {
        ["PrepHours"] = new("Prep time", "准备时间"),
        ["HarsherWeather"] = new("Weather turning harsher or milder", "天气变恶劣或变温和"),
        ["ClearWeather"] = new("Bad weather clearing up", "坏天气转晴")
    };

    /// <summary>The name a value's row has on the panel.</summary>
    public static Phrase PanelName(Knob knob) => PanelNames.TryGetValue(knob.Key, out var name) ? name : knob.Name;
}
