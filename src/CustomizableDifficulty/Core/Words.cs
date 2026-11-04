using System.Text.Json.Nodes;

namespace CustomizableDifficulty.Core;

/// <summary>Every word the fine-tune panel shows, in English and Simplified Chinese.</summary>
public static class Words
{
    private static readonly (string Key, string English, string Chinese)[] All =
    {
        ("open", "Fine-tune", "微调"),
        ("title", "Fine-tune difficulty", "微调难度"),
        ("hint", "Each slider starts at the level you picked. Values you change are saved with this world.", "每个滑块从所选档位的数值开始。改动过的数值会随这个存档保存。"),
        ("changed", "changed", "项已改"),
        ("default", "Default", "默认"),
        ("resetAll", "Reset all", "全部重置"),
        ("done", "Done", "完成"),
        ("extraWaves", "Extra major horde waves", "大尸潮波次+1"),
        ("on", "On", "开"),
        ("off", "Off", "关"),
        ("presets", "Presets", "预设"),
        ("none", "None", "无"),
        ("load", "Load", "载入"),
        ("save", "Save", "保存"),
        ("delete", "Delete", "删除"),
        ("namePlaceholder", "Preset name", "预设名称"),
        ("saved", "Preset saved", "预设已保存"),
        ("deleted", "Preset deleted", "预设已删除"),
        ("builtIn", "Built in", "内置"),
        ("nameTaken", "That name belongs to a built-in preset.", "这个名称属于内置预设。"),
        ("full", "Too many presets. Delete one first.", "预设太多了，请先删除一个。"),
        ("otherMods", "Other mods", "其他模组"),
        ("otherHint", "Settings other mods let a world set for itself. Changes here go to this world only; Global uses the mod's own setting.", "其他模组允许每个存档单独设置的选项。在这里的改动只对这个存档生效；「全局」使用该模组自己的设置。"),
        ("global", "Global", "全局"),
        ("badNumber", "Not a number this setting takes", "这个设置不接受这个数值"),
        ("prepNote", "The game adds this to its prep time and never goes under 30 minutes.", "在游戏的准备时间上增减，总时长不会少于 30 分钟。")
    };

    public static JsonObject Json(bool isChinese)
    {
        var words = new JsonObject();

        foreach (var (key, english, chinese) in All) words[key] = isChinese ? chinese : english;

        return words;
    }

    public static string Pick(string key, bool isChinese)
    {
        foreach (var (k, english, chinese) in All)
        {
            if (k == key) return isChinese ? chinese : english;
        }

        return key;
    }
}
