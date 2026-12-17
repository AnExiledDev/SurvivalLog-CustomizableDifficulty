using CustomizableDifficulty.Core;
using Xunit;

namespace CustomizableDifficulty.Tests;

public class KnobTests
{
    [Fact]
    public void There_are_twenty_five_knobs_with_unique_type_slot_pairs()
    {
        Assert.Equal(25, Knobs.All.Count);
        Assert.Equal(25, new System.Collections.Generic.HashSet<string>(System.Linq.Enumerable.Select(Knobs.All, WorldCounters.KeyOf)).Count);
    }

    // The game reads Struggling Survivor's levels from the save at the place of their type number
    // (DifficultyExtraParams.Read), after an unused slot and Day Length.
    [Theory]
    [InlineData(6, 1)]
    [InlineData(8, 4)]
    [InlineData(9, 1)]
    [InlineData(10, 3)]
    public void Levels_come_from_where_the_save_keeps_them(int type, int level) =>
        Assert.Equal(level, Knobs.LevelOf(new[] { 3, 3, 3, 3, 3, 1, 0, 3, 4, 1, 3 }, type));

    [Fact]
    public void A_save_without_Struggling_Survivors_levels_has_them_at_standard() =>
        Assert.Equal(Knobs.StandardLevel, Knobs.LevelOf(new[] { 3, 3, 3, 3, 3, 3, 0, 3 }, 8));

    // DifficultyExtraParams.Positive turns 0 or less into x1 for every multiplier but discounts, restocking and
    // planning prices, so a 0 on those sliders would play as x1.
    [Theory]
    [InlineData("SeedChance", 0.05)]
    [InlineData("CookTime", 0.05)]
    [InlineData("TradeValue", 0.05)]
    [InlineData("HomePower", 0.05)]
    [InlineData("TradeDiscount", 0)]
    [InlineData("Restock", 0)]
    [InlineData("PlanCost", 0)]
    public void Multipliers_the_game_reads_as_x1_at_0_stop_above_it(string key, double lowest) =>
        Assert.Equal(lowest, Knobs.Find(key)!.Clamp(0), 6);

    [Theory]
    [InlineData("HungerSpeed", 0.25, 1.25)]
    [InlineData("PrepHours", 7200, 2)]
    [InlineData("StartingMoney", 1.5, 1.5)]
    [InlineData("Crawlers", 0, 1)]
    [InlineData("Crawlers", 0.4, 0.4)]
    public void Raw_row_values_show_as_the_player_sees_them(string key, double raw, double shown) =>
        Assert.Equal(shown, Knobs.Find(key)!.ToShown(raw), 6);

    [Theory]
    [InlineData("HungerSpeed", 1.25, 0.25)]
    [InlineData("PrepHours", -3, -10800)]
    [InlineData("Crawlers", 1, 0)]
    [InlineData("Crawlers", 0.5, 0.5)]
    public void Shown_values_go_back_to_row_values(string key, double shown, double raw) =>
        Assert.Equal(raw, Knobs.Find(key)!.ToRaw(shown), 6);

    [Theory]
    [InlineData("StartingMoney", 12, 10)]
    [InlineData("StartingMoney", -1, 0)]
    [InlineData("StartingMoney", 1.27, 1.25)]
    [InlineData("PrepHours", 2.3, 2.5)]
    [InlineData("Morale", double.NaN, -100)]
    public void Clamp_keeps_values_inside_the_slider_and_on_its_steps(string key, double shown, double clamped) =>
        Assert.Equal(clamped, Knobs.Find(key)!.Clamp(shown), 6);

    [Theory]
    [InlineData(new[] { 2, 2, 2, 3, 2, 2 }, true)]
    [InlineData(new[] { 2, 2, 2, 2, 2, 2 }, false)]
    [InlineData(new[] { 2, 2, 2, 9, 2, 2 }, false)]
    public void Extra_waves_follow_horde_level_three_and_up(int[] levels, bool expected) =>
        Assert.Equal(expected, Knobs.LevelGivesExtraWaves(levels));

    // Past these the game's code breaks or ignores the value.
    [Theory]
    [InlineData("PrepHours", -9.5, 38)]
    [InlineData("HungerSpeed", 0, 5)]
    [InlineData("Morale", -100, 100)]
    [InlineData("ZombieDamage", 0, 5)]
    [InlineData("HordeSize", 0.05, 5)]
    [InlineData("Crawlers", 0.05, 1)]
    [InlineData("HarsherWeather", -1, 1)]
    [InlineData("ClearWeather", 0, 1)]
    [InlineData("GroundLoot", 0, 5)]
    public void Sliders_reach_as_far_as_the_game_takes_each_value(string key, double min, double max)
    {
        var knob = Knobs.Find(key)!;

        Assert.Equal(min, knob.Clamp(-1000), 6);
        Assert.Equal(max, knob.Clamp(1000), 6);
    }

    [Fact]
    public void The_shortest_prep_time_is_the_half_hour_the_game_never_goes_under() =>
        Assert.Equal(0.5, 10 + Knobs.Prep.Clamp(-1000), 6);

    [Fact]
    public void Hunger_never_reaches_a_raw_value_that_turns_the_drain_into_a_gain() =>
        Assert.True(Knobs.Find("HungerSpeed")!.ToRaw(Knobs.Find("HungerSpeed")!.Clamp(-1000)) >= -1);

    [Fact]
    public void A_missing_level_is_the_standard_level() => Assert.Equal(Knobs.StandardLevel, Knobs.LevelOf(null, 3));
}
