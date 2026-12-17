using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;
using CustomizableDifficulty.Core;
using Xunit;

namespace CustomizableDifficulty.Tests;

/// <summary>The Difficulty tab on the Mods screen: changing a running world's levels and values while it plays.</summary>
public class WorldTabTests
{
    private static readonly int[] Standard = { 2, 2, 2, 2, 2, 2 };

    private static Difficulty Running(Rules global, Rules world, IReadOnlyList<int>? levels, out List<RowWrite> startWrites)
    {
        var difficulty = new Difficulty(global);
        difficulty.HoldForNewGame(world);
        startWrites = difficulty.Start(new WorldFacts(false, false, true, levels), new FakeSave(), Tables.Distinct());

        return difficulty;
    }

    [Fact]
    public void New_levels_move_the_world_values_to_the_rows_of_the_new_levels()
    {
        var difficulty = Running(Rules.None, Tables.Shown("ZombieDamage", 3), Standard, out _);
        var table = Tables.Distinct();

        var writes = difficulty.ChangeLevels(new[] { 2, 2, 2, 4, 2, 2 }, table);

        Assert.NotNull(writes);
        Assert.Equal(3f, Tables.At(writes!, 4, 4, 1));
        // The old level's row goes back to the game's value, so the world's value is not left on a level it no longer uses.
        Assert.Equal(table[4, 2, 1], Tables.At(writes!, 4, 2, 1));
        Assert.Equal(new[] { 2, 2, 2, 4, 2, 2 }, difficulty.World!.Levels);
    }

    [Fact]
    public void Starting_money_moves_to_the_new_level_too_so_the_next_restart_pays_it()
    {
        var difficulty = Running(Rules.None, Tables.Shown("StartingMoney", 3), Standard, out _);
        var table = Tables.Distinct();

        var writes = difficulty.ChangeLevels(new[] { 4, 2, 2, 2, 2, 2 }, table);

        Assert.Equal(3f, Tables.At(writes!, Knobs.FundsType, 4, 1));
        Assert.Equal(table[Knobs.FundsType, 2, 1], Tables.At(writes!, Knobs.FundsType, 2, 1));
    }

    [Fact]
    public void A_new_prep_level_holds_the_countdown_the_world_started_with()
    {
        var difficulty = Running(Tables.Shown("PrepHours", 3), Rules.None, Standard, out var startWrites);
        var table = Tables.Distinct();

        var writes = difficulty.ChangeLevels(new[] { 2, 3, 2, 2, 2, 2 }, table);

        // A running countdown reads the row of the level the save holds when it ends, so that row must hold what it started on.
        for (var slot = 1; slot <= Knobs.Slots; slot++)
        {
            Assert.Equal(Tables.At(startWrites, Knobs.PrepType, 2, slot), Tables.At(writes!, Knobs.PrepType, 3, slot));
        }

        Assert.NotEqual(table[Knobs.PrepType, 3, 1], Tables.At(writes!, Knobs.PrepType, 3, 1));

        foreach (var level in new[] { 1, 2, 4 })
        {
            for (var slot = 1; slot <= Knobs.Slots; slot++) Assert.Equal(table[Knobs.PrepType, level, slot], Tables.At(writes!, Knobs.PrepType, level, slot));
        }
    }

    [Fact]
    public void A_second_level_change_still_holds_the_countdown_from_the_start()
    {
        var difficulty = Running(Tables.Shown("PrepHours", 3), Rules.None, Standard, out var startWrites);

        difficulty.ChangeLevels(new[] { 2, 3, 2, 2, 2, 2 }, Tables.Distinct());
        var writes = difficulty.ChangeLevels(new[] { 2, 1, 2, 2, 2, 2 }, Tables.Distinct());

        Assert.Equal(Tables.At(startWrites, Knobs.PrepType, 2, 1), Tables.At(writes!, Knobs.PrepType, 1, 1));
    }

    [Fact]
    public void A_value_change_after_new_levels_leaves_the_prep_rows_alone()
    {
        var difficulty = Running(Rules.None, Rules.None, Standard, out _);
        difficulty.ChangeLevels(new[] { 2, 3, 2, 2, 2, 2 }, Tables.Distinct());

        var writes = difficulty.ChangeWorldRule(OwnRules.IdOf("PrepHours"), 5000, new FakeSave(), Tables.Distinct());

        Assert.NotNull(writes);
        Assert.DoesNotContain(writes!, w => w.Type == Knobs.PrepType);
    }

    [Theory]
    [InlineData(new[] { 2, 2, 2, 2, 2 })]
    [InlineData(new[] { 2, 2, 2, 2, 2, 2, 2 })]
    [InlineData(new[] { 0, 2, 2, 2, 2, 2 })]
    [InlineData(new[] { 2, 2, 2, 2, 2, 5 })]
    [InlineData(new[] { 2, 2, 2, 2, 2, 2 })]
    public void Wrong_or_unchanged_levels_change_nothing(int[] levels)
    {
        var difficulty = Running(Rules.None, Rules.None, Standard, out _);

        Assert.Null(difficulty.ChangeLevels(levels, Tables.Distinct()));
        Assert.Equal(Standard, difficulty.World!.Levels);
    }

    [Fact]
    public void A_world_without_levels_cannot_take_new_ones()
    {
        var difficulty = Running(Rules.None, Rules.None, null, out _);

        Assert.Null(difficulty.ChangeLevels(new[] { 3, 3, 3, 3, 3, 3 }, Tables.Distinct()));
        Assert.Null(difficulty.World!.Levels);
    }

    [Fact]
    public void Outside_a_world_new_levels_change_nothing()
    {
        var difficulty = new Difficulty(Rules.None);

        Assert.Null(difficulty.ChangeLevels(new[] { 3, 3, 3, 3, 3, 3 }, Tables.Distinct()));
    }

    [Fact]
    public void Levels_matching_a_game_preset_take_its_id_and_any_others_are_custom()
    {
        var presets = new List<GamePreset>
        {
            new(5, "Hard", "", new[] { 3, 3, 3, 3, 3, 3 }, false),
            new(2, "Normal", "", new[] { 2, 2, 2, 2, 2, 2 }, true),
            new(4, "Hard too", "", new[] { 3, 3, 3, 3, 3, 3 }, false)
        };

        Assert.Equal(2, WorldEdit.MatchPreset(new[] { 2, 2, 2, 2, 2, 2 }, 0, presets));
        Assert.Equal(4, WorldEdit.MatchPreset(new[] { 3, 3, 3, 3, 3, 3 }, 0, presets));
        Assert.Equal(WorldEdit.CustomPresetId, WorldEdit.MatchPreset(new[] { 2, 3, 2, 2, 2, 2 }, 0, presets));
    }

    [Fact]
    public void A_game_preset_matches_only_a_world_on_its_own_time_flow()
    {
        // Since 1.1.22650 the game's presets set Time Flow too, so the same six levels on the other Time Flow are Custom.
        var presets = new List<GamePreset>
        {
            new(2, "Normal", "", new[] { 2, 2, 2, 2, 2, 2 }, true, TimeFlow: 1),
            new(3, "Hard", "", new[] { 3, 3, 3, 3, 3, 3 }, false, TimeFlow: 1)
        };

        Assert.Equal(2, WorldEdit.MatchPreset(new[] { 2, 2, 2, 2, 2, 2 }, 1, presets));
        Assert.Equal(WorldEdit.CustomPresetId, WorldEdit.MatchPreset(new[] { 2, 2, 2, 2, 2, 2 }, 2, presets));
        // A save from before Time Flow has none, and matches on its six levels as it did before.
        Assert.Equal(3, WorldEdit.MatchPreset(new[] { 3, 3, 3, 3, 3, 3 }, 0, presets));
    }

    [Fact]
    public void Struggling_survivor_matches_only_a_world_with_its_extra_levels()
    {
        // Since 1.2.24311 the Struggling Survivor preset also sets Self-Production, Prices and Power Load. The game
        // writes those to the save only for a world started on that preset (DifficultySelectContext.TryConsume), and
        // reads them from the save (DifficultyExtraParams.GetLevel), so the same six levels without them are Custom.
        var presets = new List<GamePreset>
        {
            new(2, "Standard", "", new[] { 2, 2, 2, 2, 2, 2 }, true, TimeFlow: 1),
            new(6, "Struggling Survivor", "", new[] { 2, 3, 2, 3, 3, 4 }, false, TimeFlow: 1, Extra: new[] { 4, 4, 4 })
        };

        Assert.Equal(6, WorldEdit.MatchPreset(new[] { 2, 3, 2, 3, 3, 4 }, 1, presets, new[] { 4, 4, 4 }));
        Assert.Equal(WorldEdit.CustomPresetId, WorldEdit.MatchPreset(new[] { 2, 3, 2, 3, 3, 4 }, 1, presets));
        // A Struggling Survivor world keeps its extra levels when its six change, so it never turns into Standard.
        Assert.Equal(6, WorldEdit.MatchPreset(new[] { 2, 2, 2, 2, 2, 2 }, 1, presets, new[] { 4, 4, 4 }));
        Assert.Equal(2, WorldEdit.MatchPreset(new[] { 2, 2, 2, 2, 2, 2 }, 1, presets));
    }

    [Fact]
    public void A_Struggling_Survivor_world_keeps_its_name_while_its_levels_stay_on_that_page()
    {
        // The game names anything picked on the Struggling Survivor page after it (Reducer_Web_DifficultySelect
        // .MatchPresetId), so a world started there with Self-Production tuned to 3 is still Struggling Survivor
        // after a level change in the tab. Only a level that page refuses (1) makes it Custom.
        var presets = new List<GamePreset>
        {
            new(2, "Standard", "", new[] { 2, 2, 2, 2, 2, 2 }, true, TimeFlow: 1),
            new(6, "Struggling Survivor", "", new[] { 2, 3, 2, 3, 3, 4 }, false, TimeFlow: 1, Extra: new[] { 4, 4, 4 })
        };

        Assert.Equal(6, WorldEdit.MatchPreset(new[] { 2, 3, 2, 3, 3, 4 }, 1, presets, new[] { 3, 4, 4 }));
        Assert.Equal(6, WorldEdit.MatchPreset(new[] { 3, 3, 4, 3, 3, 4 }, 1, presets, new[] { 3, 4, 4 }));
        Assert.Equal(WorldEdit.CustomPresetId, WorldEdit.MatchPreset(new[] { 1, 3, 2, 3, 3, 4 }, 1, presets, new[] { 3, 4, 4 }));
    }

    [Fact]
    public void The_tab_offers_no_lowest_level_on_a_Struggling_Survivor_world()
    {
        var html = PageScript.InWorld(new[] { 2, 3, 2, 3, 3, 4, 0, 1, 4, 4, 4 }).TabHtml();

        Assert.DoesNotContain("data-type=\"1\" data-level=\"1\"", html);
        Assert.Contains("data-type=\"1\" data-level=\"2\"", html);
    }

    [Fact]
    public void The_tab_offers_the_lowest_level_on_any_other_world()
    {
        var html = PageScript.InWorld(new[] { 2, 2, 2, 2, 2, 2, 0, 1 }).TabHtml();

        Assert.Contains("data-type=\"1\" data-level=\"1\"", html);
    }

    [Fact]
    public void Tab_data_marks_only_a_world_started_on_Struggling_Survivor()
    {
        var hard = new RunningWorld(new[] { 2, 3, 2, 3, 3, 4, 0, 1, 4, 3, 4 }, Rules.None, new Dictionary<string, int>());
        var standard = new RunningWorld(new[] { 2, 2, 2, 2, 2, 2, 0, 1 }, Rules.None, new Dictionary<string, int>());

        Assert.True(JsonNode.Parse(TabData.Build("{}", hard, new Dictionary<string, string>(), new List<GameParam>(), new List<GamePreset>(), 0))!["world"]!["struggling"]!.GetValue<bool>());
        Assert.False(JsonNode.Parse(TabData.Build("{}", standard, new Dictionary<string, string>(), new List<GameParam>(), new List<GamePreset>(), 0))!["world"]!["struggling"]!.GetValue<bool>());
    }

    [Fact]
    public void A_save_keeps_extra_levels_after_time_flow()
    {
        // Save layout since 1.2.24311: six levels, an unused slot, Time Flow, then the Struggling Survivor levels.
        Assert.Equal(new[] { 4, 3, 2 }, WorldEdit.SaveExtra(new[] { 2, 3, 2, 3, 3, 4, 0, 1, 4, 3, 2 }));
        Assert.Empty(WorldEdit.SaveExtra(new[] { 2, 2, 2, 2, 2, 2, 0, 1 }));
        Assert.Empty(WorldEdit.SaveExtra(new[] { 2, 2, 2, 2, 2, 2 }));
    }

    [Fact]
    public void A_world_with_time_flow_changes_its_six_levels_and_keeps_the_rest()
    {
        // A new save since 1.1.22650: the six levels, an unused slot, then Time Flow.
        var difficulty = Running(Rules.None, Tables.Shown("ZombieDamage", 3), new[] { 2, 2, 2, 2, 2, 2, 0, 1 }, out _);
        var table = Tables.Distinct();

        var writes = difficulty.ChangeLevels(new[] { 2, 2, 2, 4, 2, 2 }, table);

        Assert.NotNull(writes);
        Assert.Equal(3f, Tables.At(writes!, 4, 4, 1));
        Assert.Equal(new[] { 2, 2, 2, 4, 2, 2, 0, 1 }, difficulty.World!.Levels);
    }

    [Fact]
    public void The_same_six_levels_in_a_world_with_time_flow_change_nothing()
    {
        var difficulty = Running(Rules.None, Rules.None, new[] { 2, 2, 2, 2, 2, 2, 0, 1 }, out _);

        Assert.Null(difficulty.ChangeLevels(new[] { 2, 2, 2, 2, 2, 2 }, Tables.Distinct()));
        Assert.Equal(new[] { 2, 2, 2, 2, 2, 2, 0, 1 }, difficulty.World!.Levels);
    }

    [Fact]
    public void Changes_set_what_differs_clear_what_was_dropped_and_skip_rules_the_tab_does_not_show()
    {
        var current = new Dictionary<string, int> { ["same"] = 1, ["changed"] = 2, ["dropped"] = 3, ["foreign"] = 4 };
        var wanted = new Dictionary<string, int> { ["same"] = 1, ["changed"] = 5, ["added"] = 6 };

        var changes = WorldEdit.Changes(current, wanted, new[] { "same", "changed", "dropped", "added", "changed" });

        Assert.Equal(new List<(string, int?)> { ("changed", 5), ("dropped", null), ("added", 6) }, changes);
    }

    [Fact]
    public void A_world_message_reads_values_rules_levels_and_its_number()
    {
        var command = PageCommand.Parse(PageCommand.Prefix + "world|{\"values\":{\"ZombieDamage\":2},\"extraWaves\":true,\"rules\":{\"x|y|z\":\"On\"},\"levels\":[1,2,3,4,1,2],\"seq\":7}");

        var world = Assert.IsType<PageCommand.World>(command);
        Assert.Equal(2, Knobs.Find("ZombieDamage")!.ToShown(world.Rules.Get(Knobs.Find("ZombieDamage")!)!.Value), 4);
        Assert.True(world.Rules.ExtraWaves);
        Assert.Equal("On", world.Others["x|y|z"]);
        Assert.Equal(new[] { 1, 2, 3, 4, 1, 2 }, world.Levels);
        Assert.Equal(7, world.Seq);
    }

    [Fact]
    public void A_world_message_without_levels_is_for_a_world_that_has_none()
    {
        var world = Assert.IsType<PageCommand.World>(PageCommand.Parse(PageCommand.Prefix + "world|{\"values\":{},\"seq\":1}"));

        Assert.Null(world.Levels);
    }

    [Theory]
    [InlineData("[1,2,3]")]
    [InlineData("[1,2,3,4,5,1]")]
    [InlineData("\"2,2,2,2,2,2\"")]
    public void A_world_message_with_wrong_levels_is_refused(string levels)
    {
        var command = PageCommand.Parse(PageCommand.Prefix + "world|{\"values\":{},\"levels\":" + levels + ",\"seq\":1}");

        Assert.IsType<PageCommand.Unknown>(command);
    }

    [Fact]
    public void A_call_to_a_page_without_the_tab_script_asks_to_install_it_again()
    {
        Assert.IsType<PageCommand.NoScript>(PageCommand.Parse(PageCommand.Prefix + "noscript"));
    }

    [Theory]
    [InlineData(true, true, true)]
    [InlineData(false, true, false)]
    [InlineData(true, false, false)]
    [InlineData(false, false, false)]
    public void The_tab_shows_only_with_its_setting_on_in_a_world(bool isOn, bool isInWorld, bool shown)
    {
        Assert.Equal(shown, TabData.IsShown(isOn, isInWorld));
    }

    [Fact]
    public void Hidden_data_tells_the_tab_to_take_itself_off()
    {
        Assert.False(JsonNode.Parse(TabData.Hidden)!["shown"]!.GetValue<bool>());
    }

    [Fact]
    public void Tab_data_carries_the_world_values_levels_and_the_game_names()
    {
        var rules = Rules.FromShown(new Dictionary<string, double> { ["ZombieDamage"] = 2.5 }, false);
        var world = new RunningWorld(new[] { 1, 2, 3, 4, 1, 2 }, rules, new Dictionary<string, int>());
        var others = new Dictionary<string, string> { ["x|y|z"] = "On" };
        var gameParams = new List<GameParam> { new(4, 3, "Zombies", "Hard", "More damage") };
        var gamePresets = new List<GamePreset> { new(3, "Hard", "Tough", new[] { 3, 3, 3, 3, 3, 3 }, false) };

        var data = JsonNode.Parse(TabData.Build("{\"lang\":\"en\"}", world, others, gameParams, gamePresets, 9))!.AsObject();

        Assert.Equal("en", data["lang"]!.GetValue<string>());
        Assert.True(data["shown"]!.GetValue<bool>());
        Assert.Equal(9, data["seq"]!.GetValue<int>());
        Assert.Equal(2.5, data["world"]!["values"]!["ZombieDamage"]!.GetValue<double>(), 4);
        Assert.Equal(4, data["world"]!["levels"]![3]!.GetValue<int>());
        Assert.False(data["world"]!["extraWaves"]!.GetValue<bool>());
        Assert.Equal("On", data["world"]!["rules"]!["x|y|z"]!.GetValue<string>());
        Assert.Equal("More damage", data["params"]![0]!["effectDesc"]!.GetValue<string>());
        Assert.Equal(3, data["gamePresets"]![0]!["presetId"]!.GetValue<int>());
        Assert.Equal("Hard", data["gamePresets"]![0]!["name"]!.GetValue<string>());
    }

    [Fact]
    public void Tab_data_gives_the_tab_only_the_six_levels_of_a_world_with_time_flow()
    {
        var world = new RunningWorld(new[] { 1, 2, 3, 4, 1, 2, 0, 1 }, Rules.None, new Dictionary<string, int>());

        var data = JsonNode.Parse(TabData.Build("{}", world, new Dictionary<string, string>(), new List<GameParam>(), new List<GamePreset>(), 0))!.AsObject();

        Assert.Equal(new[] { 1, 2, 3, 4, 1, 2 }, data["world"]!["levels"]!.AsArray().Select(l => l!.GetValue<int>()));
    }

    [Fact]
    public void Tab_data_carries_Struggling_Survivors_levels_from_where_the_save_keeps_them()
    {
        var world = new RunningWorld(new[] { 2, 3, 2, 3, 3, 4, 0, 1, 4, 3, 4 }, Rules.None, new Dictionary<string, int>());

        var data = JsonNode.Parse(TabData.Build("{}", world, new Dictionary<string, string>(), new List<GameParam>(), new List<GamePreset>(), 0))!.AsObject();

        Assert.Equal(new[] { 4, 3, 4 }, data["world"]!["extraLevels"]!.AsArray().Select(l => l!.GetValue<int>()));
    }

    [Fact]
    public void Tab_data_for_a_world_without_levels_has_none()
    {
        var world = new RunningWorld(null, Rules.None, new Dictionary<string, int>());

        var data = JsonNode.Parse(TabData.Build("{}", world, new Dictionary<string, string>(), new List<GameParam>(), new List<GamePreset>(), 0))!.AsObject();

        Assert.Null(data["world"]!["levels"]);
        Assert.Equal(new[] { 2, 2, 2 }, data["world"]!["extraLevels"]!.AsArray().Select(l => l!.GetValue<int>()));
    }

    [Fact]
    public void A_world_the_mod_cannot_run_keeps_nothing_of_the_last_world()
    {
        var difficulty = Running(Rules.None, Tables.Shown("ZombieDamage", 3), Standard, out _);

        difficulty.Leave();

        // Otherwise the tab shows the last world's values and sends changes for a world that is gone.
        Assert.Null(difficulty.World);
        Assert.Null(difficulty.WantedExtraWaves());
        Assert.Null(difficulty.ChangeLevels(new[] { 2, 2, 2, 4, 2, 2 }, Tables.Distinct()));
    }

    [Fact]
    public void Values_held_for_a_new_game_are_used_up_by_a_world_the_mod_cannot_run()
    {
        var difficulty = new Difficulty(Rules.None);
        difficulty.HoldForNewGame(Tables.Shown("ZombieDamage", 3));

        difficulty.Leave();
        difficulty.Start(new WorldFacts(false, false, true, Standard), new FakeSave(), Tables.Distinct());

        Assert.True(difficulty.World!.Rules.IsEmpty);
    }
}
