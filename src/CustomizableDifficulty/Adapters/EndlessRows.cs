using System;
using System.Collections.Generic;
using CustomizableDifficulty.Core;
using ExiledToolkit.Game;
using GameCore.HotUpdate;
using GameInts = Il2CppSystem.Collections.Generic.List<int>;
using TierRows = Il2CppSystem.Collections.Generic.Dictionary<int, GameCore.HotUpdate.Config_EndlessTier>;
using WaveRows = Il2CppSystem.Collections.Generic.Dictionary<int, GameCore.HotUpdate.Config_TowerWave>;

namespace CustomizableDifficulty.Adapters;

/// <summary>
/// The game's endless rows: the 40 tiers (<c>Config_EndlessTier</c>) and the endless wave rows (<c>Config_TowerWave</c>
/// with a template id and no crisis). <c>EndlessManager</c> keeps the tier rows themselves and reads their fields each
/// time, and the wave rows are read each time a wave is built, so a write here reaches the game at once. The game's
/// values are copied the first time the tables are seen and again only when the game loads new ones, as
/// <see cref="GameRows"/> does.
/// </summary>
internal sealed class EndlessRows
{
    private readonly Action<string> _log;
    private TierRows? _seenTiers;
    private WaveRows? _seenWaves;
    private List<EndlessTier> _tiers = new();
    private Dictionary<int, Falls> _falls = new();
    private Dictionary<int, float> _hp = new();

    public EndlessRows(Action<string> log)
    {
        _log = log;
    }

    /// <summary>
    /// True while map points must not fall. Read by the hook on the game's deferred falls, which come from tags rather
    /// than from the tier rows.
    /// </summary>
    public static bool FallsStopped { get; private set; }

    public void Apply(EndlessRules rules)
    {
        var config = GameSingleton.Existing<ConfigManager>();
        var tiers = config?._Config_EndlessTier_Dict;
        var waves = config?._Config_TowerWave_Dict;

        FallsStopped = !rules.MapPointsFall;

        if (tiers == null || waves == null) return;

        Copy(tiers, waves);
        WriteTiers(tiers, Endless.Plan(_tiers, rules));
        WriteFalls(tiers, rules.MapPointsFall);
        WriteHp(waves, rules.WaveHpGrowth);
    }

    public void Reset() => Apply(EndlessRules.Game);

    private void Copy(TierRows tiers, WaveRows waves)
    {
        var isSameTiers = _seenTiers != null && _seenTiers.Pointer == tiers.Pointer;
        var isSameWaves = _seenWaves != null && _seenWaves.Pointer == waves.Pointer;

        if (isSameTiers && isSameWaves) return;

        // The ratios need both tables, so a new copy of either redoes them; the game's values come from the old copy
        // for a table that did not change, since the mod may have written to it.
        var zombies = new Dictionary<int, int>();

        if (!isSameWaves) _hp = new Dictionary<int, float>();

        foreach (var row in waves.Values)
        {
            if (!IsEndlessWave(row)) continue;

            zombies[row.TemplateId] = (zombies.TryGetValue(row.TemplateId, out var sum) ? sum : 0) + Total(row.ZombieCountList);

            if (!isSameWaves) _hp[row.ID] = row.HpMultiplier;
        }

        var rows = new List<Config_EndlessTier>();

        foreach (var row in tiers.Values)
        {
            if (row != null) rows.Add(row);
        }

        rows.Sort((a, b) => a.Tier.CompareTo(b.Tier));

        var patterns = new List<IReadOnlyList<int>>();

        foreach (var row in rows) patterns.Add(Ints(row.WaveDayTemplates));

        var ratios = Endless.SizeRatios(patterns, zombies);
        var old = new Dictionary<int, EndlessTier>();

        foreach (var tier in _tiers) old[tier.Tier] = tier;

        var copied = new List<EndlessTier>(rows.Count);

        if (!isSameTiers) _falls = new Dictionary<int, Falls>();

        for (var i = 0; i < rows.Count; i++)
        {
            var row = rows[i];

            if (isSameTiers && old.TryGetValue(row.Tier, out var kept))
            {
                copied.Add(kept with { SizeRatio = ratios[i] });

                continue;
            }

            copied.Add(new EndlessTier(row.Tier, row.WaveCountMul, row.CrisisConcurrent, row.DronePowerMul, ratios[i]));
            _falls[row.Tier] = new Falls(Ints(row.FallMapPoints), Ints(row.StoryFallMapPoints), Ints(row.DroneFallMapPoints));
        }

        _tiers = copied;
        _seenTiers = tiers;
        _seenWaves = waves;
        _log($"endless: copied the game's {_tiers.Count} tiers and {_hp.Count} endless wave rows");
    }

    private static void WriteTiers(TierRows tiers, IReadOnlyList<TierWrite> writes)
    {
        foreach (var write in writes)
        {
            if (!tiers.TryGetValue(write.Tier, out var row) || row == null) continue;

            row.WaveCountMul = write.WaveCountMul;
            row.CrisisConcurrent = write.CrisisConcurrent;
            row.DronePowerMul = write.DronePowerMul;
        }
    }

    /// <summary>Empties the lists of points each tier drops, or puts the game's back. The lists are the same objects the game reads.</summary>
    private void WriteFalls(TierRows tiers, bool mapPointsFall)
    {
        foreach (var pair in _falls)
        {
            if (!tiers.TryGetValue(pair.Key, out var row) || row == null) continue;

            Fill(row.FallMapPoints, mapPointsFall ? pair.Value.Points : Array.Empty<int>());
            Fill(row.StoryFallMapPoints, mapPointsFall ? pair.Value.StoryPoints : Array.Empty<int>());
            Fill(row.DroneFallMapPoints, mapPointsFall ? pair.Value.DronePoints : Array.Empty<int>());
        }
    }

    private void WriteHp(WaveRows waves, double growth)
    {
        foreach (var pair in _hp)
        {
            if (waves.TryGetValue(pair.Key, out var row) && row != null) row.HpMultiplier = Endless.Grown(pair.Value, growth);
        }
    }

    /// <summary>Endless wave rows: only <c>EndlessManager</c> looks rows up by template. Crisis waves are left as they are.</summary>
    private static bool IsEndlessWave(Config_TowerWave? row) => row != null && row.TemplateId > 0 && row.OwnerCrisisID == 0;

    private static void Fill(GameInts? list, int[] points)
    {
        if (list == null) return;

        list.Clear();

        foreach (var point in points) list.Add(point);
    }

    private static int[] Ints(GameInts? list)
    {
        if (list == null) return Array.Empty<int>();

        var ints = new int[list.Count];

        for (var i = 0; i < ints.Length; i++) ints[i] = list[i];

        return ints;
    }

    private static int Total(GameInts? counts)
    {
        var total = 0;

        foreach (var count in Ints(counts)) total += Math.Max(0, count);

        return total;
    }

    private sealed record Falls(int[] Points, int[] StoryPoints, int[] DronePoints);
}
