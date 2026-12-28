using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using CustomizableDifficulty.Core;
using ExiledToolkit.Game;
using ExiledToolkit.Web;
using GameCore.HotUpdate;

namespace CustomizableDifficulty.Adapters;

/// <summary>
/// Keeps page.js in the game's web UI as the Difficulty tab on this mod's page in the Mod Manager's Mods screen, while
/// a world the mod runs is loaded and the tab's setting is on. The script only registers the tab; the Mod Manager
/// draws it when the player opens it, so nothing runs while the Mods screen is closed beyond the Toolkit's probe.
/// Main thread only.
/// </summary>
internal sealed class WorldTab
{
    private const string WorldFlag = "window.__slcdWorld=true;";

    private readonly WebPage _page;
    private readonly Func<bool> _isWanted;
    private readonly Func<string> _data;
    private readonly Stopwatch _clock = Stopwatch.StartNew();
    private bool _wasWanted;

    /// <param name="isWanted">Whether the tab should show now.</param>
    /// <param name="data">Builds the tab's data; called only when it is sent.</param>
    public WorldTab(Func<bool> isWanted, Func<string> data, Action<string> log)
    {
        _isWanted = isWanted;
        _data = data;
        _page = new WebPage(typeof(Plugin).Assembly, "CustomizableDifficulty.page.js", "window.__slcdtab", PageCommand.Prefix + "noscript", log) { Name = "difficulty tab", Words = PanelTexts.TabWords.Script, ToolkitScripts = new[] { WebPage.Text, WebPage.Look } };
    }

    public void Tick()
    {
        var isWanted = _isWanted();

        if (isWanted != _wasWanted)
        {
            _wasWanted = isWanted;

            // Gone: the tab takes itself off the Mods screen. Back: it gets its data, or asks for the script.
            if (isWanted) Send();
            else _page.Call("init(" + TabData.Hidden + ")");
        }

        if (isWanted) _page.KeepInstalled(_clock.Elapsed.TotalSeconds);
    }

    /// <summary>The tab's data changed; a tab that shows gets it again.</summary>
    public void Refresh()
    {
        if (_isWanted()) Send();
    }

    /// <summary>The page lost the script (or never had it): sent again, in tab mode, with its data.</summary>
    public void Reinstall()
    {
        if (!_isWanted()) return;

        _page.Run(WorldFlag);

        if (_page.Install()) Send();
    }

    private void Send() => _page.Call("init(" + _data() + ")");
}

/// <summary>The names the game's difficulty screen shows, read from the game's tables in the game's language.</summary>
internal sealed class DifficultyNames
{
    private IntPtr _paramsFrom;
    private IntPtr _presetsFrom;
    private bool _wasChinese;
    private IReadOnlyList<GameParam> _params = Array.Empty<GameParam>();
    private IReadOnlyList<GamePreset> _presets = Array.Empty<GamePreset>();

    public IReadOnlyList<GameParam> Params()
    {
        Check();

        var rows = GameSingleton.Existing<ConfigManager>()?._Config_DifficultyParam_Dict;

        if (rows == null) return Array.Empty<GameParam>();

        if (rows.Pointer == _paramsFrom) return _params;

        var found = new List<GameParam>();

        for (var type = 1; type <= Knobs.LastType; type++)
        {
            for (var level = 1; level <= Knobs.Levels; level++)
            {
                if (rows.TryGetValue(type * 10 + level, out var row) && row != null) found.Add(new GameParam(type, level, Text(row.ParamName), Text(row.LevelName), Text(row.EffectDesc)));
            }
        }

        _paramsFrom = rows.Pointer;

        return _params = found;
    }

    public IReadOnlyList<GamePreset> Presets()
    {
        Check();

        var rows = GameSingleton.Existing<ConfigManager>()?._Config_DifficultyPreset_Dict;

        if (rows == null) return Array.Empty<GamePreset>();

        if (rows.Pointer == _presetsFrom) return _presets;

        var found = new List<GamePreset>();

        foreach (var row in rows.Values)
        {
            if (row?.Levels is not { Count: >= Knobs.Types } levels) continue;

            var copied = new List<int>(Knobs.Types);

            for (var i = 0; i < Knobs.Types; i++) copied.Add(levels[i]);

            // Since Survival Log 1.1.22650 a preset also sets Time Flow, its seventh level.
            var timeFlow = levels.Count > Knobs.Types ? levels[Knobs.Types] : 0;

            // Since 1.2.24311 Struggling Survivor also sets Self-Production, Prices and Power Load after Time Flow.
            var extra = new List<int>();

            for (var i = Knobs.Types + 1; i < levels.Count; i++) extra.Add(levels[i]);

            found.Add(new GamePreset(row.ID, Text(row.PresetName), Text(row.PresetDesc), copied, row.IsDefault != 0, timeFlow, extra));
        }

        _presetsFrom = rows.Pointer;

        return _presets = found.OrderBy(p => p.Id).ToList();
    }

    // A change of the game's language reads the names again.
    private void Check()
    {
        var isChinese = GameLanguage.IsChinese();

        if (isChinese == _wasChinese) return;

        _wasChinese = isChinese;
        _paramsFrom = IntPtr.Zero;
        _presetsFrom = IntPtr.Zero;
    }

    // The screen fills its names the same way: each is a key into the game's text.
    private static string Text(string? key)
    {
        if (string.IsNullOrEmpty(key)) return "";

        try
        {
            return ConstantTextTools.GetLocalText(key) ?? key;
        }
        catch (Exception)
        {
            return key;
        }
    }
}
