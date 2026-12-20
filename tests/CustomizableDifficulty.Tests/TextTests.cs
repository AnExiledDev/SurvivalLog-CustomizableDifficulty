using System.Collections.Generic;
using CustomizableDifficulty.Core;
using Xunit;

namespace CustomizableDifficulty.Tests;

public class TextTests
{
    [Theory]
    [InlineData("", null)]
    [InlineData("  ", null)]
    [InlineData("1.5", 1.5)]
    [InlineData("x1.25", 1.25)]
    [InlineData("-3h", -3.0)]
    [InlineData("abc", null)]
    [InlineData("NaN", null)]
    public void Cfg_numbers(string text, double? expected) => Assert.Equal(expected, CfgText.Number(text));

    [Fact]
    public void Cfg_waves() 
    {
        Assert.True(CfgText.Waves("On"));
        Assert.False(CfgText.Waves(" Off "));
        Assert.Null(CfgText.Waves("Default"));
        Assert.Equal("Off", CfgText.Waves(false));
    }

    [Fact]
    public void Presets_survive_write_and_parse()
    {
        var preset = new Preset("Hard", new[] { 4, 3, 2, 1, 4, 3 }, new Dictionary<string, double> { ["Morale"] = -10 }, true);

        var back = Presets.Parse(Presets.Write(new[] { preset }));

        Assert.Single(back);
        Assert.Equal("Hard", back[0].Name);
        Assert.Equal(new[] { 4, 3, 2, 1, 4, 3 }, back[0].Levels);
        Assert.Equal(-10, back[0].Shown["Morale"]);
        Assert.True(back[0].ExtraWaves);
    }

    [Fact]
    public void A_preset_keeps_other_mods_values_by_id()
    {
        var preset = new Preset("Mine", new[] { 2, 2, 2, 2, 2, 2 }, new Dictionary<string, double>(), null, new Dictionary<string, string> { ["com.dev.survivallog.daylength/General/DayLength"] = "48", ["gone.mod/A/B"] = "true" });

        var back = Presets.Parse(Presets.Write(new[] { preset }));

        Assert.NotNull(back[0].Rules);
        Assert.Equal("48", back[0].Rules!["com.dev.survivallog.daylength/General/DayLength"]);
        Assert.Equal("true", back[0].Rules!["gone.mod/A/B"]);
    }

    [Fact]
    public void A_preset_that_never_stored_other_mods_values_leaves_them_alone_but_an_empty_set_clears_them()
    {
        var old = Presets.Parse("[{\"name\":\"Old\",\"levels\":[2,2,2,2,2,2],\"values\":{}}]");
        var empty = Presets.Parse("[{\"name\":\"New\",\"levels\":[2,2,2,2,2,2],\"values\":{},\"rules\":{}}]");

        Assert.Null(old[0].Rules);
        Assert.False(Presets.ToJson(old[0]).ContainsKey("rules"));
        Assert.NotNull(empty[0].Rules);
        Assert.Empty(empty[0].Rules!);
        Assert.True(Presets.ToJson(empty[0]).ContainsKey("rules"));
    }

    [Fact]
    public void Other_mods_values_from_the_page_are_cleaned()
    {
        var command = PageCommand.Parse("slmod|cdiff|save|{\"name\":\"Mine\",\"levels\":[2],\"values\":{},\"rules\":{\"a/b/c\":\" 5 \",\"a/b/d\":\"  \",\"a/b/e\":3,\" \":\"1\"}}");

        var rules = Assert.IsType<PageCommand.SavePreset>(command).Preset.Rules!;

        Assert.Equal("5", rules["a/b/c"]);
        Assert.Single(rules);
    }

    [Theory]
    [InlineData("not json")]
    [InlineData("{}")]
    [InlineData("")]
    public void A_broken_preset_file_reads_as_no_presets(string json) => Assert.Empty(Presets.Parse(json));

    [Fact]
    public void Saving_under_an_existing_name_replaces_it_and_a_full_list_refuses()
    {
        var presets = new List<Preset>();

        for (var i = 0; i < Presets.MaxPresets; i++) Assert.True(Presets.Put(presets, new Preset("p" + i, new[] { 2, 2, 2, 2, 2, 2 }, new Dictionary<string, double>(), null)));

        Assert.True(Presets.Put(presets, new Preset("P3", new[] { 4, 4, 4, 4, 4, 4 }, new Dictionary<string, double>(), null)));
        Assert.Equal(4, presets[3].Levels[0]);
        Assert.False(Presets.Put(presets, new Preset("new", new[] { 2, 2, 2, 2, 2, 2 }, new Dictionary<string, double>(), null)));
        Assert.True(Presets.Remove(presets, " p0 "));
        Assert.Equal(Presets.MaxPresets - 1, presets.Count);
    }

    [Fact]
    public void A_preset_from_the_page_is_cleaned()
    {
        var command = PageCommand.Parse("slmod|cdiff|save|{\"name\":\"  Mine  \",\"levels\":[9,1],\"values\":{\"StartingMoney\":99,\"Bogus\":1}}");

        var preset = Assert.IsType<PageCommand.SavePreset>(command).Preset;

        Assert.Equal("Mine", preset.Name);
        Assert.Equal(new[] { 2, 1, 2, 2, 2, 2 }, preset.Levels);
        Assert.Equal(10, preset.Shown["StartingMoney"]);
        Assert.False(preset.Shown.ContainsKey("Bogus"));
    }

    [Fact]
    public void Panel_values_parse_to_row_rules()
    {
        var command = PageCommand.Parse("slmod|cdiff|values|{\"values\":{\"HungerSpeed\":1.5},\"extraWaves\":false}");

        var rules = Assert.IsType<PageCommand.Values>(command).Rules;

        Assert.Equal(0.5, rules.Get(Knobs.Find("HungerSpeed")!)!.Value, 6);
        Assert.False(rules.ExtraWaves);
    }

    [Fact]
    public void Panel_values_with_null_waves_follow_the_level()
    {
        var rules = Assert.IsType<PageCommand.Values>(PageCommand.Parse("slmod|cdiff|values|{\"values\":{},\"extraWaves\":null}")).Rules;

        Assert.True(rules.IsEmpty);
    }

    [Fact]
    public void A_box_taking_or_leaving_focus_takes_or_gives_back_the_keyboard()
    {
        // Without the keyboard the game sends nothing typed to the panel's boxes.
        Assert.True(Assert.IsType<PageCommand.Focus>(PageCommand.Parse("slmod|cdiff|focus|1")).IsTyping);
        Assert.False(Assert.IsType<PageCommand.Focus>(PageCommand.Parse("slmod|cdiff|focus|0")).IsTyping);
    }

    [Theory]
    [InlineData("other|thing")]
    [InlineData("slmod|cdiff|values|not json")]
    [InlineData("slmod|cdiff|delete|   ")]
    [InlineData("slmod|cdiff|launch|x")]
    [InlineData("slmod|cdiff|focus|yes")]
    [InlineData("slmod|cdiff|focus")]
    public void Malformed_messages_are_unknown(string message) => Assert.IsType<PageCommand.Unknown>(PageCommand.Parse(message));

    [Fact]
    public void The_panel_script_cannot_end_the_install_call_early()
    {
        var install = PageCalls.Install("a\"b\\c\n</script>" + (char)0x2028, "", "{}");

        Assert.Contains("w.eval(\"a\\\"b\\\\c\\u000a\\u003c/script>\\u2028\")", install);
    }

    [Fact]
    public void The_words_go_in_ahead_of_the_data()
    {
        var install = PageCalls.Install("script", "w.__slcdWords={};", "{}");

        Assert.Contains("w.__slcdWords={};w.__slcdiff.init({})", install);
    }

    [Fact]
    public void Page_data_carries_every_knob_and_the_global_value()
    {
        var json = System.Text.Json.Nodes.JsonNode.Parse(PageData.Build(Tables.Distinct(), Tables.Shown("Morale", 7), new Preset[0], false, true))!;

        Assert.Equal(25, json["knobs"]!.AsArray().Count);
        Assert.Equal(7, json["knobs"]![3]!["global"]!.GetValue<double>());
        Assert.Null(json["knobs"]![0]!["global"]);
        Assert.True(json["open"]!.GetValue<bool>());
    }
}
