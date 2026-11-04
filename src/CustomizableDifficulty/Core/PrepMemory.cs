using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;

namespace CustomizableDifficulty.Core;

/// <summary>
/// The save list works out each save's prep time left from the game's rows before any world is loaded, so it cannot
/// see a world's own Prep Time, which lives inside the save. This keeps that value by save file name, from each time
/// a world starts or changes it, so the list can show the time the world will really have.
/// </summary>
public sealed class PrepMemory
{
    public const int MaxSaves = 500;

    private readonly Dictionary<string, double> _byFile = new(StringComparer.OrdinalIgnoreCase);

    public int Count => _byFile.Count;

    public double? Get(string? file) => file != null && _byFile.TryGetValue(file, out var raw) ? raw : null;

    /// <summary>Keeps the world's own Prep Time (seconds), or forgets it for null. True when anything changed.</summary>
    public bool Set(string? file, double? raw)
    {
        if (string.IsNullOrEmpty(file)) return false;

        if (raw is not { } value) return _byFile.Remove(file);

        if (_byFile.TryGetValue(file, out var had) && had == value) return false;
        if (!_byFile.ContainsKey(file) && _byFile.Count >= MaxSaves) return false;

        _byFile[file] = value;

        return true;
    }

    /// <summary>
    /// The change in seconds the save list should add to the game's prep time for a save: the world's own value, then
    /// the global default; null when neither is set, so the game's own text, worked out from the level, is right.
    /// </summary>
    public int? ShownDelta(string? file, Rules global) => (Get(file) ?? global.Get(Knobs.Prep)) is { } raw ? (int)raw : null;

    public string Write()
    {
        var saves = new JsonObject();

        foreach (var pair in _byFile) saves[pair.Key] = pair.Value;

        return new JsonObject { ["prepSeconds"] = saves }.ToJsonString();
    }

    /// <summary>Anything that is not a number is dropped; a value outside Prep Time's slider is kept inside it.</summary>
    public static PrepMemory Parse(string text)
    {
        var memory = new PrepMemory();

        if (JsonNode.Parse(text) is JsonObject root && root["prepSeconds"] is JsonObject saves)
        {
            foreach (var pair in saves)
            {
                if (pair.Value is JsonValue v && v.TryGetValue<double>(out var raw) && !double.IsNaN(raw) && !double.IsInfinity(raw))
                {
                    var knob = Knobs.Prep;
                    memory.Set(pair.Key, knob.ToRaw(knob.Clamp(knob.ToShown(raw))));
                }
            }
        }

        return memory;
    }
}
