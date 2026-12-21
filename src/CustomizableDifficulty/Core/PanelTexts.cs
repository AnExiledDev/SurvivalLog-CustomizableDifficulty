using ExiledToolkit.Kit;
using ExiledToolkit.Web;

namespace CustomizableDifficulty.Core;

/// <summary>
/// Every line the fine-tune panel and the Difficulty tab show, in English and Simplified Chinese. page.js has no text
/// in it: it reads these by name, sent in the game's language (see <see cref="ScreenWords"/>).
/// </summary>
public static class PanelTexts
{
    /// <summary>The Difficulty tab's name on the Mods screen.</summary>
    public static readonly Phrase TabTitle = new("Difficulty", "难度");

    /// <summary>The presets that come with the mod (see <see cref="BuiltInPresets"/>).</summary>
    public static readonly Phrase Builder = new("Builder", "安心建造");

    public static readonly Phrase BuilderDesc = new(
        "For building and playing the story: lots of money and prep time, weak zombies, calm weather and double loot.",
        "适合安心建造和玩剧情：资金和准备时间充足，丧尸很弱，天气平稳，物资翻倍。");

    public static readonly Phrase Scavenger = new("Scavenger", "拾荒求生");

    public static readonly Phrase ScavengerDesc = new(
        "Weak zombies, but half the money, fast hunger and little loot. You'll have to plan every trip out.",
        "丧尸较弱，但资金减半、饿得快、物资稀少。每次出门都要算好。");

    public static readonly Phrase Nightmare = new("Nightmare", "噩梦");

    public static readonly Phrase NightmareDesc = new(
        "Harder than every level at its hardest: 5.5 hours to prepare, hordes twice as strong, and health never comes back on its own.",
        "比所有档位都调到最难还难：只有 5.5 小时准备，尸潮强度翻倍，生命不会自己恢复。");

    /// <summary>What Copy code or Paste code did, by the name a <see cref="PageNote"/> gives; "{name}" is the preset's name.</summary>
    public static readonly (string Name, Phrase Text)[] Notes =
    {
        ("copied", new("Code copied. Paste it anywhere to share this preset.", "代码已复制。粘贴到任何地方即可分享这个预设。")),
        ("copyFailed", new("Could not copy the code.", "无法复制代码。")),
        ("added", new("Added \"{name}\" to Yours.", "已将「{name}」添加到「我的预设」。")),
        ("full", new("Too many presets. Delete one first.", "预设太多了，请先删除一个。")),
        ("codeEmpty", new("Paste a code first.", "请先粘贴代码。")),
        ("codeNotACode", new("That isn't a preset code. Use Copy code on a preset to make one.", "这不是预设代码。在预设上点「复制代码」即可生成。")),
        ("codeModManager", new("That is a Mod Manager profile code. Paste it on the Mods screen.", "这是 Mod Manager 的配置方案代码，请粘贴到「模组」界面。")),
        ("codeBroken", new("This code is broken or cut short. Copy it again.", "这个代码已损坏或不完整，请重新复制。")),
        ("codeTooBig", new("This code is too long to be a preset code.", "这个代码太长，不是预设代码。"))
    };

    /// <summary>Every line page.js reads, by name. The page fills in {n}, {name} and the rest.</summary>
    public static readonly (string Name, Phrase Text)[] Lines =
    {
        // Headings, buttons and notes around the values.
        ("tabDiff", new("DIFFICULTY", "难度")),
        ("tabMods", new("OTHER MODS", "其他模组")),
        ("deco", new("// FINE-TUNE", "// 微调")),
        ("changedN", new("<b>{n}</b> CHANGED", "已改 <b>{n}</b> 项")),
        ("onlyChanged", new("Changed only", "只看已改")),
        ("close", new("CLOSE", "关闭")),
        ("grpGame", new("The game's presets", "游戏预设")),
        ("grpMod", new("More presets", "更多预设")),
        ("grpYours", new("Yours", "我的预设")),
        ("grpSave", new("Save these settings", "保存当前设置")),
        ("yoursEmpty", new("Presets you save show up here.", "保存的预设会显示在这里，下次开新档时直接选用。")),
        ("builtIn", new("BUILT IN", "内置")),
        // {v} and {r} are the pmetaValues and pmetaRules counts.
        ("pmeta", new("{v} \u00b7 {r}", "{v} \u00b7 {r}")),
        ("pmetaNone", new("The levels only", "只有档位")),
        ("saveNote", new("Saves the six levels, every changed value and what you set for other mods.", "保存六个档位、所有改动的数值和你为其他模组设的值。")),
        ("replaceNote", new("You already have a preset with this name. Saving replaces it.", "已有同名的预设，保存会覆盖它。")),
        ("saved", new("Saved \"{name}\".", "已保存「{name}」。")),
        ("updated", new("Updated \"{name}\" to these settings.", "已把「{name}」更新为当前设置。")),
        ("loaded", new("Loaded \"{name}\".", "已载入「{name}」。")),
        ("deleted", new("Deleted \"{name}\".", "已删除「{name}」。")),
        ("undo", new("Undo", "撤销")),
        ("resetToast", new("Every value is back to its level.", "所有数值已回到各自档位。")),
        ("sectionToast", new("{type}: every value is back to {level}.", "{type}：所有数值已回到「{level}」。")),
        ("intro", new("<b>Pick a level for each setting, then drag a slider to change just that value.</b> The notches on a slider are the four levels. Click one to jump to it. Everything here is saved with this world.", "<b>先为每项设置选一个档位，再拖动滑块单独调整某个数值。</b>滑块上的刻度是四个档位，点一下就能跳过去。这里的设置都随这个存档保存。")),
        ("score", new("<b>Your score</b> only comes from the six levels. Changing values doesn't change it.", "<b>评分</b>只看六个档位，改数值不影响评分。")),
        ("emptyBig", new("NOTHING CHANGED", "没有改动")),
        ("emptyText", new("Every value matches its level.", "所有数值都与档位一致。")),
        ("emptyMods", new("Nothing from other mods is set for this world. Every mod uses its global setting.", "这个存档没有单独设置其他模组的选项，各模组都使用全局设置。")),
        ("tuned", new("{n} changed", "已改 {n} 项")),
        ("resetSection", new("Reset section \u21ba", "重置本节 \u21ba")),
        ("fineNote", new("Changed. {level} is {v}.", "已改。「{level}」档为 {v}。")),
        ("globalNote", new("Changed. Your global setting is {v}.", "已改。全局设置为 {v}。")),
        ("fromGlobal", new("From your global setting instead of {level}.", "使用全局设置，而不是「{level}」档的数值。")),
        ("past", new("Past the four levels.", "超出了四个档位。")),
        ("hordeWarn", new("Hordes above x2 can lower the frame rate.", "尸潮超过 x2 可能会降低帧率。")),
        ("prepRestart", new("After a game over, the next run starts from 12 h instead of 10, so you get {t} h.", "游戏结束后，下一轮从 12 小时算起，而不是 10 小时，所以你会有 {t} 小时。")),
        ("follow", new("Follow level ({v})", "跟随档位（{v}）")),
        ("wavesFollow", new("Follows the level: {v} at {level}.", "跟随档位：「{level}」为{v}。")),
        ("milder", new("MILDER", "更温和")),
        ("harsher", new("HARSHER", "更恶劣")),
        ("worldOnly", new("This world only. Global is {g}.", "仅对这个存档生效。全局为 {g}。")),
        ("globalChip", new("Global \u00b7 {g}", "全局 \u00b7 {g}")),
        ("usesGlobal", new("Uses the global setting: {g}.", "使用全局设置：{g}。")),
        ("tagMark", new("\u25c6 {n} tuned", "\u25c6 已调 {n}")),
        ("resetAll", new("Reset all", "全部重置")),
        ("done", new("Done", "完成")),
        ("tabIntro", new("<b>Changes here take effect right away</b> and are saved with this world. The notches on a slider are the four levels. Click one to jump to it.", "<b>这里的改动立刻生效</b>，并随这个存档保存。滑块上的刻度是四个档位，点一下就能跳过去。")),
        ("levelsNote", new("Changing a level changes your score. Extra major horde waves depend on the {siege} level, and adaptive waves only come at {standard}.", "改档位会改变评分。「大尸潮波次+1」取决于「{siege}」的档位，自适应尸潮只在「{standard}」档出现。")),
        ("noLevels", new("This world has no difficulty levels, so only the values can be changed here.", "这个存档没有难度档位，这里只能修改数值。")),
        ("restartFunds", new("You get starting money when a run starts, so a change here takes effect after your next restart.", "初始资金在每轮开始时发放，所以这里的改动要下次重开才生效。")),
        ("restartPrep", new("The countdown that is running keeps its time. A change here takes effect after your next restart.", "正在进行的倒计时不变，这里的改动要下次重开才生效。")),
        ("extraTab", new("This world's level for it was set when the world started and can't be changed here. The sliders here still work.", "这个存档这一项的档位在开局时就定了，这里不能改。这里的滑块照样生效。")),

        // Presets, the save and paste boxes, and other mods.
        ("open", new("Fine-tune", "微调")),
        ("extraWaves", new("Extra major horde waves", "大尸潮波次+1")),
        ("on", new("On", "开")),
        ("off", new("Off", "关")),
        ("save", new("Save", "保存")),
        ("delete", new("Delete", "删除")),
        ("namePlaceholder", new("Preset name", "预设名称")),
        ("nameTaken", new("A built-in preset already has that name.", "已有内置预设使用这个名称。")),
        ("full", new("Too many presets. Delete one first.", "预设太多了，请先删除一个。")),
        ("copyCode", new("Copy code", "复制代码")),
        ("update", new("Update", "更新")),
        ("pasteCode", new("Paste code", "粘贴代码")),
        ("pastePlaceholder", new("Paste a preset code here", "在这里粘贴预设代码")),
        ("add", new("Add", "添加")),
        ("otherHint", new("Settings from other mods that this world can have its own value for. Changes here only apply to this world. Leave one on Global to use that mod's normal setting.", "其他模组里可以按存档单独设置的选项。在这里的改动只对这个存档生效。选「全局」则使用该模组平时的设置。")),
        ("global", new("Global", "全局")),
        ("badNumber", new("This setting does not take that value.", "这个设置不接受这个值。")),

        // What a value means, against Standard: <key>.more and .less with {p} for how far, .same, and .zero when the
        // value turns the thing off. Morale, dish quality and the two weather chances read as the amount itself. Morale
        // and dish quality count points, so their .more and .less are in Counts.
        ("PrepHours.total", new("{t} h to get ready before the disaster (Standard: 10 h).", "灾难前有 {t} 小时准备（标准为 10 小时）。")),
        ("Morale.same", new("Morale settles where it does on Standard.", "心态与标准相同。")),
        ("HarsherWeather.same", new("No daily chance of the weather turning harsher or milder.", "天气不会每天额外变恶劣或变温和。")),
        ("HarsherWeather.more", new("Each day there is a {p}% chance the weather turns one step harsher.", "每天有 {p}% 的几率天气变得更恶劣一级。")),
        ("HarsherWeather.less", new("Each day there is a {p}% chance the weather turns one step milder.", "每天有 {p}% 的几率天气变得更温和一级。")),
        ("DishQuality.same", new("Dishes come out at the same quality as Standard.", "料理品质与标准相同。")),
        ("ClearWeather.same", new("Bad weather has no daily chance to clear up.", "坏天气没有每天转晴的几率。")),
        ("ClearWeather.more", new("Each day there is a {p}% chance bad weather clears up.", "每天有 {p}% 的几率坏天气转晴。")),
        ("StartingMoney.more", new("{p}% more starting money than Standard.", "初始资金比标准多 {p}%。")),
        ("StartingMoney.less", new("{p}% less starting money than Standard.", "初始资金比标准少 {p}%。")),
        ("StartingMoney.same", new("The same starting money as Standard.", "初始资金与标准相同。")),
        ("StartingMoney.zero", new("No starting money at all.", "开局没有任何资金。")),
        ("HungerSpeed.more", new("You get hungry {p}% faster than Standard.", "饱腹下降比标准快 {p}%。")),
        ("HungerSpeed.less", new("You get hungry {p}% slower than Standard.", "饱腹下降比标准慢 {p}%。")),
        ("HungerSpeed.same", new("You get hungry as fast as Standard.", "饱腹下降速度与标准相同。")),
        ("HungerSpeed.zero", new("You never get hungry.", "永远不会饿。")),
        ("HealthRegen.more", new("Health comes back {p}% faster than Standard.", "生命自愈比标准快 {p}%。")),
        ("HealthRegen.less", new("Health comes back {p}% slower than Standard.", "生命自愈比标准慢 {p}%。")),
        ("HealthRegen.same", new("Health comes back as fast as Standard.", "生命自愈速度与标准相同。")),
        ("HealthRegen.zero", new("Health never comes back on its own.", "生命不会自己恢复。")),
        ("HealthFromItems.more", new("Items heal {p}% more than Standard.", "物品恢复的生命比标准多 {p}%。")),
        ("HealthFromItems.less", new("Items heal {p}% less than Standard.", "物品恢复的生命比标准少 {p}%。")),
        ("HealthFromItems.same", new("Items heal as much as Standard.", "物品恢复的生命与标准相同。")),
        ("HealthFromItems.zero", new("Items heal nothing.", "物品不再恢复生命。")),
        ("ZombieDamage.more", new("Zombies hit {p}% harder than Standard.", "丧尸伤害比标准高 {p}%。")),
        ("ZombieDamage.less", new("Zombies do {p}% less damage than Standard.", "丧尸伤害比标准低 {p}%。")),
        ("ZombieDamage.same", new("Zombies hit as hard as Standard.", "丧尸伤害与标准相同。")),
        ("ZombieDamage.zero", new("Zombies do no damage at all.", "丧尸完全不造成伤害。")),
        ("HordeSize.more", new("Hordes are {p}% bigger and tougher than Standard.", "尸潮数量与血量比标准多 {p}%。")),
        ("HordeSize.less", new("Hordes are {p}% smaller and weaker than Standard.", "尸潮数量与血量比标准少 {p}%。")),
        ("HordeSize.same", new("Hordes are the same as Standard.", "尸潮与标准相同。")),
        ("Crawlers.more", new("{p}% more crawlers than Standard.", "爬行者比标准多 {p}%。")),
        ("Crawlers.less", new("{p}% fewer crawlers than Standard.", "爬行者比标准少 {p}%。")),
        ("Crawlers.same", new("As many crawlers as Standard.", "爬行者数量与标准相同。")),
        ("ExplorationLoot.more", new("{p}% more loot in exploration containers than Standard.", "探索容器物资比标准多 {p}%。")),
        ("ExplorationLoot.less", new("{p}% less loot in exploration containers than Standard.", "探索容器物资比标准少 {p}%。")),
        ("ExplorationLoot.same", new("The same loot in containers as Standard.", "探索容器物资与标准相同。")),
        ("ExplorationLoot.zero", new("Exploration containers are always empty.", "探索容器永远是空的。")),
        ("GroundLoot.more", new("{p}% more loot on the ground than Standard.", "地面物资比标准多 {p}%。")),
        ("GroundLoot.less", new("{p}% less loot on the ground than Standard.", "地面物资比标准少 {p}%。")),
        ("GroundLoot.same", new("The same loot on the ground as Standard.", "地面物资与标准相同。")),
        ("GroundLoot.zero", new("There is never any loot on the ground.", "地上永远不会有物资。")),
        ("SeedChance.more", new("Harvests give seeds {p}% more often than Standard.", "收获时获得种子的几率比标准高 {p}%。")),
        ("SeedChance.less", new("Harvests give seeds {p}% less often than Standard.", "收获时获得种子的几率比标准低 {p}%。")),
        ("SeedChance.same", new("Harvests give seeds as often as Standard.", "收获时获得种子的几率与标准相同。")),
        ("GrowthTime.more", new("Crops take {p}% longer to grow than Standard.", "作物生长时间比标准长 {p}%。")),
        ("GrowthTime.less", new("Crops take {p}% less time to grow than Standard.", "作物生长时间比标准短 {p}%。")),
        ("GrowthTime.same", new("Crops take as long to grow as Standard.", "作物生长时间与标准相同。")),
        ("TrapCatch.more", new("Traps catch prey more often than Standard.", "陷阱捕到猎物比标准更频繁。")),
        ("TrapCatch.less", new("Traps catch prey less often than Standard.", "陷阱捕到猎物比标准更少。")),
        ("TrapCatch.same", new("Traps catch prey as often as Standard.", "陷阱捕到猎物的频率与标准相同。")),
        ("TrapInterval.more", new("Traps take {p}% longer between catches than Standard.", "陷阱两次捕获的间隔比标准长 {p}%。")),
        ("TrapInterval.less", new("Traps take {p}% less time between catches than Standard.", "陷阱两次捕获的间隔比标准短 {p}%。")),
        ("TrapInterval.same", new("Traps take as long between catches as Standard.", "陷阱两次捕获的间隔与标准相同。")),
        ("CookTime.more", new("Cooking takes {p}% longer than Standard.", "烹饪时间比标准长 {p}%。")),
        ("CookTime.less", new("Cooking takes {p}% less time than Standard.", "烹饪时间比标准短 {p}%。")),
        ("CookTime.same", new("Cooking takes as long as Standard.", "烹饪时间与标准相同。")),
        ("TradeValue.more", new("Goods on trading post shelves cost {p}% more than Standard.", "交易点货架上的货物比标准贵 {p}%。")),
        ("TradeValue.less", new("Goods on trading post shelves cost {p}% less than Standard.", "交易点货架上的货物比标准便宜 {p}%。")),
        ("TradeValue.same", new("Goods on trading post shelves cost the same as Standard.", "交易点货架上的货物价格与标准相同。")),
        ("TradeDiscount.more", new("Trading posts give {p}% bigger discounts than Standard.", "交易点的让利比标准多 {p}%。")),
        ("TradeDiscount.less", new("Trading posts give {p}% smaller discounts than Standard.", "交易点的让利比标准少 {p}%。")),
        ("TradeDiscount.same", new("Trading posts give the same discounts as Standard.", "交易点的让利与标准相同。")),
        ("TradeDiscount.zero", new("Trading posts give no discounts.", "交易点不再让利。")),
        ("Restock.more", new("Trading post shelves restock {p}% more goods than Standard.", "交易点货架补货比标准多 {p}%。")),
        ("Restock.less", new("Trading post shelves restock {p}% fewer goods than Standard.", "交易点货架补货比标准少 {p}%。")),
        ("Restock.same", new("Trading post shelves restock as much as Standard.", "交易点货架补货与标准相同。")),
        ("Restock.zero", new("Trading post shelves never restock.", "交易点货架不再补货。")),
        ("PlanCost.more", new("Plans cost {p}% more Planning Points than Standard.", "规划花费的信念点比标准多 {p}%。")),
        ("PlanCost.less", new("Plans cost {p}% fewer Planning Points than Standard.", "规划花费的信念点比标准少 {p}%。")),
        ("PlanCost.same", new("Plans cost as many Planning Points as Standard.", "规划花费的信念点与标准相同。")),
        ("PlanCost.zero", new("Plans cost no Planning Points.", "规划不花信念点。")),
        ("HomePower.more", new("Furniture other than defenses uses {p}% more power than Standard.", "防御设施以外的家具耗电比标准多 {p}%。")),
        ("HomePower.less", new("Furniture other than defenses uses {p}% less power than Standard.", "防御设施以外的家具耗电比标准少 {p}%。")),
        ("HomePower.same", new("Furniture other than defenses uses as much power as Standard.", "防御设施以外的家具耗电与标准相同。")),
        ("DefensePower.more", new("Defenses use {p}% more power than Standard.", "防御设施耗电比标准多 {p}%。")),
        ("DefensePower.less", new("Defenses use {p}% less power than Standard.", "防御设施耗电比标准少 {p}%。")),
        ("DefensePower.same", new("Defenses use as much power as Standard.", "防御设施耗电与标准相同。"))
    };

    /// <summary>
    /// The lines page.js reads for a count, by name: "name.one" for one and "name" for any other number. The count is
    /// {n}, {v}, {r} or {p}, filled in by the page.
    /// </summary>
    public static readonly (string Name, Counted Counted)[] Counts =
    {
        ("pmetaValues", new(new("{v} value", "{v} 项数值"), new("{v} values", "{v} 项数值"))),
        ("pmetaRules", new(new("{r} mod setting", "{r} 项模组设置"), new("{r} mod settings", "{r} 项模组设置"))),
        ("levelToast", new(
            new("{type} is now {level}. Its fine-tuned value went back to {level}.", "{type}已改为「{level}」，微调的数值已回到该档位。"),
            new("{type} is now {level}. The {n} values you changed under it went back to {level}.", "{type}已改为「{level}」，你改过的 {n} 项数值已回到该档位。"))),
        ("presetToast", new(
            new("Picked \"{name}\". The fine-tuned value was cleared.", "已选择「{name}」，微调的数值已清除。"),
            new("Picked \"{name}\". The {n} values you changed were reset.", "已选择「{name}」，你改过的 {n} 项数值已重置。"))),
        ("modsSub", new(new("{n} setting \u00b7 {s} set for this world", "{n} 项设置 \u00b7 已设 {s} 项"), new("{n} settings \u00b7 {s} set for this world", "{n} 项设置 \u00b7 已设 {s} 项"))),
        ("rules", new(new("<b>{n}</b> MOD SETTING", "已设 <b>{n}</b> 项模组设置"), new("<b>{n}</b> MOD SETTINGS", "已设 <b>{n}</b> 项模组设置"))),
        ("Morale.more", new(new("Morale settles {p} point higher than Standard.", "心态会稳定在比标准高 {p} 点的位置。"), new("Morale settles {p} points higher than Standard.", "心态会稳定在比标准高 {p} 点的位置。"))),
        ("Morale.less", new(new("Morale settles {p} point lower than Standard.", "心态会稳定在比标准低 {p} 点的位置。"), new("Morale settles {p} points lower than Standard.", "心态会稳定在比标准低 {p} 点的位置。"))),
        ("DishQuality.more", new(new("Dishes come out {p} quality point higher than Standard.", "料理品质比标准高 {p} 点。"), new("Dishes come out {p} quality points higher than Standard.", "料理品质比标准高 {p} 点。"))),
        ("DishQuality.less", new(new("Dishes come out {p} quality point lower than Standard.", "料理品质比标准低 {p} 点。"), new("Dishes come out {p} quality points lower than Standard.", "料理品质比标准低 {p} 点。"))),
    };

    /// <summary>The words for page.js in the difficulty screen. Its calls name the screen's frame w.</summary>
    public static readonly PageWords ScreenWords = new("w.__slcdWords", Lines, Counts);

    /// <summary>The words for page.js as the Difficulty tab, which runs in the game's main page.</summary>
    public static readonly PageWords TabWords = new("window.__slcdWords", Lines, Counts);

    /// <summary>A note's words in the game's language, or the name itself for a name that has none.</summary>
    public static string Note(string name, bool isChinese)
    {
        foreach (var (key, text) in Notes)
        {
            if (key == name) return text.Pick(isChinese);
        }

        return name;
    }
}
