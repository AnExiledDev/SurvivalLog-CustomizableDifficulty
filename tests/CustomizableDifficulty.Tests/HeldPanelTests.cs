using System;
using System.Linq;
using System.Text.Json.Nodes;
using CustomizableDifficulty.Core;
using Xunit;

namespace CustomizableDifficulty.Tests;

// Leaving the difficulty screen throws the panel away; what it held comes back from the plugin when the screen opens again.
public class HeldPanelTests
{
    private const string Message = "slmod|cdiff|values|{\"values\":{\"HungerSpeed\":1.5},\"extraWaves\":true,\"rules\":{\"other.rule\":\"3\"},\"levels\":[1,2,3,4,2,2]}";

    private static JsonNode Held(string message) => JsonNode.Parse(Assert.IsType<PageCommand.Values>(PageCommand.Parse(message)).Held)!;

    [Fact]
    public void Panel_values_keep_the_levels_values_waves_and_rules_the_panel_held()
    {
        var held = Held(Message);

        Assert.Equal(new[] { 1, 2, 3, 4, 2, 2 }, held["levels"]!.AsArray().Select(l => l!.GetValue<int>()));
        Assert.Equal(1.5, held["values"]!["HungerSpeed"]!.GetValue<double>(), 6);
        Assert.True(held["extraWaves"]!.GetValue<bool>());
        Assert.Equal("3", held["rules"]!["other.rule"]!.GetValue<string>());
    }

    [Theory]
    [InlineData("[1,2,3,4]")]
    [InlineData("[1,2,3,5,2,2]")]
    [InlineData("[0,2,3,4,2,2]")]
    [InlineData("\"2;2;2;2;2;2\"")]
    public void Levels_that_are_not_six_screen_levels_are_left_out(string levels)
    {
        var held = Held("slmod|cdiff|values|{\"values\":{\"HungerSpeed\":1.5},\"levels\":" + levels + "}");

        Assert.Null(held["levels"]);
        Assert.Equal(1.5, held["values"]!["HungerSpeed"]!.GetValue<double>(), 6);
    }

    [Fact]
    public void Page_data_hands_back_what_the_panel_held()
    {
        var held = Assert.IsType<PageCommand.Values>(PageCommand.Parse(Message)).Held;

        var data = JsonNode.Parse(PageData.Build(Tables.Distinct(), Rules.None, Array.Empty<Preset>(), false, false, held: held))!;

        Assert.Equal(1.5, data["held"]!["values"]!["HungerSpeed"]!.GetValue<double>(), 6);
        Assert.Equal(6, data["held"]!["levels"]!.AsArray().Count);
    }

    [Fact]
    public void Page_data_holds_nothing_before_the_panel_sends_its_values()
    {
        var data = JsonNode.Parse(PageData.Build(Tables.Distinct(), Rules.None, Array.Empty<Preset>(), false, false))!;

        Assert.Null(data["held"]);
    }
}
