using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;
using ExiledToolkit.Web;

namespace CustomizableDifficulty.Core;

/// <summary>What the page calls answer.</summary>
public static class PageAnswer
{
    /// <summary>No difficulty screen open: Root.html has no DifficultySelect frame.</summary>
    public const string NoPage = "nopage";

    /// <summary>The screen is open but the panel script is not in it: just opened, or reloaded.</summary>
    public const string Missing = "missing";

    public const string Ok = "ok";

    /// <summary>Not from the page: nothing came back in time.</summary>
    public const string NoAnswer = "no answer";
}

/// <summary>
/// The JavaScript the plugin runs in the game's web view. It runs in Root.html; the difficulty screen is an iframe
/// whose page is DifficultySelect.html, so every call first finds that frame and then talks to the panel script in it.
/// </summary>
public static class PageCalls
{
    private const string Api = "w.__slcdiff";

    private const string FindFrame =
        "var fs=document.getElementsByTagName('iframe'),w=null;" +
        "for(var i=0;i<fs.length;i++){var c=fs[i].contentWindow;if(!c)continue;" +
        "try{if(!/DifficultySelect\\.html/i.test(String(c.location)))continue;}catch(e){continue;}w=c;break;}" +
        "if(!w)return '" + PageAnswer.NoPage + "';";

    public static readonly string Probe = Wrap($"return {Api}?'{PageAnswer.Ok}':'{PageAnswer.Missing}';");

    /// <summary>
    /// Runs the panel script inside the frame, so it sees the screen's state, then hands it its words (see
    /// <see cref="PanelTexts.ScreenWords"/>) and its data.
    /// </summary>
    public static string Install(string script, string words, string data) =>
        Wrap($"if(!{Api})w.eval({JsText.Literal(script)});if(!{Api})return 'install left nothing';{words}{Api}.init({data});return '{PageAnswer.Ok}';");

    private static string Wrap(string body) => "(function(){try{" + FindFrame + body + "}catch(e){return 'error: '+e;}})()";
}

/// <summary>
/// What Copy code or Paste code did, for the panel to show once. Each note has a new id, so the panel shows it only
/// the first time its data carries it, however often the data is sent again.
/// </summary>
/// <param name="Kind">"copy" or "paste".</param>
/// <param name="WordKey">The note in <see cref="PanelTexts.Notes"/>; "{name}" in it is filled with <paramref name="Name"/>.</param>
public sealed record PageNote(int Id, string Kind, bool IsOk, string WordKey, string? Name = null);

/// <summary>Everything the panel draws from, as one JSON object: sliders, the game's level values, global defaults and presets.</summary>
public static class PageData
{
    public static string Build(Table table, Rules global, IReadOnlyList<Preset> presets, bool isChinese, bool openFineTune, IReadOnlyList<OtherRule>? others = null, bool shareCodes = false, PageNote? note = null, string? held = null)
    {
        var knobs = new JsonArray();

        foreach (var knob in Knobs.All)
        {
            var levels = new JsonArray();

            for (var level = 1; level <= Knobs.Levels; level++) levels.Add(Round(knob.ToShown(table[knob.Type, level, knob.Slot])));

            knobs.Add(new JsonObject
            {
                ["key"] = knob.Key,
                ["type"] = knob.Type,
                ["name"] = KnobTexts.PanelName(knob).Pick(isChinese),
                ["min"] = knob.Min,
                ["max"] = knob.Max,
                ["step"] = knob.Step,
                ["unit"] = knob.Unit,
                ["levels"] = levels,
                ["global"] = global.Get(knob) is { } raw ? Round(knob.ToShown(raw)) : null
            });
        }

        var types = new JsonArray();

        foreach (var type in KnobTexts.Types) types.Add(type.Pick(isChinese));

        var data = new JsonObject
        {
            ["title"] = new JsonObject { ["en"] = PanelTexts.TabTitle.Pick(false), ["zh"] = PanelTexts.TabTitle.Pick(true) },
            ["types"] = types,
            ["knobs"] = knobs,
            ["globalWaves"] = global.ExtraWaves,
            ["builtIn"] = BuiltInJson(isChinese),
            ["builtInNames"] = new JsonArray(BuiltInPresets.Names().Select(name => (JsonNode?)name).ToArray()),
            ["presets"] = PresetsJson(presets),
            ["open"] = openFineTune,
            ["rules"] = OthersJson(others ?? System.Array.Empty<OtherRule>(), isChinese),
            ["shareCodes"] = shareCodes,
            ["note"] = note == null ? null : NoteJson(note, isChinese),
            ["held"] = held == null ? null : JsonNode.Parse(held)
        };

        return data.ToJsonString();
    }

    public static JsonObject NoteJson(PageNote note, bool isChinese) => new()
    {
        ["id"] = note.Id,
        ["kind"] = note.Kind,
        ["ok"] = note.IsOk,
        ["text"] = PanelTexts.Note(note.WordKey, isChinese).Replace("{name}", note.Name ?? "")
    };

    public static JsonArray OthersJson(IReadOnlyList<OtherRule> others, bool isChinese)
    {
        var array = new JsonArray();

        foreach (var rule in OtherRule.BySection(others))
        {
            var choices = new JsonArray();

            foreach (var choice in rule.Choices) choices.Add(choice);

            array.Add(new JsonObject
            {
                ["id"] = rule.Id,
                ["mod"] = rule.Mod,
                ["section"] = rule.Section,
                ["key"] = rule.Key,
                ["text"] = rule.Text(isChinese),
                ["kind"] = rule.Kind,
                ["choices"] = choices,
                ["global"] = rule.Global,
                ["min"] = rule.Min,
                ["max"] = rule.Max
            });
        }

        return array;
    }

    public static JsonArray PresetsJson(IReadOnlyList<Preset> presets)
    {
        var array = new JsonArray();

        foreach (var preset in presets) array.Add(Presets.ToJson(preset));

        return array;
    }

    /// <summary>The mod's own presets, named and described in the game's language.</summary>
    public static JsonArray BuiltInJson(bool isChinese)
    {
        var array = new JsonArray();

        foreach (var builtIn in BuiltInPresets.All)
        {
            var item = Presets.ToJson(builtIn.Preset with { Name = builtIn.Name.Pick(isChinese) });
            item["desc"] = builtIn.Desc.Pick(isChinese);
            array.Add(item);
        }

        return array;
    }

    private static double Round(double value) => System.Math.Round(value, 4);
}
