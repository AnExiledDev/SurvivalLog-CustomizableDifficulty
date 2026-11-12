using System;
using System.Collections.Generic;

namespace CustomizableDifficulty.Core;

/// <summary>
/// The endless settings as a world plays them. A growth of 1 is the game's curve, 0 is flat (every tier like the
/// first) and 2 grows twice as fast. <see cref="CrisesAtOnce"/> of 0 keeps each tier's number.
/// </summary>
public sealed record EndlessRules(bool MapPointsFall, double WaveCountGrowth, double WaveHpGrowth, bool Crises, int CrisesAtOnce, double DronePowerGrowth)
{
    public static readonly EndlessRules Game = new(true, 1, 1, true, 0, 1);
}

/// <summary>One endless tier's game values. <see cref="SizeRatio"/> is how many zombies a day of the tier brings next to a day of the first tier.</summary>
public sealed record EndlessTier(int Tier, float WaveCountMul, int CrisisConcurrent, float DronePowerMul, double SizeRatio);

public sealed record TierWrite(int Tier, float WaveCountMul, int CrisisConcurrent, float DronePowerMul);

/// <summary>
/// The endless curve with the settings on it. Every number is worked out from the game's value, so the game's
/// settings give back exactly what the game has.
/// </summary>
public static class Endless
{
    public const double MaxGrowth = 3;
    public const int MaxCrisesAtOnce = 4;

    /// <summary>A multiplier that starts at 1 on the first tier, with its growth over 1 scaled. Values under 1 are left as they are.</summary>
    public static float Grown(float game, double growth)
    {
        if (growth == 1 || game <= 1) return game;

        return (float)(1 + growth * (game - 1));
    }

    /// <summary>
    /// The tier's wave count multiplier. A tier whose days bring <paramref name="ratio"/> times the first tier's
    /// zombies gets 1 + growth x (ratio - 1) times the first tier's, so 0 keeps every wave near the first tier's size.
    /// </summary>
    public static float CountMul(float game, double ratio, double growth)
    {
        if (growth == 1 || ratio <= 1) return game;

        return (float)(game * (1 + growth * (ratio - 1)) / ratio);
    }

    public static int Crises(int game, EndlessRules rules)
    {
        if (!rules.Crises) return 0;

        return rules.CrisesAtOnce > 0 ? rules.CrisesAtOnce : game;
    }

    public static List<TierWrite> Plan(IReadOnlyList<EndlessTier> tiers, EndlessRules rules)
    {
        var writes = new List<TierWrite>(tiers.Count);

        foreach (var tier in tiers)
        {
            writes.Add(new TierWrite(tier.Tier, CountMul(tier.WaveCountMul, tier.SizeRatio, rules.WaveCountGrowth), Crises(tier.CrisisConcurrent, rules), Grown(tier.DronePowerMul, rules.DronePowerGrowth)));
        }

        return writes;
    }

    /// <summary>
    /// Each tier's zombies per day next to the first tier with any, from its day pattern (a wave template per day, 0 for
    /// a calm day) and each template's zombie total. Tiers are in order; a tier with no pattern gets 0, which leaves
    /// its count alone.
    /// </summary>
    public static double[] SizeRatios(IReadOnlyList<IReadOnlyList<int>> patterns, IReadOnlyDictionary<int, int> zombiesByTemplate)
    {
        var ratios = new double[patterns.Count];
        var perDay = new double[patterns.Count];
        var first = 0.0;

        for (var i = 0; i < patterns.Count; i++)
        {
            var pattern = patterns[i];

            if (pattern.Count == 0) continue;

            var total = 0;

            foreach (var template in pattern)
            {
                if (template > 0 && zombiesByTemplate.TryGetValue(template, out var zombies)) total += zombies;
            }

            perDay[i] = (double)total / pattern.Count;

            if (first == 0 && perDay[i] > 0) first = perDay[i];
        }

        if (first == 0) return ratios;

        for (var i = 0; i < patterns.Count; i++) ratios[i] = perDay[i] / first;

        return ratios;
    }

    /// <summary>The settings from the six values as the cfg holds them, kept in their ranges.</summary>
    public static EndlessRules From(bool mapPointsFall, double waveCountGrowth, double waveHpGrowth, bool crises, int crisesAtOnce, double dronePowerGrowth) =>
        new(mapPointsFall, Clamp(waveCountGrowth), Clamp(waveHpGrowth), crises, Math.Clamp(crisesAtOnce, 0, MaxCrisesAtOnce), Clamp(dronePowerGrowth));

    private static double Clamp(double growth) => double.IsNaN(growth) ? 1 : Math.Clamp(growth, 0, MaxGrowth);
}
