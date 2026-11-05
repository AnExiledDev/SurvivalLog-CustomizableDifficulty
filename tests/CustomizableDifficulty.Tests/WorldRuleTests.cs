using System.Collections.Generic;
using System.Text.Json.Nodes;
using CustomizableDifficulty.Core;
using Xunit;

namespace CustomizableDifficulty.Tests;

/// <summary>World rules: the values a world sets for itself, kept in its save and played while it runs.</summary>
public class WorldRuleTests
{
    private const string LootRule = "com.dev.survivallog.lootrestock|Restock|Days";
    private static readonly int[] Levels = { 2, 2, 2, 2, 2, 2 };

    private static WorldFacts Facts(bool newGame = false, bool challenge = false) => new(false, challenge, newGame, Levels);

    private static Difficulty Running(FakeSave save, Rules own, Dictionary<string, int>? others = null)
    {
        var difficulty = new Difficulty(Rules.None);
        difficulty.HoldForNewGame(own, others);
        difficulty.Start(Facts(newGame: true), save, Tables.Distinct());

        return difficulty;
    }

    [Fact]
    public void A_new_game_keeps_other_mods_rules_in_its_save()
    {
        var save = new FakeSave();

        var difficulty = Running(save, Rules.None, new Dictionary<string, int> { [LootRule] = 3 });

        Assert.Equal(3, save.CurrentRun["CD.R." + LootRule]);
        Assert.Equal(3, difficulty.World!.Others[LootRule]);
    }

    [Fact]
    public void A_restart_carries_other_mods_rules_forward()
    {
        var save = new FakeSave();
        save.Runs.Add(WorldCounters.Encode(Rules.None, new Dictionary<string, int> { [LootRule] = 5 }));
        var difficulty = new Difficulty(Rules.None);

        difficulty.Start(Facts(), save, Tables.Distinct());

        Assert.Equal(5, difficulty.WorldRuleValues()![LootRule]);
    }

    [Fact]
    public void The_values_played_at_a_world_start_are_its_own_shown_values_and_other_mods_rules()
    {
        var save = new FakeSave();
        var own = Rules.FromShown(new Dictionary<string, double> { ["PrepHours"] = 2, ["StartingMoney"] = 1.5 }, extraWaves: false);

        var values = Running(save, own, new Dictionary<string, int> { [LootRule] = 7 }).WorldRuleValues()!;

        Assert.Equal(2000, values[OwnRules.IdOf("PrepHours")]);
        Assert.Equal(1500, values[OwnRules.IdOf("StartingMoney")]);
        Assert.Equal(2, values[OwnRules.IdOf(OwnRules.WavesKey)]);
        Assert.Equal(7, values[LootRule]);
        Assert.Equal(4, values.Count);
    }

    [Fact]
    public void No_world_values_outside_a_world_or_in_a_challenge()
    {
        var difficulty = new Difficulty(Rules.None);
        Assert.Null(difficulty.WorldRuleValues());

        difficulty.Start(Facts(challenge: true), new FakeSave(), Tables.Distinct());
        Assert.Null(difficulty.WorldRuleValues());
        Assert.Null(difficulty.ChangeWorldRule(LootRule, 1, new FakeSave(), Tables.Distinct()));
    }

    [Fact]
    public void Changing_an_own_value_in_a_world_stores_it_and_writes_its_row()
    {
        var save = new FakeSave();
        var difficulty = Running(save, Rules.None);

        var writes = difficulty.ChangeWorldRule(OwnRules.IdOf("GroundLoot"), 2500, save, Tables.Distinct());

        Assert.Equal(2500, save.CurrentRun["CD.6.2"]);
        Assert.Equal(2.5f, Tables.At(writes!, 6, 2, 2));
        Assert.Equal(2.5, difficulty.World!.Rules.Get(Knobs.Find("GroundLoot")!));
    }

    [Fact]
    public void Clearing_an_own_value_in_a_world_drops_it_and_the_row_goes_back_to_the_level()
    {
        var save = new FakeSave();
        var difficulty = Running(save, Tables.Shown("GroundLoot", 2.5));

        var writes = difficulty.ChangeWorldRule(OwnRules.IdOf("GroundLoot"), null, save, Tables.Distinct());

        Assert.False(save.CurrentRun.ContainsKey("CD.6.2"));
        Assert.Equal(Tables.Distinct()[6, 2, 2], Tables.At(writes!, 6, 2, 2));
        Assert.True(WorldCounters.IsMarked(save.CurrentRun));
    }

    [Fact]
    public void A_prep_time_change_in_a_world_is_stored_but_leaves_the_running_countdown_alone()
    {
        var save = new FakeSave();
        var difficulty = Running(save, Rules.None);

        var writes = difficulty.ChangeWorldRule(OwnRules.IdOf("PrepHours"), 3000, save, Tables.Distinct());

        Assert.Equal(3 * 3600 * 1000, save.CurrentRun["CD.2.1"]);
        Assert.DoesNotContain(writes!, w => w.Type == Knobs.PrepType);
        Assert.Equal(3 * 3600.0, difficulty.WorldPrep());
    }

    [Fact]
    public void An_own_value_out_of_range_is_kept_inside_its_slider()
    {
        var save = new FakeSave();
        var difficulty = Running(save, Rules.None);

        difficulty.ChangeWorldRule(OwnRules.IdOf("GroundLoot"), 99000, save, Tables.Distinct());

        Assert.Equal(5, difficulty.World!.Rules.Get(Knobs.Find("GroundLoot")!));
    }

    [Theory]
    [InlineData(1, true)]
    [InlineData(2, false)]
    public void Extra_waves_in_a_world_is_its_place_in_the_list(int stored, bool wanted)
    {
        var save = new FakeSave();
        var difficulty = Running(save, Rules.None);

        difficulty.ChangeWorldRule(OwnRules.IdOf(OwnRules.WavesKey), stored, save, Tables.Distinct());

        Assert.Equal(wanted ? 1 : 0, save.CurrentRun["CD.Waves"]);
        Assert.Equal(wanted, difficulty.WantedExtraWaves());
    }

    [Fact]
    public void Extra_waves_set_to_default_in_a_world_follows_global_again()
    {
        var save = new FakeSave();
        var difficulty = Running(save, Rules.None.WithWaves(true));

        difficulty.ChangeWorldRule(OwnRules.IdOf(OwnRules.WavesKey), 0, save, Tables.Distinct());

        Assert.False(save.CurrentRun.ContainsKey("CD.Waves"));
        Assert.Null(difficulty.World!.Rules.ExtraWaves);
    }

    [Fact]
    public void Another_mods_rule_changed_in_a_world_is_stored_without_touching_rows()
    {
        var save = new FakeSave();
        var difficulty = Running(save, Rules.None, new Dictionary<string, int> { [LootRule] = 3 });

        Assert.Null(difficulty.ChangeWorldRule(LootRule, 9, save, Tables.Distinct()));
        Assert.Equal(9, save.CurrentRun["CD.R." + LootRule]);

        difficulty.ChangeWorldRule(LootRule, null, save, Tables.Distinct());
        Assert.False(save.CurrentRun.ContainsKey("CD.R." + LootRule));
        Assert.False(difficulty.WorldRuleValues()!.ContainsKey(LootRule));
    }

    [Fact]
    public void A_change_in_an_old_world_the_mod_never_wrote_marks_it_so_restarts_keep_it()
    {
        var save = new FakeSave();
        var difficulty = new Difficulty(Rules.None);
        difficulty.Start(Facts(), save, Tables.Distinct());

        difficulty.ChangeWorldRule(LootRule, 4, save, Tables.Distinct());

        Assert.True(WorldCounters.IsMarked(save.CurrentRun));
        Assert.Equal(4, WorldCounters.CarryForward(new Dictionary<string, int>(), new[] { (IReadOnlyDictionary<string, int>?)save.CurrentRun })!["CD.R." + LootRule]);
    }

    [Fact]
    public void Ids_of_own_values_name_the_mod_the_section_and_the_key()
    {
        Assert.Equal("com.dev.survivallog.customizabledifficulty|Global|GroundLoot", OwnRules.IdOf("GroundLoot"));
        Assert.Equal(Knobs.Find("GroundLoot"), OwnRules.KnobOf(OwnRules.IdOf("GroundLoot")));
        Assert.Null(OwnRules.KnobOf(LootRule));
        Assert.Null(OwnRules.KnobOf("com.dev.survivallog.customizabledifficulty|New game|OpenFineTune"));
        Assert.True(OwnRules.IsWaves(OwnRules.IdOf(OwnRules.WavesKey)));
    }

    [Fact]
    public void The_panel_message_carries_other_mods_rules_as_cfg_text()
    {
        var command = PageCommand.Parse("slmod|cdiff|values|{\"values\":{},\"extraWaves\":null,\"rules\":{\"" + LootRule + "\":\" 3 \",\"blank\":\"\",\"num\":4}}");

        var values = Assert.IsType<PageCommand.Values>(command);
        Assert.Equal("3", values.Others[LootRule]);
        Assert.Single(values.Others);
    }

    [Fact]
    public void Other_mods_rules_show_their_description_in_the_game_language()
    {
        var rule = new OtherRule(LootRule, "Loot Restock", "Restock", "Days", "Days between restocks.\n补货间隔天数。", "int", new string[0], "3", 1, 30);

        var english = JsonNode.Parse(PageData.Build(Tables.Distinct(), Rules.None, new Preset[0], false, false, new[] { rule }))!["rules"]![0]!;
        var chinese = JsonNode.Parse(PageData.Build(Tables.Distinct(), Rules.None, new Preset[0], true, false, new[] { rule }))!["rules"]![0]!;

        Assert.Equal("Days between restocks.", (string)english["text"]!);
        Assert.Equal("补货间隔天数。", (string)chinese["text"]!);
        Assert.Equal(30, (double)english["max"]!);
        Assert.Equal("int", (string)english["kind"]!);
    }

    private static OtherRule Rule(string mod, string section, string key) =>
        new(mod + "|" + section + "|" + key, mod, section, key, key + ".", "bool", new string[0], "false", null, null);

    private static JsonArray Listed(params OtherRule[] rules) =>
        JsonNode.Parse(PageData.Build(Tables.Distinct(), Rules.None, new Preset[0], false, false, rules))!["rules"]!.AsArray();

    [Fact]
    public void Other_mods_rules_tell_the_panel_which_section_they_are_in()
    {
        var listed = Listed(Rule("Defense Manager", "Combat", "AllowDuringWaves"), Rule("Defense Manager", "Unlocks", "DoorUpgradesFromDayOne"));

        Assert.Equal("Combat", (string)listed[0]!["section"]!);
        Assert.Equal("Unlocks", (string)listed[1]!["section"]!);
    }

    [Fact]
    public void A_section_listed_apart_is_drawn_together_in_the_order_sections_first_appear()
    {
        var listed = Listed(
            Rule("Defense Manager", "Combat", "CrawlerDodgeChance"),
            Rule("Defense Manager", "Unlocks", "DoorUpgradesFromDayOne"),
            Rule("Package Bank", "Bank", "LargeSlots"),
            Rule("Defense Manager", "Combat", "AllowDuringWaves"),
            Rule("Defense Manager", "Unlocks", "WindowUpgradesFromDayOne"));

        var keys = new List<string>();

        foreach (var rule in listed) keys.Add((string)rule!["key"]!);

        Assert.Equal(new[] { "CrawlerDodgeChance", "AllowDuringWaves", "DoorUpgradesFromDayOne", "WindowUpgradesFromDayOne", "LargeSlots" }, keys);
    }

    [Fact]
    public void Two_mods_with_a_section_of_the_same_name_keep_their_own_headings()
    {
        var listed = Listed(Rule("Exposure", "General", "Enabled"), Rule("More Rewards", "General", "Enabled"), Rule("Exposure", "General", "Scale"));

        Assert.Equal(new[] { "Exposure", "Exposure", "More Rewards" }, new[] { (string)listed[0]!["mod"]!, (string)listed[1]!["mod"]!, (string)listed[2]!["mod"]! });
    }

    [Fact]
    public void Rules_compare_by_their_values()
    {
        Assert.True(Tables.Shown("GroundLoot", 2).SameAs(Tables.Shown("GroundLoot", 2)));
        Assert.False(Tables.Shown("GroundLoot", 2).SameAs(Tables.Shown("GroundLoot", 2.5)));
        Assert.False(Tables.Shown("GroundLoot", 2).SameAs(Tables.Shown("GroundLoot", 2, waves: true)));
        Assert.False(Tables.Shown("GroundLoot", 2).SameAs(Tables.Shown("ExplorationLoot", 2)));
    }
}

/// <summary>The save list's prep time left, for saves whose Prep Time the mod sets.</summary>
public class PrepMemoryTests
{
    [Fact]
    public void The_world_value_wins_over_global()
    {
        var memory = new PrepMemory();
        memory.Set("save1", 7200);

        Assert.Equal(7200, memory.ShownDelta("save1", Tables.Shown("PrepHours", -1)));
        Assert.Equal(-3600, memory.ShownDelta("other", Tables.Shown("PrepHours", -1)));
    }

    [Fact]
    public void Nothing_set_leaves_the_game_text_alone()
    {
        Assert.Null(new PrepMemory().ShownDelta("save1", Rules.None));
    }

    [Fact]
    public void A_world_set_back_to_global_is_forgotten()
    {
        var memory = new PrepMemory();
        memory.Set("save1", 7200);

        Assert.True(memory.Set("save1", null));
        Assert.Null(memory.Get("save1"));
        Assert.False(memory.Set("save1", null));
    }

    [Fact]
    public void Setting_the_same_value_again_is_no_change()
    {
        var memory = new PrepMemory();

        Assert.True(memory.Set("save1", 1800));
        Assert.False(memory.Set("save1", 1800));
        Assert.False(memory.Set("", 1800));
    }

    [Fact]
    public void It_round_trips_through_its_file_and_keeps_values_inside_the_slider()
    {
        var memory = new PrepMemory();
        memory.Set("save1", 7200);
        memory.Set("Save2", -1800);

        var read = PrepMemory.Parse(memory.Write());

        Assert.Equal(7200, read.Get("save1"));
        Assert.Equal(-1800, read.Get("save2"));
        Assert.Equal(38 * 3600, PrepMemory.Parse("{\"prepSeconds\":{\"x\":999999,\"y\":\"text\"}}").Get("x"));
        Assert.Equal(1, PrepMemory.Parse("{\"prepSeconds\":{\"x\":999999,\"y\":\"text\"}}").Count);
    }
}
