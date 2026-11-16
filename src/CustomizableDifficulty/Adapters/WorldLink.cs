using System;
using System.Collections.Generic;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using CustomizableDifficulty.Core;
using ExiledToolkit;

namespace CustomizableDifficulty.Adapters;

/// <summary>
/// The Toolkit's world rules: this mod keeps every world's values in its save and plays them through the Toolkit as
/// the world starts.
/// </summary>
internal sealed class WorldLink
{
    /// <summary>The tag that makes a live setting a world rule; the Toolkit reads it as plain text.</summary>
    public const string Tag = "ModManager.WorldRule";

    private readonly Action<string> _log;
    private readonly Dictionary<string, ConfigEntryBase> _byId = new();

    public WorldLink(Action<string> log)
    {
        _log = log;
    }

    /// <summary>Calls <paramref name="changed"/> each time a world value is set or cleared while a world plays.</summary>
    public void Listen(Action<string, int?> changed) => WorldRules.WorldValueChanged += changed;

    public void Begin(IReadOnlyDictionary<string, int> values)
    {
        var played = WorldRules.Begin(values);

        if (values.Count > 0) _log($"world rules: {played} of the {values.Count} this world sets are in play");
    }

    public void End() => WorldRules.End();

    /// <summary>The global value the cfg holds, even while the world plays its own.</summary>
    public string GlobalValue(ConfigEntryBase entry) => WorldRules.GlobalValue(entry) ?? entry.GetSerializedValue();

    /// <summary>Every world rule the panel does not show as its own slider, for the new-game panel: other mods', and this mod's endless settings.</summary>
    public List<OtherRule> Others()
    {
        var rules = new List<OtherRule>();

        _byId.Clear();

        foreach (var entry in WorldRules.All())
        {
            if (WorldRules.IdOf(entry) is not { } id || OwnRules.IsGlobal(id)) continue;

            _byId[id] = entry;
            rules.Add(Describe(id, entry));
        }

        return rules;
    }

    /// <summary>The ids of the other rules the last <see cref="Others"/> found.</summary>
    public IEnumerable<string> Ids => _byId.Keys;

    /// <summary>
    /// Sets (a stored number) or clears (null) the running world's value for a rule, the way the Mod Manager would.
    /// The Toolkit tells <see cref="Listen"/> about it, which keeps it in the save.
    /// </summary>
    public void Apply(string id, int? stored)
    {
        if (Find(id) is not { } entry)
        {
            _log($"world rule {id} is not loaded, so the tab's change to it was skipped");

            return;
        }

        if (stored is not { } number)
        {
            WorldRules.ClearWorld(entry);

            return;
        }

        if (!WorldRules.TryDecode(entry, number, out var serialized) || !WorldRules.SetWorld(entry, serialized)) _log($"world rule {id} refused {number} from the tab");
    }

    /// <summary>A rule's stored number as the cfg would hold it; null when the rule is gone or refuses the number.</summary>
    public string? Decode(string id, int stored) => _byId.TryGetValue(id, out var entry) && WorldRules.TryDecode(entry, stored, out var serialized) ? serialized : null;

    /// <summary>The stored number for a panel value of another mod's rule; false when the rule is gone or refuses the value.</summary>
    public bool TryEncode(string id, string serialized, out int stored)
    {
        stored = 0;

        return _byId.TryGetValue(id, out var entry) && WorldRules.TryEncode(entry, serialized, out stored);
    }

    private static ConfigEntryBase? Find(string id)
    {
        foreach (var entry in WorldRules.All())
        {
            if (WorldRules.IdOf(entry) == id) return entry;
        }

        return null;
    }

    private static OtherRule Describe(string id, ConfigEntryBase entry)
    {
        var guid = id.Split('|')[0];
        var mod = IL2CPPChainloader.Instance.Plugins.TryGetValue(guid, out var info) ? info.Metadata.Name : guid;
        var type = entry.SettingType;
        var choices = new List<string>();
        string kind;
        double? min = null;
        double? max = null;

        if (type == typeof(bool)) kind = "bool";
        else if (type.IsEnum)
        {
            kind = "choice";
            choices.AddRange(Enum.GetNames(type));
        }
        else if (entry.Description.AcceptableValues is AcceptableValueList<string> list && list.AcceptableValues.Length > 0)
        {
            kind = "choice";
            choices.AddRange(list.AcceptableValues);
        }
        else kind = type == typeof(int) ? "int" : "number";

        if (entry.Description.AcceptableValues is AcceptableValueRange<int> ints)
        {
            min = ints.MinValue;
            max = ints.MaxValue;
        }
        else if (entry.Description.AcceptableValues is AcceptableValueRange<float> floats)
        {
            min = floats.MinValue;
            max = floats.MaxValue;
        }

        if (min == null && kind is "int" or "number" && OtherRule.RangeIn(entry.Description.Description ?? "") is { } said)
        {
            min = said.Min;
            max = said.Max;
        }

        // Global, not the value in play: while a world plays its own, the entry holds the world's.
        return new OtherRule(id, mod, entry.Definition.Section, entry.Definition.Key, entry.Description.Description ?? "", kind, choices, WorldRules.GlobalValue(entry) ?? entry.GetSerializedValue(), min, max);
    }
}
