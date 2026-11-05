using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using CustomizableDifficulty.Core;

namespace CustomizableDifficulty.Adapters;

/// <summary>
/// The Toolkit's world rules (Toolkit 0.17.0 or newer): this mod keeps every world's values in its save and plays
/// them through the Toolkit as the world starts. Without the Toolkit, or with an older one, every call does nothing
/// and the mod's own values still work. Only the NoInlining methods name a Toolkit type, so the mod loads without it.
/// </summary>
internal sealed class WorldLink
{
    /// <summary>The tag that makes a live setting a world rule; the Toolkit reads it as plain text.</summary>
    public const string Tag = "ModManager.WorldRule";

    private readonly Action<string> _log;
    private readonly Dictionary<string, ConfigEntryBase> _byId = new();
    private bool _isOff;

    public WorldLink(Action<string> log)
    {
        _log = log;
        _isOff = !OptionalLive.IsToolkitInstalled;
    }

    public bool IsOn => !_isOff;

    /// <summary>Calls <paramref name="changed"/> each time a world value is set or cleared while a world plays.</summary>
    public void Listen(Action<string, int?> changed) => Try(() => ListenWithToolkit(changed));

    public void Begin(IReadOnlyDictionary<string, int> values)
    {
        var played = Try(() => BeginWithToolkit(values));

        if (IsOn && values.Count > 0) _log($"world rules: {played} of the {values.Count} this world sets are in play");
    }

    public void End() => Try(EndWithToolkit);

    /// <summary>The global value the cfg holds, even while the world plays its own; the entry's value without the Toolkit.</summary>
    public string GlobalValue(ConfigEntryBase entry) => (IsOn ? Try(() => GlobalWithToolkit(entry)) : null) ?? entry.GetSerializedValue();

    /// <summary>Every other mod's world rule, for the new-game panel. Empty without the Toolkit.</summary>
    public List<OtherRule> Others()
    {
        var rules = new List<OtherRule>();

        if (!IsOn || Try(AllWithToolkit) is not { } entries) return rules;

        _byId.Clear();

        foreach (var entry in entries)
        {
            if (Try(() => IdWithToolkit(entry)) is not { } id || OwnRules.IsOwn(id)) continue;

            _byId[id] = entry;
            rules.Add(Describe(id, entry));
        }

        return rules;
    }

    /// <summary>The stored number for a panel value of another mod's rule; false when the rule is gone or refuses the value.</summary>
    public bool TryEncode(string id, string serialized, out int stored)
    {
        stored = 0;

        if (!IsOn || !_byId.TryGetValue(id, out var entry)) return false;

        var (ok, number) = Try(() => EncodeWithToolkit(entry, serialized));

        stored = number;

        return ok;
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

        return new OtherRule(id, mod, entry.Definition.Section, entry.Definition.Key, entry.Description.Description ?? "", kind, choices, entry.GetSerializedValue(), min, max);
    }

    private T? Try<T>(Func<T> call)
    {
        if (_isOff) return default;

        try
        {
            return call();
        }
        catch (Exception ex) when (ex is TypeLoadException or MissingMethodException or MissingFieldException or FileNotFoundException or FileLoadException)
        {
            _isOff = true;
            _log("Exiled's Toolkit is older than 0.17.0, so other mods' world settings are off: " + ex.Message);

            return default;
        }
    }

    private void Try(Action call) => Try(() =>
    {
        call();
        return true;
    });

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ListenWithToolkit(Action<string, int?> changed) => ExiledToolkit.WorldRules.WorldValueChanged += changed;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int BeginWithToolkit(IReadOnlyDictionary<string, int> values) => ExiledToolkit.WorldRules.Begin(values);

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void EndWithToolkit() => ExiledToolkit.WorldRules.End();

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static string? GlobalWithToolkit(ConfigEntryBase entry) => ExiledToolkit.WorldRules.GlobalValue(entry);

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static IReadOnlyList<ConfigEntryBase> AllWithToolkit() => ExiledToolkit.WorldRules.All();

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static string? IdWithToolkit(ConfigEntryBase entry) => ExiledToolkit.WorldRules.IdOf(entry);

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static (bool Ok, int Stored) EncodeWithToolkit(ConfigEntryBase entry, string serialized)
    {
        var ok = ExiledToolkit.WorldRules.TryEncode(entry, serialized, out var stored);

        return (ok, stored);
    }
}
