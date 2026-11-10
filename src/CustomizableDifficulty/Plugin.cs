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
[BepInDependency(ToolkitGuid, ">=0.19.0")]
public sealed class Plugin : BasePlugin
{
    private const string Guid = OwnRules.Guid;
    private const string ToolkitGuid = "com.dev.survivallog.exiledtoolkit";
    private const string Version = "0.3.2";
    private const string GlobalSection = OwnRules.Section;
    private const string NewGameSection = "New game";

    private readonly List<(Knob Knob, ConfigEntry<string> Entry)> _globalEntries = new();
    private readonly HashSet<string> _reportedBadText = new();
    private ConfigEntry<string> _extraWaves = null!;
    private ConfigEntry<bool> _openFineTune = null!;
    private WorldRun _run = null!;
    private WorldLink _link = null!;
    private PrepFile _prep = null!;
    private bool _usedGlobal;
    private DifficultyPage _page = null!;
    private PresetFile _presets = null!;
    private PageMailbox _messages = null!;

    public override void Load()
    {
        BindSettings();

        var difficulty = new Difficulty(Rules.None);
        var rows = new GameRows(Write);
        var harmony = new Harmony(Guid);

        _link = new WorldLink(Write);
        _prep = new PrepFile(Path.Combine(Paths.ConfigPath, "customizable-difficulty-prep.json"), Write);
        _run = new WorldRun(difficulty, rows, _link, _prep, Write);
        _presets = new PresetFile(Path.Combine(Paths.ConfigPath, "customizable-difficulty-presets.json"), Write);
        _page = new DifficultyPage(() => PageData.Build(rows.Table() ?? new Table(), difficulty.Global, _presets.All, GameLanguage.IsChinese(), _openFineTune.Value, _link.Others()), Write);

        Write($"===== Customizable Difficulty {Version} started");

        WorldHooks.Apply(harmony, _run, _prep.Memory, Write);
        _messages = PageInbox.Listen(PageCommand.Prefix);

        var watched = new List<ConfigEntryBase> { _extraWaves, _openFineTune };

        foreach (var (_, entry) in _globalEntries) watched.Add(entry);

        ExiledToolkit.LiveSettings.Watch(UseGlobal, watched.ToArray());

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
            "Extra major horde waves for every world that has not set its own on the new-game screen. Default follows Zombie Horde Intensity (on at its third and fourth levels).\n" +
            "未在新游戏界面单独设置的存档是否「大尸潮波次+1」。Default 跟随「尸潮强度」（第三、四档开启）。",
            new AcceptableValueList<string>(CfgText.WaveChoices), WorldLink.Tag));
        _openFineTune = Config.Bind(NewGameSection, "OpenFineTune", false,
            "Open the fine-tune panel as soon as the difficulty screen opens. Off by default: the panel opens with its button.\n" +
            "打开难度界面时直接打开「微调」面板。默认关闭：点按钮打开面板。");
    }

    private static string Describe(Knob knob)
    {
        var range = $"{CfgText.Shown(knob.Min)} to {CfgText.Shown(knob.Max)}";
        var chineseRange = $"{CfgText.Shown(knob.Min)} 到 {CfgText.Shown(knob.Max)}";
        var english = $"{knob.English} for every world that has not set its own on the new-game screen. Blank follows the difficulty level picked. From {range}.";
        var chinese = $"{knob.Chinese}，用于未在新游戏界面单独设置的存档。留空则跟随所选难度档位。范围 {chineseRange}。";

        if (knob.Type == Knobs.FundsType)
        {
            english += " Paid at the start of a run, so a change during a run applies from the next restart.";
            chinese += "开局时发放，所以游戏中修改会从下次重开本轮起生效。";
        }
        else if (knob.Type == Knobs.PrepType)
        {
            english += " The game adds this to its prep time and never goes under 30 minutes. A change during a run applies from the next restart.";
            chinese += "在游戏的准备时间上增减，总时长不会少于 30 分钟。游戏中修改会从下次重开本轮起生效。";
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
            _page.Refresh();

            return;
        }

        _usedGlobal = true;
        _run.UseGlobal(global);
        _page.Refresh();
        Write(global.IsEmpty ? "global defaults: all follow the level" : $"global defaults: {global.Count} set");
    }

    private void Tick()
    {
        while (_messages.TryTake(out var message)) Handle(PageCommand.Parse(message));

        _run.TakeChanges();
        _presets.ReportFailure();
        _prep.ReportFailure();

        if (!_run.IsInWorld) _page.Tick();
    }

    private void Handle(PageCommand command)
    {
        switch (command)
        {
            case PageCommand.Values values:
                _run.Difficulty.HoldForNewGame(values.Rules, EncodeOthers(values.Others));
                break;
            case PageCommand.SavePreset save:
                if (BuiltInPresets.IsBuiltInName(save.Preset.Name)) Write($"preset \"{save.Preset.Name}\" not saved: a built-in preset has that name");
                else if (_presets.Put(save.Preset)) Write($"preset \"{save.Preset.Name}\" saved");
                else Write($"preset \"{save.Preset.Name}\" not saved: {Presets.MaxPresets} presets already");

                _page.Refresh();
                break;
            case PageCommand.DeletePreset delete:
                if (_presets.Remove(delete.Name)) Write($"preset \"{delete.Name}\" deleted");

                _page.Refresh();
                break;
            case PageCommand.Unknown unknown:
                Write("unknown message from the difficulty screen: " + unknown.Text);
                break;
        }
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
