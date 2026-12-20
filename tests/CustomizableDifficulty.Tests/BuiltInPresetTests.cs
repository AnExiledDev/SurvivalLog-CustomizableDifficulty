using System.Linq;
using System.Text.Json.Nodes;
using CustomizableDifficulty.Core;
using Xunit;

namespace CustomizableDifficulty.Tests;

public class BuiltInPresetTests
{
    [Fact]
    public void Every_built_in_preset_sets_the_thirteen_values_of_the_six_settings_inside_their_sliders()
    {
        foreach (var builtIn in BuiltInPresets.All)
        {
            var preset = builtIn.Preset;

            Assert.Equal(Knobs.Types, preset.Levels.Count);
            Assert.All(preset.Levels, level => Assert.InRange(level, 1, Knobs.Levels));
            Assert.NotNull(preset.ExtraWaves);

            foreach (var knob in Knobs.All)
            {
                // Struggling Survivor's values follow the level the world has.
                if (knob.IsExtra)
                {
                    Assert.False(preset.Shown.ContainsKey(knob.Key), $"{builtIn.Name.En} sets {knob.Key}");
                    continue;
                }

                Assert.True(preset.Shown.TryGetValue(knob.Key, out var value), $"{builtIn.Name.En} lacks {knob.Key}");
                Assert.Equal(knob.Clamp(value), value);
            }
        }
    }

    [Fact]
    public void Builder_is_easier_and_nightmare_harder_than_the_game_levels_they_sit_on()
    {
        var builder = BuiltInPresets.All.Single(p => p.Name.En == "Builder").Preset.Shown;
        var nightmare = BuiltInPresets.All.Single(p => p.Name.En == "Nightmare").Preset.Shown;

        // The game's level 1 and level 4 values, as the player sees them.
        Assert.True(builder["StartingMoney"] > 1.5 && builder["ZombieDamage"] < 0.5 && builder["ExplorationLoot"] > 1.3);
        Assert.True(nightmare["StartingMoney"] < 0.4 && nightmare["ZombieDamage"] > 1.5 && nightmare["ExplorationLoot"] < 0.5);
    }

    [Fact]
    public void Built_in_presets_are_marked_extra_waves_as_the_design_says()
    {
        Assert.Equal(new bool?[] { false, false, true }, BuiltInPresets.All.Select(p => p.Preset.ExtraWaves).ToArray());
    }

    [Theory]
    [InlineData("Builder")]
    [InlineData(" nightmare ")]
    [InlineData("SCAVENGER")]
    [InlineData("噩梦")]
    public void A_player_preset_cannot_take_a_built_in_name(string name) => Assert.True(BuiltInPresets.IsBuiltInName(name));

    [Theory]
    [InlineData("My builder")]
    [InlineData("")]
    [InlineData(null)]
    public void Other_names_are_free(string? name) => Assert.False(BuiltInPresets.IsBuiltInName(name));

    [Fact]
    public void Page_data_names_built_in_presets_in_the_game_language_and_keeps_their_values()
    {
        var english = JsonNode.Parse(PageData.Build(Tables.Distinct(), Rules.None, new Preset[0], false, false))!["builtIn"]!.AsArray();
        var chinese = JsonNode.Parse(PageData.Build(Tables.Distinct(), Rules.None, new Preset[0], true, false))!["builtIn"]!.AsArray();

        Assert.Equal(BuiltInPresets.All.Count, english.Count);
        Assert.Equal("Nightmare", english[2]!["name"]!.GetValue<string>());
        Assert.Equal("噩梦", chinese[2]!["name"]!.GetValue<string>());
        Assert.Equal(-4.5, english[2]!["values"]!["PrepHours"]!.GetValue<double>());
        Assert.Equal(new[] { 3, 2, 4, 1, 3, 4 }, english[1]!["levels"]!.AsArray().Select(n => n!.GetValue<int>()).ToArray());
        Assert.True(english[2]!["extraWaves"]!.GetValue<bool>());
        Assert.StartsWith("Harder than every level", english[2]!["desc"]!.GetValue<string>());
        Assert.StartsWith("比所有档位都调到最难", chinese[2]!["desc"]!.GetValue<string>());
    }

    [Fact]
    public void Page_data_names_the_values_in_the_game_language_as_the_panel_shows_them()
    {
        var english = JsonNode.Parse(PageData.Build(Tables.Distinct(), Rules.None, new Preset[0], false, false))!["knobs"]!.AsArray();
        var chinese = JsonNode.Parse(PageData.Build(Tables.Distinct(), Rules.None, new Preset[0], true, false))!["knobs"]!.AsArray();
        var prep = Knobs.All.ToList().FindIndex(knob => knob.Key == "PrepHours");

        Assert.Equal(KnobTexts.Names[Knobs.All[0].Key].En, english[0]!["name"]!.GetValue<string>());
        Assert.Equal(KnobTexts.Names[Knobs.All[0].Key].Zh, chinese[0]!["name"]!.GetValue<string>());
        Assert.Equal("Prep time", english[prep]!["name"]!.GetValue<string>());
        Assert.Equal("准备时间", chinese[prep]!["name"]!.GetValue<string>());
    }
}
