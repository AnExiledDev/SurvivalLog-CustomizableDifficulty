using System.Collections.Generic;
using CustomizableDifficulty.Core;
using Xunit;

namespace CustomizableDifficulty.Tests;

public class ResolverTests
{
    private static readonly int[] Levels = { 1, 2, 3, 4, 1, 2 };

    [Fact]
    public void Reset_puts_every_row_back_to_the_game_value()
    {
        var table = Tables.Distinct();
        var writes = Resolver.Reset(table);

        Assert.Equal(96, writes.Count);

        foreach (var w in writes) Assert.Equal(table[w.Type, w.Level, w.Slot], w.Value);
    }

    // The game has no rows for them at the standard level, so the mod answers DifficultyExtraParams.Read instead.
    [Fact]
    public void Struggling_Survivors_values_are_never_written_to_rows()
    {
        var world = Rules.FromShown(new Dictionary<string, double> { ["TradeValue"] = 3, ["HomePower"] = 2 }, null);

        var writes = Resolver.Plan(Levels, world, Tables.Shown("SeedChance", 0.5), Tables.Distinct(), keepPrep: false);

        Assert.Equal(96, writes.Count);
        Assert.All(writes, w => Assert.InRange(w.Type, 1, Knobs.Types));
    }

    [Fact]
    public void World_beats_global_beats_level_and_only_the_picked_level_row_changes()
    {
        var table = Tables.Distinct();
        var world = Tables.Shown("ZombieDamage", 2);
        var global = Rules.FromShown(new Dictionary<string, double> { ["ZombieDamage"] = 0.5, ["HordeSize"] = 1.5 }, null);

        var writes = Resolver.Plan(Levels, world, global, table, keepPrep: false);

        Assert.Equal(2f, Tables.At(writes, 4, 4, 1));
        Assert.Equal(1.5f, Tables.At(writes, 4, 4, 2));
        Assert.Equal(table[4, 4, 3], Tables.At(writes, 4, 4, 3));
        Assert.Equal(table[4, 1, 1], Tables.At(writes, 4, 1, 1));
        Assert.Equal(table[4, 2, 1], Tables.At(writes, 4, 2, 1));
    }

    [Fact]
    public void A_plan_after_a_world_resets_what_that_world_wrote()
    {
        var table = Tables.Distinct();
        Resolver.Plan(Levels, Tables.Shown("StartingMoney", 4), Rules.None, table, keepPrep: false);

        var next = Resolver.Plan(Levels, Rules.None, Rules.None, table, keepPrep: false);

        Assert.Equal(table[1, 1, 1], Tables.At(next, 1, 1, 1));
    }

    [Fact]
    public void Keep_prep_leaves_the_prep_rows_alone()
    {
        var table = Tables.Distinct();
        var writes = Resolver.Plan(Levels, Tables.Shown("PrepHours", 5), Rules.None, table, keepPrep: true);

        Assert.DoesNotContain(writes, w => w.Type == Knobs.PrepType);
        Assert.Equal(80, writes.Count);
    }

    [Fact]
    public void Prep_hours_land_as_seconds_in_the_row()
    {
        var writes = Resolver.Plan(Levels, Tables.Shown("PrepHours", 5), Rules.None, Tables.Distinct(), keepPrep: false);

        Assert.Equal(18000f, Tables.At(writes, 2, 2, 1));
    }

    [Fact]
    public void Extra_waves_world_over_global_over_level()
    {
        Assert.True(Resolver.ExtraWaves(Levels, Rules.None, Rules.None));
        Assert.False(Resolver.ExtraWaves(Levels, Rules.None, Tables.Shown("Morale", 0, waves: false)));
        Assert.True(Resolver.ExtraWaves(Levels, Tables.Shown("Morale", 0, waves: true), Tables.Shown("Morale", 0, waves: false)));
    }
}
