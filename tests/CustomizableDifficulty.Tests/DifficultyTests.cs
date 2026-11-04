using System.Collections.Generic;
using CustomizableDifficulty.Core;
using Xunit;

namespace CustomizableDifficulty.Tests;

public class DifficultyTests
{
    private static readonly int[] Levels = { 2, 2, 2, 2, 2, 2 };

    private static WorldFacts Facts(bool tutorial = false, bool challenge = false, bool newGame = false) => new(tutorial, challenge, newGame, Levels);

    [Fact]
    public void A_new_game_stores_the_panel_values_in_the_save_and_uses_them()
    {
        var difficulty = new Difficulty(Rules.None);
        var save = new FakeSave();
        difficulty.HoldForNewGame(Tables.Shown("StartingMoney", 3));

        var writes = difficulty.Start(Facts(newGame: true), save, Tables.Distinct());

        Assert.Equal(3000, save.CurrentRun["CD.1.1"]);
        Assert.Equal(3f, Tables.At(writes, 1, 2, 1));
        Assert.Null(difficulty.Pending);
    }

    [Fact]
    public void A_new_game_with_nothing_set_is_marked_and_follows_global()
    {
        var difficulty = new Difficulty(Tables.Shown("StartingMoney", 2));
        var save = new FakeSave();
        difficulty.HoldForNewGame(Rules.None);

        var writes = difficulty.Start(Facts(newGame: true), save, Tables.Distinct());

        Assert.True(WorldCounters.IsMarked(save.CurrentRun));
        Assert.Equal(2f, Tables.At(writes, 1, 2, 1));
    }

    [Fact]
    public void A_restart_carries_the_world_values_forward_from_history()
    {
        var difficulty = new Difficulty(Rules.None);
        var save = new FakeSave();
        save.Runs.Add(WorldCounters.Encode(Tables.Shown("GroundLoot", 2.5)));

        var writes = difficulty.Start(Facts(), save, Tables.Distinct());

        Assert.Equal(2500, save.CurrentRun["CD.6.2"]);
        Assert.Equal(2.5f, Tables.At(writes, 6, 2, 2));
    }

    [Fact]
    public void An_old_save_the_mod_never_wrote_uses_global_and_stays_unmarked()
    {
        var difficulty = new Difficulty(Tables.Shown("GroundLoot", 0.5));
        var save = new FakeSave();

        var writes = difficulty.Start(Facts(), save, Tables.Distinct());

        Assert.False(WorldCounters.IsMarked(save.CurrentRun));
        Assert.Equal(0.5f, Tables.At(writes, 6, 2, 2));
    }

    [Fact]
    public void Panel_values_do_not_reach_a_loaded_save()
    {
        var difficulty = new Difficulty(Rules.None);
        var save = new FakeSave();
        difficulty.HoldForNewGame(Tables.Shown("StartingMoney", 4));

        var writes = difficulty.Start(Facts(), save, Tables.Distinct());

        Assert.Empty(save.CurrentRun);
        Assert.Equal(Tables.Distinct()[1, 2, 1], Tables.At(writes, 1, 2, 1));
        Assert.Null(difficulty.Pending);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void Tutorial_and_challenges_get_the_game_rows_only(bool tutorial, bool challenge)
    {
        var difficulty = new Difficulty(Tables.Shown("StartingMoney", 4));
        var save = new FakeSave();
        difficulty.HoldForNewGame(Tables.Shown("StartingMoney", 5));
        var table = Tables.Distinct();

        var writes = difficulty.Start(Facts(tutorial, challenge, newGame: true), save, table);

        Assert.Empty(save.CurrentRun);
        Assert.Null(difficulty.World);
        Assert.Null(difficulty.WantedExtraWaves());

        foreach (var w in writes) Assert.Equal(table[w.Type, w.Level, w.Slot], w.Value);
    }

    [Fact]
    public void A_global_change_reaches_the_running_world_but_not_its_own_values_or_prep()
    {
        var difficulty = new Difficulty(Rules.None);
        var save = new FakeSave();
        difficulty.HoldForNewGame(Tables.Shown("ZombieDamage", 2));
        difficulty.Start(Facts(newGame: true), save, Tables.Distinct());

        var writes = difficulty.UseGlobal(Rules.FromShown(new Dictionary<string, double> { ["ZombieDamage"] = 0.5, ["HordeSize"] = 2, ["PrepHours"] = 3 }, null), Tables.Distinct());

        Assert.NotNull(writes);
        Assert.Equal(2f, Tables.At(writes!, 4, 2, 1));
        Assert.Equal(2f, Tables.At(writes!, 4, 2, 2));
        Assert.DoesNotContain(writes!, w => w.Type == Knobs.PrepType);
    }

    [Fact]
    public void A_global_change_outside_a_world_writes_nothing_but_is_kept()
    {
        var difficulty = new Difficulty(Rules.None);

        Assert.Null(difficulty.UseGlobal(Tables.Shown("Morale", 10), Tables.Distinct()));
        Assert.Equal(1, difficulty.Global.Count);
    }

    [Fact]
    public void Close_resets_the_rows_and_forgets_the_world()
    {
        var difficulty = new Difficulty(Rules.None);
        difficulty.HoldForNewGame(Tables.Shown("StartingMoney", 4));
        difficulty.Start(Facts(newGame: true), new FakeSave(), Tables.Distinct());
        var table = Tables.Distinct();

        var writes = difficulty.Close(table);

        Assert.Null(difficulty.World);

        foreach (var w in writes) Assert.Equal(table[w.Type, w.Level, w.Slot], w.Value);
    }
}
