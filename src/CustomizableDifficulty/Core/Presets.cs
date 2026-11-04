using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace CustomizableDifficulty.Core;

/// <summary>
/// A player's saved setup: the six levels, the values set on top of them, the extra-waves choice, and what was set for
/// other mods (rule id to text). Rules is null for a preset that never stored them, so loading it leaves them alone.
/// </summary>
public sealed record Preset(string Name, IReadOnlyList<int> Levels, IReadOnlyDictionary<string, double> Shown, bool? ExtraWaves, IReadOnlyDictionary<string, string>? Rules = null);

/// <summary>
/// The player's presets as a JSON file. Reading never throws: a broken file reads as no presets (and is only replaced
/// once the player saves one). Names are compared without case, so saving under an existing name replaces it.
/// </summary>
public static class Presets
{
    public const int MaxNameLength = 40;
    public const int MaxPresets = 50;
    public const int MaxRules = 500;
    public const int MaxRuleText = 200;

    public static List<Preset> Parse(string? json)
    {
        var presets = new List<Preset>();

        if (string.IsNullOrWhiteSpace(json)) return presets;

        try
        {
            if (JsonNode.Parse(json) is not JsonArray array) return presets;

            foreach (var node in array)
            {
                if (node is JsonObject item && Read(item) is { } preset && presets.Count < MaxPresets && IndexOf(presets, preset.Name) < 0) presets.Add(preset);
            }
        }
        catch (JsonException)
        {
            presets.Clear();
        }

        return presets;
    }

    public static string Write(IReadOnlyList<Preset> presets)
    {
        var array = new JsonArray();

        foreach (var preset in presets) array.Add(ToJson(preset));

        // Through a writer: ToJsonString with options of our own throws on values that were added in code.
        using var buffer = new System.IO.MemoryStream();

        using (var writer = new Utf8JsonWriter(buffer, new JsonWriterOptions { Indented = true })) array.WriteTo(writer);

        return System.Text.Encoding.UTF8.GetString(buffer.ToArray());
    }

    public static JsonObject ToJson(Preset preset)
    {
        var levels = new JsonArray();
        var values = new JsonObject();

        foreach (var level in preset.Levels) levels.Add(level);

        foreach (var pair in preset.Shown) values[pair.Key] = pair.Value;

        var item = new JsonObject { ["name"] = preset.Name, ["levels"] = levels, ["values"] = values };

        if (preset.ExtraWaves is { } waves) item["extraWaves"] = waves;

        if (preset.Rules != null)
        {
            var rules = new JsonObject();

            foreach (var pair in preset.Rules) rules[pair.Key] = pair.Value;

            item["rules"] = rules;
        }

        return item;
    }

    /// <summary>
    /// A preset from the page or the file, cleaned: name trimmed and cut, levels 1 to 4, values clamped, unknown keys dropped.
    /// Other mods' values are kept by id as text even when that mod is not installed now; empty ones are dropped.
    /// </summary>
    public static Preset? Read(JsonObject item)
    {
        var name = Clean(item["name"] is JsonValue n && n.TryGetValue<string>(out var text) ? text : null);

        if (name == null) return null;

        var levels = new List<int>();

        if (item["levels"] is JsonArray levelArray)
        {
            foreach (var level in levelArray)
            {
                if (levels.Count < Knobs.Types && level is JsonValue v && v.TryGetValue<int>(out var number)) levels.Add(number is >= 1 and <= Knobs.Levels ? number : Knobs.StandardLevel);
            }
        }

        while (levels.Count < Knobs.Types) levels.Add(Knobs.StandardLevel);

        var shown = new Dictionary<string, double>();

        if (item["values"] is JsonObject values)
        {
            foreach (var pair in values)
            {
                if (Knobs.Find(pair.Key) is { } knob && pair.Value is JsonValue v && v.TryGetValue<double>(out var value)) shown[knob.Key] = knob.Clamp(value);
            }
        }

        bool? waves = item["extraWaves"] is JsonValue w && w.TryGetValue<bool>(out var flag) ? flag : null;

        Dictionary<string, string>? others = null;

        if (item["rules"] is JsonObject rules)
        {
            others = new Dictionary<string, string>();

            foreach (var pair in rules)
            {
                if (others.Count < MaxRules && pair.Key.Trim().Length > 0 && pair.Value is JsonValue r && r.TryGetValue<string>(out var value) && value.Trim() is { Length: > 0 and <= MaxRuleText } kept) others[pair.Key] = kept;
            }
        }

        return new Preset(name, levels, shown, waves, others);
    }

    /// <summary>Adds the preset, or replaces the one with the same name in place. Returns false when the list is full.</summary>
    public static bool Put(List<Preset> presets, Preset preset)
    {
        var at = IndexOf(presets, preset.Name);

        if (at >= 0)
        {
            presets[at] = preset;

            return true;
        }

        if (presets.Count >= MaxPresets) return false;

        presets.Add(preset);

        return true;
    }

    public static bool Remove(List<Preset> presets, string? name)
    {
        var at = IndexOf(presets, Clean(name) ?? "");

        if (at < 0) return false;

        presets.RemoveAt(at);

        return true;
    }

    public static string? Clean(string? name)
    {
        var trimmed = name?.Trim();

        if (string.IsNullOrEmpty(trimmed)) return null;

        return trimmed.Length > MaxNameLength ? trimmed.Substring(0, MaxNameLength) : trimmed;
    }

    private static int IndexOf(List<Preset> presets, string name) => presets.FindIndex(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));
}
