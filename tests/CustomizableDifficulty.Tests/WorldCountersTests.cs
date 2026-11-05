using System.Collections.Generic;
using CustomizableDifficulty.Core;
using Xunit;

namespace CustomizableDifficulty.Tests;

public class WorldCountersTests
{
    [Fact]
    public void A_world_survives_the_trip_through_the_save_counters()
    {
        var world = Rules.FromShown(new Dictionary<string, double> { ["HungerSpeed"] = 1.35, ["PrepHours"] = -4.5, ["Crawlers"] = 0.3, ["Morale"] = -20 }, true);

        var back = WorldCounters.Decode(WorldCounters.Encode(world));

        Assert.Equal(world.Count, back.Count);
        Assert.True(back.ExtraWaves);

        foreach (var pair in world.Raw) Assert.Equal(pair.Value, back.Raw[pair.Key], 3);
    }

    [Fact]
    public void Encoded_values_are_row_units_times_a_thousand_under_type_and_slot()
    {
        var entries = WorldCounters.Encode(Tables.Shown("HungerSpeed", 1.5, waves: false));

        Assert.Equal(1, entries[WorldCounters.MarkKey]);
        Assert.Equal(500, entries["CD.3.1"]);
        Assert.Equal(0, entries[WorldCounters.WavesKey]);
    }

    [Fact]
    public void An_empty_world_is_still_marked_so_global_changes_do_not_rewrite_it_later()
    {
        var entries = WorldCounters.Encode(Rules.None);

        Assert.True(WorldCounters.IsMarked(entries));
        Assert.True(WorldCounters.Decode(entries).IsEmpty);
    }

    [Fact]
    public void A_hand_edited_value_is_clamped_to_its_slider()
    {
        var rules = WorldCounters.Decode(new Dictionary<string, int> { [WorldCounters.MarkKey] = 1, ["CD.1.1"] = 99000 });

        Assert.Equal(10, rules.Get(Knobs.Find("StartingMoney")!));
    }

    [Fact]
    public void Carry_forward_takes_the_newest_marked_run()
    {
        var older = new Dictionary<string, int> { [WorldCounters.MarkKey] = 1, ["CD.1.1"] = 1000 };
        var newer = new Dictionary<string, int> { [WorldCounters.MarkKey] = 1, ["CD.1.1"] = 2000, ["Kills"] = 40 };
        var unmarked = new Dictionary<string, int> { ["Kills"] = 3 };

        var carried = WorldCounters.CarryForward(new Dictionary<string, int>(), new IReadOnlyDictionary<string, int>?[] { older, newer, unmarked, null });

        Assert.NotNull(carried);
        Assert.Equal(2000, carried!["CD.1.1"]);
        Assert.False(carried.ContainsKey("Kills"));
    }

    [Fact]
    public void Carry_forward_does_nothing_when_the_current_run_is_marked_or_no_run_is()
    {
        var marked = new Dictionary<string, int> { [WorldCounters.MarkKey] = 1 };

        Assert.Null(WorldCounters.CarryForward(marked, new IReadOnlyDictionary<string, int>?[] { marked }));
        Assert.Null(WorldCounters.CarryForward(new Dictionary<string, int>(), new IReadOnlyDictionary<string, int>?[] { new Dictionary<string, int> { ["Kills"] = 1 } }));
    }
}
