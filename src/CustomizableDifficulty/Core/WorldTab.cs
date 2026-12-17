using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;

namespace CustomizableDifficulty.Core;

/// <summary>One of the game's difficulty settings at one level, with the names the game's screen shows for it.</summary>
public sealed record GameParam(int Type, int Level, string ParamName, string LevelName, string EffectDesc);

/// <summary>
/// One of the game's presets: its id, the name and text the screen shows, its six levels, and its Time Flow level
/// (0 when it has none, as before Survival Log 1.1.22650), and any levels it sets after Time Flow (Struggling
/// Survivor's Self-Production, Prices and Power Load since Survival Log 1.2.24311).
/// </summary>
public sealed record GamePreset(int Id, string Name, string Desc, IReadOnlyList<int> Levels, bool IsDefault, int TimeFlow = 0, IReadOnlyList<int>? Extra = null);

/// <summary>How the Difficulty tab's changes reach the running world.</summary>
public static class WorldEdit
{
    /// <summary>The preset id the game keeps for levels that match none of its presets: its title reads Custom.</summary>
    public const int CustomPresetId = 0;

    /// <summary>
    /// The world rule values to change so the world holds what the tab sent: the stored number to set, or null to
    /// clear it. Only the rules the tab controls, and only those that differ, so a rule of a mod the tab doesn't
    /// show is never touched.
    /// </summary>
    public static List<(string Id, int? Stored)> Changes(IReadOnlyDictionary<string, int> current, IReadOnlyDictionary<string, int> wanted, IEnumerable<string> controlled)
    {
        var changes = new List<(string Id, int? Stored)>();
        var seen = new HashSet<string>();

        foreach (var id in controlled)
        {
            if (!seen.Add(id)) continue;

            var isSet = current.TryGetValue(id, out var now);

            if (wanted.TryGetValue(id, out var value))
            {
                if (!isSet || now != value) changes.Add((id, value));
            }
            else if (isSet)
            {
                changes.Add((id, null));
            }
        }

        return changes;
    }

    /// <summary>The lowest level the Struggling Survivor page takes for any of the six.</summary>
    public const int HardMinLevel = 2;

    /// <summary>
    /// The game's preset with exactly these six levels, this Time Flow and these extra levels, the lowest id when more
    /// than one has them; Custom when none does. A save from before Time Flow (0) matches on the six levels alone.
    /// A world started on Struggling Survivor (the only one whose save has extra levels) keeps that preset while all
    /// six stay at a level its page takes, whatever they are. The game's screen labels it the same way
    /// (Reducer_Web_DifficultySelect.MatchPresetId returns it for anything picked on that page).
    /// </summary>
    public static int MatchPreset(IReadOnlyList<int> levels, int timeFlow, IReadOnlyList<GamePreset> presets, IReadOnlyList<int>? extra = null)
    {
        var saveExtra = extra ?? Array.Empty<int>();

        if (saveExtra.Count > 0 && levels.All(l => l >= HardMinLevel) && presets.Where(p => p.Extra is { Count: > 0 }).OrderBy(p => p.Id).FirstOrDefault() is { } hard)
        {
            return hard.Id;
        }

        var match = presets
            .Where(p => p.Levels.SequenceEqual(levels) && (timeFlow == 0 || p.TimeFlow == 0 || p.TimeFlow == timeFlow))
            .Where(p => (p.Extra ?? Array.Empty<int>()).SequenceEqual(saveExtra))
            .OrderBy(p => p.Id)
            .FirstOrDefault();

        return match?.Id ?? CustomPresetId;
    }

    /// <summary>
    /// The levels a save holds after Time Flow: the six, an unused slot, Time Flow, then these. Only a world started
    /// on Struggling Survivor has them (Self-Production, Prices and Power Load, since Survival Log 1.2.24311).
    /// </summary>
    public static IReadOnlyList<int> SaveExtra(IReadOnlyList<int> saved) => saved.Skip(Knobs.Types + 2).ToList();
}

/// <summary>Everything the Difficulty tab draws from: the panel's data, plus the running world's own values and the game's names.</summary>
public static class TabData
{
    /// <summary>What the tab gets when it should not show: it takes itself off the Mods screen.</summary>
    public const string Hidden = "{\"shown\":false}";

    /// <summary>The tab shows only while its setting is on and a world the mod runs is loaded (never the tutorial or a challenge).</summary>
    public static bool IsShown(bool isOn, bool isInWorld) => isOn && isInWorld;

    /// <param name="panel">The panel's data, as <see cref="PageData.Build"/> makes it.</param>
    /// <param name="otherValues">The values the world sets for other mods' rules, serialized as the cfg holds them, by rule id.</param>
    /// <param name="seq">The number of the tab's last message the plugin took, so the tab can tell an old answer from the latest.</param>
    public static string Build(string panel, RunningWorld world, IReadOnlyDictionary<string, string> otherValues, IReadOnlyList<GameParam> gameParams, IReadOnlyList<GamePreset> gamePresets, int seq)
    {
        var data = JsonNode.Parse(panel) as JsonObject ?? new JsonObject();

        data["shown"] = true;
        data["seq"] = seq;
        data["world"] = WorldJson(world, otherValues);
        data["params"] = ParamsJson(gameParams);
        data["gamePresets"] = PresetsJson(gamePresets);

        return data.ToJsonString();
    }

    private static JsonObject WorldJson(RunningWorld world, IReadOnlyDictionary<string, string> otherValues)
    {
        var values = new JsonObject();

        foreach (var knob in Knobs.All)
        {
            if (world.Rules.Get(knob) is { } raw) values[knob.Key] = Math.Round(knob.ToShown(raw), 4);
        }

        var rules = new JsonObject();

        foreach (var pair in otherValues) rules[pair.Key] = pair.Value;

        return new JsonObject
        {
            // A world without levels (pure endless) has none to change. Only the six go to the tab, never Time Flow.
            ["levels"] = Knobs.Own(world.Levels) is { } levels ? IntArray(levels) : null,
            // Struggling Survivor's levels, which the tab shows values for but doesn't change.
            ["extraLevels"] = IntArray(ExtraLevels(world.Levels)),
            // A world started on Struggling Survivor: its six levels never go below that page's lowest.
            ["struggling"] = world.Levels is { Count: > Knobs.Types + 2 },
            ["values"] = values,
            ["extraWaves"] = world.Rules.ExtraWaves,
            ["rules"] = rules
        };
    }

    // The same shape the game's screen keeps in its state.params and state.presets, so the panel reads either.
    private static JsonArray ParamsJson(IReadOnlyList<GameParam> gameParams)
    {
        var array = new JsonArray();

        foreach (var p in gameParams)
        {
            array.Add(new JsonObject
            {
                ["paramType"] = p.Type,
                ["level"] = p.Level,
                ["paramName"] = p.ParamName,
                ["levelName"] = p.LevelName,
                ["effectDesc"] = p.EffectDesc
            });
        }

        return array;
    }

    private static JsonArray PresetsJson(IReadOnlyList<GamePreset> gamePresets)
    {
        var array = new JsonArray();

        foreach (var p in gamePresets)
        {
            array.Add(new JsonObject
            {
                ["presetId"] = p.Id,
                ["name"] = p.Name,
                ["desc"] = p.Desc,
                ["levels"] = IntArray(p.Levels),
                ["isDefault"] = p.IsDefault ? 1 : 0
            });
        }

        return array;
    }

    private static List<int> ExtraLevels(IReadOnlyList<int>? levels)
    {
        var extra = new List<int>();

        for (var type = Knobs.FirstExtraType; type <= Knobs.LastType; type++) extra.Add(Knobs.LevelOf(levels, type));

        return extra;
    }

    private static JsonArray IntArray(IReadOnlyList<int> values) => new(values.Select(v => (JsonNode?)v).ToArray());
}
