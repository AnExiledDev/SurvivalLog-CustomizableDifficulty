using System.Collections.Generic;
using CustomizableDifficulty.Core;
using Xunit;

namespace CustomizableDifficulty.Tests;

/// <summary>The endless settings: the game's values when left alone, and the curve each one changes.</summary>
public class EndlessTests
{
    private const string FallsRule = OwnRules.Guid + "|Endless|MapPointsFall";

    // Three tiers shaped like the game's: drone power over 1 from the second, crises from the third, and each tier's
    // days bringing more zombies than the first's.
    private static readonly List<EndlessTier> Tiers = new()
    {
        new EndlessTier(1, 1f, 0, 1f, 1),
        new EndlessTier(2, 1f, 1, 1.2f, 3),
        new EndlessTier(3, 1f, 2, 1.8f, 11)
    };

    private static EndlessRules Settings(bool mapPointsFall = true, double count = 1, double hp = 1, bool crises = true, int atOnce = 0, double drone = 1) =>
        Endless.From(mapPointsFall, count, hp, crises, atOnce, drone);

    [Fact]
    public void The_games_settings_give_back_every_tier_exactly()
    {
        var writes = Endless.Plan(Tiers, EndlessRules.Game);

        for (var i = 0; i < Tiers.Count; i++)
        {
            Assert.Equal(Tiers[i].Tier, writes[i].Tier);
            Assert.Equal(Tiers[i].WaveCountMul, writes[i].WaveCountMul);
            Assert.Equal(Tiers[i].CrisisConcurrent, writes[i].CrisisConcurrent);
            Assert.Equal(Tiers[i].DronePowerMul, writes[i].DronePowerMul);
        }
    }

    [Fact]
    public void The_cfg_defaults_are_the_games_settings()
    {
        Assert.Equal(EndlessRules.Game, Settings());
    }

    [Fact]
    public void Growth_zero_keeps_every_tier_like_the_first()
    {
        var writes = Endless.Plan(Tiers, Settings(count: 0, drone: 0));

        // A tier with 11 times the first tier's zombies a day gets a count of 1/11, so its waves are first-tier sized.
        Assert.Equal(1f / 11, writes[2].WaveCountMul, 4);
        Assert.Equal(1f / 3, writes[1].WaveCountMul, 4);
        Assert.Equal(1f, writes[0].WaveCountMul);
        Assert.Equal(1f, writes[2].DronePowerMul);
        Assert.Equal(1f, Endless.Grown(41f, 0));
    }

    [Fact]
    public void Growth_two_doubles_what_each_tier_adds_over_the_first()
    {
        var writes = Endless.Plan(Tiers, Settings(count: 2, drone: 2));

        // 3 times the zombies is 2 extra; doubled is 4 extra, so 5 times the first tier, a count of 5/3.
        Assert.Equal(5f / 3, writes[1].WaveCountMul, 4);
        Assert.Equal(1.4f, writes[1].DronePowerMul, 4);
        Assert.Equal(2.6f, writes[2].DronePowerMul, 4);
        Assert.Equal(81f, Endless.Grown(41f, 2), 3);
    }

    [Fact]
    public void A_count_the_game_set_over_1_is_scaled_with_the_rest()
    {
        Assert.Equal(1.5f * 3 / 2, Endless.CountMul(1.5f, 2, 2), 4);
    }

    [Fact]
    public void A_tier_with_no_size_keeps_its_count()
    {
        Assert.Equal(1f, Endless.CountMul(1f, 0, 0));
    }

    [Fact]
    public void Crises_off_stops_every_tier()
    {
        var writes = Endless.Plan(Tiers, Settings(crises: false, atOnce: 3));

        Assert.All(writes, write => Assert.Equal(0, write.CrisisConcurrent));
    }

    [Fact]
    public void Crises_at_once_sets_every_tier_and_0_keeps_the_games()
    {
        Assert.All(Endless.Plan(Tiers, Settings(atOnce: 4)), write => Assert.Equal(4, write.CrisisConcurrent));
        Assert.Equal(2, Endless.Plan(Tiers, Settings(atOnce: 0))[2].CrisisConcurrent);
    }

    [Fact]
    public void Size_ratios_are_zombies_a_day_next_to_the_first_tier_with_any()
    {
        var patterns = new List<IReadOnlyList<int>>
        {
            new List<int>(),
            new List<int> { 10, 0, 0, 0, 0 },
            new List<int> { 10, 0, 20, 0, 99 },
            new List<int> { 0, 0, 0, 0, 0 }
        };
        var zombies = new Dictionary<int, int> { [10] = 10, [20] = 20 };

        var ratios = Endless.SizeRatios(patterns, zombies);

        // The first tier has no pattern, so the second is the base: 2 zombies a day. The third brings 30 over 5 days
        // (template 99 is unknown and counts none), the fourth only calm days.
        Assert.Equal(new[] { 0.0, 1, 3, 0 }, ratios);
    }

    [Fact]
    public void Size_ratios_are_all_0_with_no_zombies_at_all()
    {
        var ratios = Endless.SizeRatios(new List<IReadOnlyList<int>> { new List<int> { 0, 0 } }, new Dictionary<int, int>());

        Assert.Equal(new[] { 0.0 }, ratios);
    }

    [Fact]
    public void The_cfg_values_are_kept_in_their_ranges()
    {
        var rules = Settings(count: 7, hp: -1, atOnce: 9, drone: double.NaN);

        Assert.Equal(Endless.MaxGrowth, rules.WaveCountGrowth);
        Assert.Equal(0.0, rules.WaveHpGrowth);
        Assert.Equal(Endless.MaxCrisesAtOnce, rules.CrisesAtOnce);
        Assert.Equal(1.0, rules.DronePowerGrowth);
        Assert.Equal(0, Settings(atOnce: -2).CrisesAtOnce);
    }

    [Fact]
    public void An_endless_setting_is_not_a_global_slider()
    {
        Assert.False(OwnRules.IsGlobal(FallsRule));
        Assert.Null(OwnRules.KnobOf(FallsRule));
        Assert.True(OwnRules.IsGlobal(OwnRules.IdOf("GroundLoot")));
    }

    [Fact]
    public void A_world_keeps_its_own_endless_setting_like_another_mods_rule()
    {
        var save = new FakeSave();
        var difficulty = new Difficulty(Rules.None);
        difficulty.HoldForNewGame(Rules.None);
        difficulty.Start(new WorldFacts(false, false, true, null), save, Tables.Distinct());

        var writes = difficulty.ChangeWorldRule(FallsRule, 0, save, Tables.Distinct());

        Assert.Null(writes);
        Assert.Equal(0, save.CurrentRun["CD.R." + FallsRule]);
        Assert.Equal(0, difficulty.WorldRuleValues()![FallsRule]);
    }
}
