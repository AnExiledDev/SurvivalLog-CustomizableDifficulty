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
        ("nameTaken", "A built-in preset already has that name.", "已有内置预设使用这个名称。"),
        ("full", "Too many presets. Delete one first.", "预设太多了，请先删除一个。"),
        ("copyCode", "Copy code", "复制代码"),
        ("update", "Update", "更新"),
        ("pasteCode", "Paste code", "粘贴代码"),
        ("pastePlaceholder", "Paste a preset code here", "在这里粘贴预设代码"),
        ("add", "Add", "添加"),
        ("copied", "Code copied. Paste it anywhere to share this preset.", "代码已复制。粘贴到任何地方即可分享这个预设。"),
        ("copyFailed", "Could not copy the code.", "无法复制代码。"),
        ("added", "Added \"{name}\" to Yours.", "已将「{name}」添加到「我的预设」。"),
        ("codeEmpty", "Paste a code first.", "请先粘贴代码。"),
        ("codeNotACode", "That isn't a preset code. Use Copy code on a preset to make one.", "这不是预设代码。在预设上点「复制代码」即可生成。"),
        ("codeModManager", "That is a Mod Manager profile code. Paste it on the Mods screen.", "这是 Mod Manager 的配置方案代码，请粘贴到「模组」界面。"),
        ("codeBroken", "This code is broken or cut short. Copy it again.", "这个代码已损坏或不完整，请重新复制。"),
        ("codeTooBig", "This code is too long to be a preset code.", "这个代码太长，不是预设代码。"),
        ("otherMods", "Other mods", "其他模组"),
        ("otherHint", "Settings from other mods that each world can have on its own. A change here applies to this world only. Leave one on Global and the world uses that mod's normal setting.", "其他模组里可以按存档单独设置的选项。在这里的改动只对这个存档生效。选「全局」则使用该模组平时的设置。"),
        ("global", "Global", "全局"),
        ("badNumber", "This setting does not take that value.", "这个设置不接受这个值。"),
        ("prepNote", "This is added to the base prep time, and the total never goes under 30 minutes.", "在基础准备时间上增减，总时长不会少于 30 分钟。")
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
