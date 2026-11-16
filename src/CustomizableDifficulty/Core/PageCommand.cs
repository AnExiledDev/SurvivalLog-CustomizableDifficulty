using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace CustomizableDifficulty.Core;

/// <summary>A message from the page script, sent as <c>slmod|cdiff|verb|payload</c>. Anything malformed parses to Unknown.</summary>
public abstract record PageCommand
{
    public const string Prefix = "slmod|cdiff|";

    /// <summary>What the fine-tune panel holds right now: the values the player set and the extra-waves choice.</summary>
    /// <param name="Others">Other mods' world rules the panel sets, by rule id, as the cfg would hold them.</param>
    /// <param name="Held">The panel's state as JSON (levels, values, extra waves, rules), handed back to the panel when it opens again.</param>
    public sealed record Values(Rules Rules, IReadOnlyDictionary<string, string> Others, string Held = "{}") : PageCommand;

    /// <summary>
    /// What the Difficulty tab holds for the world being played: its own values, the values it sets for other mods'
    /// rules, and its levels (null for a world without levels). <paramref name="Seq"/> counts the tab's messages, so
    /// the tab can tell the answer to its latest change from an older one.
    /// </summary>
    public sealed record World(Rules Rules, IReadOnlyDictionary<string, string> Others, IReadOnlyList<int>? Levels, int Seq) : PageCommand;

    /// <summary>A call reached a page that has no tab script, so it has to be installed again.</summary>
    public sealed record NoScript : PageCommand;

    public sealed record SavePreset(Preset Preset) : PageCommand;

    public sealed record DeletePreset(string Name) : PageCommand;

    /// <summary>A box on the panel took focus (true) or let it go (false), sent as <c>focus|1</c> or <c>focus|0</c>.</summary>
    public sealed record Focus(bool IsTyping) : PageCommand;

    /// <summary>Copy code on one of the player's presets, by name.</summary>
    public sealed record CopyCode(string Name) : PageCommand;

    /// <summary>The text in the paste box, as the player pasted it.</summary>
    public sealed record PasteCode(string Text) : PageCommand;

    public sealed record Unknown(string Text) : PageCommand;

    public static bool IsOurs(string? message) => message != null && message.StartsWith(Prefix, StringComparison.Ordinal);

    public static PageCommand Parse(string message)
    {
        if (!IsOurs(message)) return new Unknown(message);

        var rest = message.Substring(Prefix.Length);
        var bar = rest.IndexOf('|');
        var verb = bar < 0 ? rest : rest.Substring(0, bar);
        var payload = bar < 0 ? "" : rest.Substring(bar + 1);

        try
        {
            return verb switch
            {
                "values" => (PageCommand?)ParseValues(payload) ?? new Unknown(message),
                "world" => (PageCommand?)ParseWorld(payload) ?? new Unknown(message),
                "noscript" => new NoScript(),
                "save" => JsonNode.Parse(payload) is JsonObject item && Presets.Read(item) is { } preset ? new SavePreset(preset) : new Unknown(message),
                "delete" => Presets.Clean(payload) is { } name ? new DeletePreset(name) : new Unknown(message),
                "focus" => payload is "1" or "0" ? new Focus(payload == "1") : new Unknown(message),
                "copy" => Presets.Clean(payload) is { } copied ? new CopyCode(copied) : new Unknown(message),
                // A JSON string, so the pasted text may hold anything, bars and line breaks included.
                "paste" => JsonNode.Parse(payload) is JsonValue pasted && pasted.TryGetValue<string>(out var text) ? new PasteCode(text) : new Unknown(message),
                _ => new Unknown(message)
            };
        }
        catch (JsonException)
        {
            return new Unknown(message);
        }
    }

    private static Values? ParseValues(string payload)
    {
        if (JsonNode.Parse(payload) is not JsonObject item) return null;

        var (shown, waves, others) = ReadPanel(item);
        var held = new JsonObject
        {
            ["values"] = new JsonObject(shown.Select(p => KeyValuePair.Create(p.Key, (JsonNode?)p.Value))),
            ["extraWaves"] = waves,
            ["rules"] = new JsonObject(others.Select(p => KeyValuePair.Create(p.Key, (JsonNode?)p.Value)))
        };

        // The level picked for each of the screen's six settings, so the panel can put the screen back where it was.
        if (ReadLevels(item["levels"]) is { } levels) held["levels"] = new JsonArray(levels.Select(l => (JsonNode?)l).ToArray());

        return new Values(Rules.FromShown(shown, waves), others, held.ToJsonString());
    }

    // Levels are optional, for a world without them, but levels that are there and wrong make the message malformed.
    private static World? ParseWorld(string payload)
    {
        if (JsonNode.Parse(payload) is not JsonObject item) return null;

        var sentLevels = item["levels"];
        var levels = ReadLevels(sentLevels);

        if (sentLevels != null && levels == null) return null;

        var seq = item["seq"] is JsonValue s && s.TryGetValue<int>(out var number) ? number : 0;
        var (shown, waves, others) = ReadPanel(item);

        return new World(Rules.FromShown(shown, waves), others, levels, seq);
    }

    private static (Dictionary<string, double> Shown, bool? Waves, Dictionary<string, string> Others) ReadPanel(JsonObject item)
    {
        var shown = new Dictionary<string, double>();

        if (item["values"] is JsonObject values)
        {
            foreach (var pair in values)
            {
                if (pair.Value is JsonValue v && v.TryGetValue<double>(out var value)) shown[pair.Key] = value;
            }
        }

        bool? waves = item["extraWaves"] is JsonValue w && w.TryGetValue<bool>(out var flag) ? flag : null;
        var others = new Dictionary<string, string>();

        if (item["rules"] is JsonObject rules)
        {
            foreach (var pair in rules)
            {
                if (pair.Value is JsonValue v && v.TryGetValue<string>(out var text) && !string.IsNullOrWhiteSpace(text)) others[pair.Key] = text.Trim();
            }
        }

        return (shown, waves, others);
    }

    /// <summary>Six levels from 1 to 4, one for each of the screen's settings; null for anything else.</summary>
    private static List<int>? ReadLevels(JsonNode? node)
    {
        if (node is not JsonArray array || array.Count != Knobs.Types) return null;

        var levels = new List<int>(Knobs.Types);

        foreach (var level in array)
        {
            if (level is not JsonValue v || !v.TryGetValue<int>(out var n) || n is < 1 or > Knobs.Levels) return null;

            levels.Add(n);
        }

        return levels;
    }
}
