using System.Collections.Generic;
using System.IO;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using CustomizableDifficulty.Adapters;
using CustomizableDifficulty.Core;
using ExiledToolkit.Game;
using ExiledToolkit.Web;
using HarmonyLib;

namespace CustomizableDifficulty;

[BepInPlugin(Guid, "Customizable Difficulty", Version)]
[BepInDependency(ToolkitGuid, ">=0.25.0")]
public sealed class Plugin : BasePlugin
{
    private const string Guid = OwnRules.Guid;
    private const string ToolkitGuid = "com.dev.survivallog.exiledtoolkit";
    private const string Version = "0.8.5";
    private const string GlobalSection = OwnRules.Section;
    private const string NewGameSection = "New game";
    private const string EndlessSection = "Endless";
    private const string PresetsSection = "Presets";
    private const string InGameSection = "In game";

    private readonly List<(Knob Knob, ConfigEntry<string> Entry)> _globalEntries = new();
    private readonly HashSet<string> _reportedBadText = new();
    private ConfigEntry<string> _extraWaves = null!;
    private ConfigEntry<bool> _openFineTune = null!;
    private ConfigEntry<bool> _endlessScreen = null!;
    private ConfigEntry<bool> _mapPointsFall = null!;
    private ConfigEntry<float> _waveCountGrowth = null!;
    private ConfigEntry<float> _waveHpGrowth = null!;
    private ConfigEntry<bool> _crises = null!;
    private ConfigEntry<int> _crisesAtOnce = null!;
    private ConfigEntry<float> _dronePowerGrowth = null!;
    private ConfigEntry<bool> _shareCodes = null!;
    private ConfigEntry<bool> _difficultyTab = null!;
    private PageNote? _note;
    private WorldRun _run = null!;
    private WorldLink _link = null!;
    private PrepFile _prep = null!;
    private bool _usedGlobal;
    private DifficultyPage _page = null!;
    private PresetFile _presets = null!;
    private PageMailbox _messages = null!;
    // What the fine-tune panel last held, so leaving the screen and coming back keeps it. Kept until the game closes.
    private string? _held;
    private GameRows _rows = null!;
    private WorldTab _tab = null!;
    private readonly DifficultyNames _names = new();
    // The number of the Difficulty tab's last change the plugin took, sent back with the tab's data.
    private int _tabSeq;

    public override void Load()
    {
        BindSettings();

        var difficulty = new Difficulty(Rules.None);
        var rows = new GameRows(Write);
        var harmony = new Harmony(Guid);

        _rows = rows;
        _link = new WorldLink(Write);
        _prep = new PrepFile(Path.Combine(Paths.ConfigPath, "customizable-difficulty-prep.json"), Write);
        ExtraParamsHook.Init(harmony, Write);
        _run = new WorldRun(difficulty, rows, _link, _prep, new EndlessRows(Write), EndlessInPlay, ExtraParamsHook.Use, Write);
        _presets = new PresetFile(Path.Combine(Paths.ConfigPath, "customizable-difficulty-presets.json"), Write);
        _page = new DifficultyPage(() => PageData.Build(rows.Table() ?? new Table(), difficulty.Global, _presets.All, GameLanguage.IsChinese(), _openFineTune.Value, _link.Others(), _shareCodes.Value, _note, _held), Write);
        _tab = new WorldTab(IsTabShown, TabJson, Write);

        Write($"===== Customizable Difficulty {Version} started");

        WorldHooks.Apply(harmony, _run, _prep.Memory, Write);
        EndlessScreen.Apply(harmony, new EndlessStart(() => _endlessScreen.Value), Write);
        _messages = PageInbox.Listen(PageCommand.Prefix);

        var watched = new List<ConfigEntryBase> { _extraWaves, _openFineTune };

        foreach (var (_, entry) in _globalEntries) watched.Add(entry);

        ExiledToolkit.LiveSettings.Watch(UseGlobal, watched.ToArray());
        ExiledToolkit.LiveSettings.Watch(_run.UseEndless, _mapPointsFall, _waveCountGrowth, _waveHpGrowth, _crises, _crisesAtOnce, _dronePowerGrowth);
        ExiledToolkit.LiveSettings.Watch(RefreshPages, _shareCodes);
        // Turning it off takes the tab away on the next frame; turning it on brings it back.
        ExiledToolkit.LiveSettings.Watch(_tab.Tick, _difficultyTab);

        Ticker.Tick = Tick;
        Ticker.Log = Write;
        AddComponent<Ticker>();
    }

    private void BindSettings()
    {
        foreach (var knob in Knobs.All)
        {
            var entry = Config.Bind(GlobalSection, knob.Key, "", new ConfigDescription(Describe(knob), null, WorldLink.Tag));

            _globalEntries.Add((knob, entry));
        }

        _extraWaves = Config.Bind(GlobalSection, OwnRules.WavesKey, CfgText.Default, new ConfigDescription(
            "Turns the extra major horde waves on or off for every world that doesn't have its own value from the new-game screen. With Default you get them at Zombie Horde Intensity's third and fourth levels.\n" +
            "为没有在新游戏界面单独设置的存档开关「大尸潮波次+1」。选 Default 时，「尸潮强度」第三、四档会开启。",
            new AcceptableValueList<string>(CfgText.WaveChoices), WorldLink.Tag));
        _openFineTune = Config.Bind(NewGameSection, "OpenFineTune", false,
            "Opens the Fine-tune panel as soon as the difficulty screen opens. When it's off, press Fine-tune to open it.\n" +
            "打开难度界面时直接打开「微调」面板。关闭时点「微调」按钮打开。");
        // On by default: a new pure endless world gets the same difficulty screen a new story game does.
        _endlessScreen = Config.Bind(NewGameSection, "EndlessScreen", true,
            "Shows the difficulty screen when you start a new pure endless world, like a new story game. Turn it off to start pure endless the way the game does, with no difficulty levels picked.\n" +
            "开始新的纯净无尽存档时显示难度界面，和开始「新生存」时一样。关闭后按游戏原来的方式开始纯净无尽，不选难度档位。");
        // On by default: it only adds a button and a box, and doesn't change how the game plays.
        _shareCodes = Config.Bind(PresetsSection, "ShareCodes", true,
            "Shows a Copy code button on each of your presets and a Paste code box under Yours, so you can share presets as text. Turn it off to hide both.\n" +
            "在你的每个预设上显示「复制代码」按钮，并在「我的预设」下方显示粘贴代码的输入框，用文字分享预设。关闭后两者都不显示。");
        // On by default, like ShareCodes: it only adds a tab, and nothing changes until the player uses it.
        _difficultyTab = Config.Bind(InGameSection, "DifficultyTab", true,
            "Adds a Difficulty tab to this mod's page on Mod Manager's Mods screen while you play, so you can change the world's levels and values without leaving the game. Turn it off to hide the tab.\n" +
            "游戏中在 Mod Manager 的「模组」界面本模组的页面上添加「难度」标签页，不用退出就能修改当前存档的难度档位和数值。关闭后不显示该标签页。");
        BindEndless();
    }

    // World rules, like the Global values: a world can keep its own, set in the fine-tune panel's other mods tab or
    // in the Mod Manager. Each applies live.
    private void BindEndless()
    {
        _mapPointsFall = Config.Bind(EndlessSection, "MapPointsFall", true, new ConfigDescription(
            "In endless mode, map areas fall as the threat level goes up. Turn it off and no more areas fall. Areas that already fell stay fallen. If you turn it back on, the areas for every threat level you've reached fall the next time the save loads.\n" +
            "无尽模式中，威胁等级上升时地图区域会沦陷。关闭后不再有区域沦陷，已沦陷的区域不会恢复。重新开启后，下次读档时，已达到的各威胁等级的区域都会沦陷。",
            null, WorldLink.Tag));
        _waveCountGrowth = Config.Bind(EndlessSection, "WaveCountGrowth", 1f, new ConfigDescription(
            "How fast endless waves get bigger as the threat level goes up. 1 is normal, 0 keeps waves about the size they are at threat level 1, 2 is twice as fast. Takes effect from the next wave.\n" +
            "无尽模式中，尸潮人数随威胁等级增长的速度。1 为正常，0 让每波大约保持威胁等级 1 的人数，2 则增长快一倍。从下一波起生效。",
            new AcceptableValueRange<float>(0f, (float)Endless.MaxGrowth), WorldLink.Tag));
        _waveHpGrowth = Config.Bind(EndlessSection, "WaveHpGrowth", 1f, new ConfigDescription(
            "How fast endless zombies get tougher as the threat level goes up. 1 is normal, 0 keeps zombie health as it is at threat level 1, 2 is twice as fast. Takes effect from the next wave.\n" +
            "无尽模式中，丧尸生命值随威胁等级增长的速度。1 为正常，0 让丧尸保持威胁等级 1 的生命值，2 则增长快一倍。从下一波起生效。",
            new AcceptableValueRange<float>(0f, (float)Endless.MaxGrowth), WorldLink.Tag));
        _crises = Config.Bind(EndlessSection, "Crises", true, new ConfigDescription(
            "In endless mode, crises start at threat level 4. Turn it off and no new crises start. A crisis that already started still runs to the end.\n" +
            "无尽模式中，从威胁等级 4 起会出现危机。关闭后不再出现新的危机，正在进行的危机会照常结束。",
            null, WorldLink.Tag));
        _crisesAtOnce = Config.Bind(EndlessSection, "CrisesAtOnce", 0, new ConfigDescription(
            "How many crises can happen at once in endless mode. 0 is normal: none before threat level 4, then 1, then 2 from level 8 and 3 from level 12. 1 to 4 sets the number from threat level 4.\n" +
            "无尽模式中同时进行的危机数量上限。0 为正常：威胁等级 4 之前没有，之后为 1，8 级起为 2，12 级起为 3。1 到 4 则从威胁等级 4 起固定为该数量。",
            new AcceptableValueRange<int>(0, Endless.MaxCrisesAtOnce), WorldLink.Tag));
        _dronePowerGrowth = Config.Bind(EndlessSection, "DronePowerGrowth", 1f, new ConfigDescription(
            "How fast drone trade trips cost more power as the threat level goes up, in pure endless only. 1 is normal (up to 1.8 times the power, then back to normal from threat level 21). 0 keeps the normal cost. Takes effect from the next trip.\n" +
            "纯净无尽中，无人机交易出行的耗电随威胁等级增长的速度。1 为正常（最多 1.8 倍，威胁等级 21 起恢复正常），0 保持正常耗电。从下一次出行起生效。",
            new AcceptableValueRange<float>(0f, (float)Endless.MaxGrowth), WorldLink.Tag));
    }

    // The values in play: while a world keeps its own, the Toolkit plays them in the entries.
    private EndlessRules EndlessInPlay() => Endless.From(_mapPointsFall.Value, _waveCountGrowth.Value, _waveHpGrowth.Value, _crises.Value, _crisesAtOnce.Value, _dronePowerGrowth.Value);

    private static string Describe(Knob knob)
    {
        var range = $"{CfgText.Shown(knob.Min)} to {CfgText.Shown(knob.Max)}";
        var chineseRange = $"{CfgText.Shown(knob.Min)} 到 {CfgText.Shown(knob.Max)}";
        var english = $"{knob.English} for every world that doesn't have its own value from the new-game screen. Leave it blank to use the difficulty level you picked for that world. From {range}.";
        var chinese = $"{knob.Chinese}，用于没有在新游戏界面单独设置的存档。留空则使用这个存档所选的难度档位。范围 {chineseRange}。";

        if (knob.Type == Knobs.FundsType)
        {
            english += " You get it when a run starts, so a change during a run takes effect after your next restart.";
            chinese += "开局时发放，所以游戏中修改要下次重开才生效。";
        }
        else if (knob.Type == Knobs.PrepType)
        {
            english += " Prep time never goes below 30 minutes. A change during a run takes effect after your next restart.";
            chinese += "准备时间最少 30 分钟。游戏中修改要下次重开才生效。";
        }
        else if (knob.IsExtra)
        {
            english += " Only the Struggling Survivor page picks a level for this. On other pages it's x1 (0 for dish quality) unless you set it here.";
            chinese += "只有「艰难求生」页面会为这一项选档位。其他页面为 x1（料理品质为 0），除非在这里设置。";
        }

        return english + "\n" + chinese;
    }

    // While a world sets one of these values, the Toolkit plays the world's value in the entry; the cfg, and so the
    // global default, keeps its own.
    private void UseGlobal()
    {
        var shown = new Dictionary<string, double>();

        foreach (var (knob, entry) in _globalEntries)
        {
            var text = _link.GlobalValue(entry);

            if (string.IsNullOrWhiteSpace(text)) continue;

            if (CfgText.Number(text) is { } value) shown[knob.Key] = value;
            else if (_reportedBadText.Add(knob.Key + "=" + text)) Write($"{knob.Key} = \"{text}\" is not a number, so it follows the level");
        }

        var global = Rules.FromShown(shown, CfgText.Waves(_link.GlobalValue(_extraWaves)));

        if (_usedGlobal && global.SameAs(_run.Difficulty.Global))
        {
            RefreshPages();

            return;
        }

        _usedGlobal = true;
        _run.UseGlobal(global);
        RefreshPages();
        Write(global.IsEmpty ? "global defaults: all follow the level" : $"global defaults: {global.Count} set");
    }

    private void Tick()
    {
        while (_messages.TryTake(out var message)) Handle(PageCommand.Parse(message));

        // A world value changed somewhere else (the Mod Manager's own settings list, another mod): the tab shows it.
        if (_run.TakeChanges()) _tab.Refresh();

        _presets.ReportFailure();
        _prep.ReportFailure();

        if (!_run.IsInWorld) _page.Tick();
        else _page.ReleaseKeyboard();

        _tab.Tick();
    }

    private void RefreshPages()
    {
        _page.Refresh();
        _tab.Refresh();
    }

    private bool IsTabShown() => TabData.IsShown(_difficultyTab.Value, _run.IsInWorld);

    private string TabJson()
    {
        if (_run.Difficulty.World is not { } world) return TabData.Hidden;

        var panel = PageData.Build(_rows.Table() ?? new Table(), _run.Difficulty.Global, _presets.All, GameLanguage.IsChinese(), false, _link.Others(), _shareCodes.Value, _note);
        var otherValues = new Dictionary<string, string>();

        foreach (var pair in world.Others)
        {
            if (_link.Decode(pair.Key, pair.Value) is { } serialized) otherValues[pair.Key] = serialized;
        }

        return TabData.Build(panel, world, otherValues, _names.Params(), _names.Presets(), _tabSeq);
    }

    /// <summary>
    /// The Difficulty tab changed the world being played. New levels go into the save and the rows; each value that
    /// differs is set or cleared as the world's own, the same way the Mod Manager does it, so the save keeps it.
    /// </summary>
    private void ChangeWorld(PageCommand.World edit)
    {
        // Answered even when skipped, so the tab never waits on a change the plugin will not store.
        _tabSeq = edit.Seq;

        if (!IsTabShown())
        {
            Write("a change from the Difficulty tab came while the tab is off or no world is loaded, so it was skipped");

            return;
        }

        _run.TakeChanges();

        if (edit.Levels is { } levels) _run.ChangeLevels(levels, _names.Presets());

        var current = _run.Difficulty.WorldRuleValues() ?? new Dictionary<string, int>();
        var wanted = OwnRules.Encode(edit.Rules);

        _link.Others();

        foreach (var pair in EncodeOthers(edit.Others)) wanted[pair.Key] = pair.Value;

        var controlled = new List<string> { OwnRules.IdOf(OwnRules.WavesKey) };

        foreach (var knob in Knobs.All) controlled.Add(OwnRules.IdOf(knob.Key));

        controlled.AddRange(_link.Ids);

        foreach (var (id, stored) in WorldEdit.Changes(current, wanted, controlled)) _link.Apply(id, stored);

        _run.TakeChanges();
        _tab.Refresh();
    }

    private void Handle(PageCommand command)
    {
        switch (command)
        {
            case PageCommand.Values values:
                _held = values.Held;
                _run.Difficulty.HoldForNewGame(values.Rules, EncodeOthers(values.Others));
                break;
            case PageCommand.World edit:
                ChangeWorld(edit);
                break;
            case PageCommand.NoScript:
                _tab.Reinstall();
                break;
            case PageCommand.SavePreset save:
                if (BuiltInPresets.IsBuiltInName(save.Preset.Name)) Write($"preset \"{save.Preset.Name}\" not saved: a built-in preset has that name");
                else if (_presets.Put(save.Preset)) Write($"preset \"{save.Preset.Name}\" saved");
                else Write($"preset \"{save.Preset.Name}\" not saved: {Presets.MaxPresets} presets already");

                RefreshPages();
                break;
            case PageCommand.DeletePreset delete:
                if (_presets.Remove(delete.Name)) Write($"preset \"{delete.Name}\" deleted");

                RefreshPages();
                break;
            case PageCommand.Focus focus:
                _page.Typing(focus.IsTyping && !_run.IsInWorld);
                break;
            case PageCommand.CopyCode copy when _shareCodes.Value:
                CopyCode(copy.Name);
                break;
            case PageCommand.PasteCode paste when _shareCodes.Value:
                PasteCode(paste.Text);
                break;
            case PageCommand.CopyCode or PageCommand.PasteCode:
                Write("share codes are off, so Copy code and Paste code do nothing");
                break;
            case PageCommand.Unknown unknown:
                Write("unknown message from the difficulty screen: " + unknown.Text);
                break;
        }
    }

    private void CopyCode(string name)
    {
        var preset = FindPreset(name);

        if (preset == null)
        {
            Write($"preset \"{name}\" not copied: no preset has that name");
            Note("copy", false, "copyFailed");

            return;
        }

        try
        {
            UnityEngine.GUIUtility.systemCopyBuffer = PresetCode.Write(preset);
            Write($"preset \"{preset.Name}\" copied as a code");
            Note("copy", true, "copied");
        }
        catch (System.Exception e)
        {
            Write($"preset \"{preset.Name}\" not copied: {e.Message}");
            Note("copy", false, "copyFailed");
        }
    }

    // Adds the pasted preset to Yours and never loads it, so pasting a code can't change the world being set up.
    private void PasteCode(string text)
    {
        var pasted = PresetCode.Paste(text, _presets.All);

        if (pasted.Preset == null)
        {
            Write($"pasted code not added: {pasted.WordKey}");
            Note("paste", false, pasted.WordKey);
        }
        else if (_presets.Put(pasted.Preset))
        {
            Write($"preset \"{pasted.Preset.Name}\" added from a code");
            Note("paste", true, pasted.WordKey, pasted.Preset.Name);
        }
        else
        {
            Write($"pasted preset \"{pasted.Preset.Name}\" not added: {Presets.MaxPresets} presets already");
            Note("paste", false, "full");
        }
    }

    private Preset? FindPreset(string name)
    {
        foreach (var preset in _presets.All)
        {
            if (string.Equals(preset.Name, name, System.StringComparison.OrdinalIgnoreCase)) return preset;
        }

        return null;
    }

    private void Note(string kind, bool isOk, string wordKey, string? name = null)
    {
        _note = new PageNote((_note?.Id ?? 0) + 1, kind, isOk, wordKey, name);
        RefreshPages();
    }

    private Dictionary<string, int> EncodeOthers(IReadOnlyDictionary<string, string> others)
    {
        var stored = new Dictionary<string, int>();

        foreach (var pair in others)
        {
            if (_link.TryEncode(pair.Key, pair.Value, out var number)) stored[pair.Key] = number;
            else if (_reportedBadText.Add(pair.Key + "=" + pair.Value)) Write($"{pair.Key} = \"{pair.Value}\" is not a value that setting takes, so the new world uses global");
        }

        return stored;
    }

    private void Write(string message)
    {
        if (HookFailure.Is(message)) Log.LogError(message);
        else Log.LogInfo(message);
    }
}
