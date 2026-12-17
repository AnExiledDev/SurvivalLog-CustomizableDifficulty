using System.Collections.Generic;
using CustomizableDifficulty.Core;
using Xunit;

namespace CustomizableDifficulty.Tests;

// Struggling Survivor's Self-Production, Prices and Power Load values, which the mod hands to
// DifficultyExtraParams.Read in place of the game's.
public class ExtraParamsTests
{
    private static readonly int[] HardLevels = { 2, 3, 2, 3, 3, 4, 0, 1, 4, 4, 4 };

    private static Difficulty Running(Rules global, Rules world, WorldFacts? facts = null)
    {
        var difficulty = new Difficulty(global);
        difficulty.HoldForNewGame(world);
        difficulty.Start(facts ?? new WorldFacts(false, false, true, HardLevels), new FakeSave(), Tables.Distinct());

        return difficulty;
    }

    [Theory]
    [InlineData(8, 1, 1)]
    [InlineData(8, 5, 1)]
    [InlineData(8, 6, 0)]
    [InlineData(9, 4, 1)]
    [InlineData(10, 2, 1)]
    public void The_game_reads_1_at_the_standard_level_and_0_for_dish_quality(int type, int slot, float value) =>
        Assert.Equal(value, ExtraParams.GameDefault(type, slot));

    [Fact]
    public void A_world_value_beats_the_global_one()
    {
        var global = Rules.FromShown(new Dictionary<string, double> { ["TradeValue"] = 2, ["HomePower"] = 1.5 }, null);
        var world = Tables.Shown("TradeValue", 3);

        var values = Running(global, world).ExtraOverrides();

        Assert.Equal(3f, ExtraParams.Find(values, 9, 1));
        Assert.Equal(1.5f, ExtraParams.Find(values, 10, 1));
    }

    [Fact]
    public void A_value_nobody_set_stays_the_games()
    {
        var values = Running(Tables.Shown("HomePower", 1.5), Rules.None).ExtraOverrides();

        Assert.True(float.IsNaN(ExtraParams.Find(values, 8, 1)));
        Assert.True(float.IsNaN(ExtraParams.Find(values, 10, 2)));
    }

    [Fact]
    public void Dish_quality_goes_in_as_points_below_0_too()
    {
        var values = Running(Rules.None, Tables.Shown("DishQuality", -30)).ExtraOverrides();

        Assert.Equal(-30f, ExtraParams.Find(values, 8, 6));
    }

    // Planning for free is how the game reads 0 (ScalePlanCost rounds the cost down to 0).
    [Fact]
    public void Zero_is_kept_for_the_values_the_game_takes_at_0()
    {
        var values = Running(Rules.None, Tables.Shown("PlanCost", 0)).ExtraOverrides();

        Assert.Equal(0f, ExtraParams.Find(values, 9, 4));
    }

    [Fact]
    public void Nothing_is_handed_over_when_no_value_is_set()
    {
        Assert.Null(Running(Tables.Shown("Morale", 7), Tables.Shown("ZombieDamage", 2)).ExtraOverrides());
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void The_tutorial_and_challenges_get_the_games_values(bool isTutorial, bool isChallenge)
    {
        var difficulty = Running(Tables.Shown("CookTime", 3), Rules.None, new WorldFacts(isTutorial, isChallenge, true, HardLevels));

        Assert.Null(difficulty.ExtraOverrides());
    }

    [Fact]
    public void A_closed_world_hands_nothing_over()
    {
        var difficulty = Running(Tables.Shown("CookTime", 3), Rules.None);

        difficulty.Close(Tables.Distinct());

        Assert.Null(difficulty.ExtraOverrides());
    }

    [Fact]
    public void A_new_global_value_reaches_the_running_world()
    {
        var difficulty = Running(Rules.None, Rules.None);

        difficulty.UseGlobal(Tables.Shown("GrowthTime", 2.5), Tables.Distinct());

        Assert.Equal(2.5f, ExtraParams.Find(difficulty.ExtraOverrides(), 8, 2));
    }

    [Theory]
    [InlineData(7, 1)]
    [InlineData(11, 1)]
    [InlineData(8, 0)]
    [InlineData(8, 7)]
    public void Anything_outside_the_three_settings_stays_the_games(int type, int slot)
    {
        var values = Running(Rules.None, Tables.Shown("SeedChance", 2)).ExtraOverrides();

        Assert.True(float.IsNaN(ExtraParams.Find(values, type, slot)));
    }

    [Fact]
    public void No_values_means_the_games() => Assert.True(float.IsNaN(ExtraParams.Find(null, 8, 1)));
}
