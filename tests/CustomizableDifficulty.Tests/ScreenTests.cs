using Xunit;

namespace CustomizableDifficulty.Tests;

// The panel on the game's difficulty screen, run against a screen laid out like the game's: tags sorted into groups,
// and a Hard page. Since 1.2.24510 the game takes any level on any page.
public class ScreenTests
{
    private const string Standard = "{ hard: false }";
    private const string Hard = "{ hard: true }";

    private static string Tuned(string key, string levels = "[2,2,2,2,2,2]") => "{\"levels\":" + levels + ",\"values\":{\"" + key + "\":3.3}}";

    // Tags in screen order: Starting Funds, Prep Time, Survival Consumption, Extreme Weather, Power Load, Zombie Horde
    // Intensity, Exploration Resources, ... so a setting's number is no longer its place in the row.
    [Theory]
    [InlineData("ZombieDamage", "Zombie Horde Intensity", "4", "Extreme Weather")]
    [InlineData("ExplorationLoot", "Exploration Resources", "6", "Zombie Horde Intensity")]
    [InlineData("HarsherWeather", "Extreme Weather", "5", "Zombie Horde Intensity")]
    public void A_tuned_value_marks_the_tag_of_its_own_setting(string key, string tag, string type, string otherTag)
    {
        var page = PageScript.On(Standard, held: Tuned(key));

        Assert.Equal(type, page.Text($"markOn('{tag}')"));
        Assert.Equal("", page.Text($"markOn('{otherTag}')"));
    }

    [Fact]
    public void Tags_of_settings_with_nothing_tuned_get_no_mark()
    {
        var page = PageScript.On(Standard, held: Tuned("StartingMoney"));

        foreach (var tag in new[] { "Day Length", "Self-Production", "Prices", "Power Load" }) Assert.Equal("", page.Text($"markOn('{tag}')"));
        Assert.Equal("1", page.Text("markOn('Starting Funds')"));
    }

    // Struggling Survivor's tags are folded away off Hard, and still get the mark.
    [Theory]
    [InlineData("SeedChance", "Self-Production", "8")]
    [InlineData("TradeValue", "Prices", "9")]
    [InlineData("DefensePower", "Power Load", "10")]
    public void A_tuned_Struggling_Survivor_value_marks_its_tag(string key, string tag, string type)
    {
        var page = PageScript.On(Standard, held: Tuned(key));

        Assert.Equal(type, page.Text($"markOn('{tag}')"));
        Assert.Equal("", page.Text("markOn('Starting Funds')"));
    }

    [Fact]
    public void The_panel_has_a_section_for_each_Struggling_Survivor_setting()
    {
        var html = PageScript.On(Standard, isOpen: true).Text("panelHtml()");

        foreach (var type in new[] { 8, 9, 10 }) Assert.Contains($"id=\"cdx-sec-{type}\"", html);
        Assert.DoesNotContain("id=\"cdx-sec-7\"", html);
    }

    // They have no level 1.
    [Fact]
    public void On_Hard_a_Struggling_Survivor_setting_offers_levels_2_to_4()
    {
        var html = PageScript.On(Hard, isOpen: true).Text("panelHtml()");

        Assert.DoesNotContain("data-type=\"8\" data-level=\"1\"", html);
        Assert.Contains("data-type=\"8\" data-level=\"2\"", html);
        Assert.Contains("data-type=\"10\" data-level=\"4\"", html);
    }

    [Fact]
    public void On_Hard_a_Struggling_Survivor_level_is_sent_to_the_game()
    {
        var page = PageScript.On(Hard, isOpen: true);

        page.Run("clickPanel({ act: 'level', type: 9, level: 3 })");

        Assert.Equal("SET_PARAM {\"index\":93}", page.Text("core.sent.join('|')"));
    }

    // Since 1.2.24510 the game takes a level for them on any page (Reducer_Web_DifficultySelect.RA_SetParam).
    [Fact]
    public void Off_Hard_a_Struggling_Survivor_level_is_sent_to_the_game()
    {
        var page = PageScript.On(Standard, isOpen: true);
        var html = page.Text("panelHtml()");

        page.Run("clickPanel({ act: 'level', type: 9, level: 3 })");

        Assert.Contains("data-type=\"9\" data-level=\"3\"", html);
        Assert.DoesNotContain("data-type=\"9\" data-level=\"1\"", html);
        Assert.Equal("SET_PARAM {\"index\":93}", page.Text("core.sent.join('|')"));
    }

    // Tables.Distinct gives Seed chance 0.811 at level 1 and 0.821 at level 2.
    [Fact]
    public void A_Struggling_Survivor_slider_has_no_mark_for_level_1()
    {
        var html = PageScript.On(Standard, isOpen: true).Text("panelHtml()");

        Assert.DoesNotContain("data-v=\"0.811\"", html);
        Assert.Contains("data-v=\"0.821\"", html);
    }

    [Theory]
    [InlineData(15, "+15")]
    [InlineData(-15, "-15")]
    public void Dish_quality_shows_points_with_a_sign(int points, string shown)
    {
        var page = PageScript.On(Standard, isOpen: true, held: "{\"levels\":[2,2,2,2,2,2],\"values\":{\"DishQuality\":" + points + "}}");

        Assert.Contains("data-key=\"DishQuality\" value=\"" + shown + "\"", page.Text("panelHtml()"));
    }

    // A new level on the Hard page brings the game's values for it, as it does for the six settings.
    [Fact]
    public void A_new_Struggling_Survivor_level_clears_its_tuned_values()
    {
        var page = PageScript.On(Hard, held: Tuned("TradeValue", "[2,3,2,3,3,4]"));

        page.Run("state.selection.levels = '2;3;2;3;3;4;1;4;3;4'; flush();");

        Assert.Equal("", page.Text("markOn('Prices')"));
    }

    [Fact]
    public void A_six_setting_level_change_keeps_Struggling_Survivor_values()
    {
        var page = PageScript.On(Hard, held: Tuned("TradeValue", "[2,3,2,3,3,4]"));

        page.Run("state.selection.levels = '3;3;2;3;3;4;1;4;4;4'; flush();");

        Assert.Equal("9", page.Text("markOn('Prices')"));
    }

    [Fact]
    public void On_Hard_the_lowest_level_is_sent_to_the_game()
    {
        var page = PageScript.On(Hard, isOpen: true);

        page.Run("clickPanel({ act: 'level', type: 1, level: 1 })");

        Assert.Equal("SET_PARAM {\"index\":11}", page.Text("core.sent.join('|')"));
    }

    [Fact]
    public void On_Hard_a_level_the_game_allows_is_still_sent()
    {
        var page = PageScript.On(Hard, isOpen: true);

        page.Run("clickPanel({ act: 'level', type: 1, level: 3 })");

        Assert.Equal("SET_PARAM {\"index\":13}", page.Text("core.sent.join('|')"));
    }

    [Fact]
    public void Off_Hard_the_lowest_level_is_sent()
    {
        var page = PageScript.On(Standard, isOpen: true);

        page.Run("clickPanel({ act: 'level', type: 1, level: 1 })");

        Assert.Equal("SET_PARAM {\"index\":11}", page.Text("core.sent.join('|')"));
    }

    [Fact]
    public void On_Hard_the_level_picker_offers_the_lowest_level()
    {
        var html = PageScript.On(Hard, isOpen: true).Text("panelHtml()");

        Assert.Contains("data-type=\"1\" data-level=\"1\"", html);
        Assert.DoesNotContain("class=\"off\"", html);
        Assert.Contains("data-type=\"1\" data-level=\"2\"", html);
    }

    [Fact]
    public void Off_Hard_the_level_picker_offers_the_lowest_level()
    {
        var html = PageScript.On(Standard, isOpen: true).Text("panelHtml()");

        Assert.Contains("data-type=\"1\" data-level=\"1\"", html);
        Assert.DoesNotContain("class=\"off\"", html);
    }

    // Builder has every level at 1. Since 1.2.24510 Hard takes those, so only the levels are sent.
    [Fact]
    public void On_Hard_loading_a_preset_with_the_lowest_level_only_sends_the_levels()
    {
        var page = PageScript.On(Hard, isOpen: true);

        page.Run("clickPanel({ act: 'load', id: 'b:0' })");

        Assert.Equal(
            "SET_PARAM {\"index\":11}|SET_PARAM {\"index\":21}|SET_PARAM {\"index\":31}|SET_PARAM {\"index\":41}|SET_PARAM {\"index\":51}|SET_PARAM {\"index\":61}",
            page.Text("core.sent.join('|')"));
    }

    // Nightmare has every level at 4, which Hard takes, so the game stays on Hard.
    [Fact]
    public void On_Hard_loading_a_preset_Hard_allows_stays_on_Hard()
    {
        var page = PageScript.On(Hard, isOpen: true);

        page.Run("clickPanel({ act: 'load', id: 'b:2' })");

        Assert.DoesNotContain("SELECT_PRESET", page.Text("core.sent.join('|')"));
        Assert.Contains("SET_PARAM {\"index\":14}", page.Text("core.sent.join('|')"));
    }

    [Fact]
    public void Off_Hard_loading_a_preset_only_sends_the_levels()
    {
        var page = PageScript.On(Standard, isOpen: true);

        page.Run("clickPanel({ act: 'load', id: 'b:0' })");

        Assert.Equal(
            "SET_PARAM {\"index\":11}|SET_PARAM {\"index\":21}|SET_PARAM {\"index\":31}|SET_PARAM {\"index\":41}|SET_PARAM {\"index\":51}|SET_PARAM {\"index\":61}",
            page.Text("core.sent.join('|')"));
    }

    // Values aren't levels, so the game still names the pick Hard, and the screen keeps showing it.
    [Fact]
    public void A_tuned_value_on_Hard_keeps_the_screen_on_Hard()
    {
        var page = PageScript.On(Hard, held: Tuned("ZombieDamage", "[2,3,2,3,3,4]"));

        Assert.Equal(5.0, page.Number("state.focusIdx"));
        Assert.Equal("4", page.Text("markOn('Zombie Horde Intensity')"));
    }

    [Fact]
    public void A_tuned_value_off_Hard_moves_the_screen_to_Custom()
    {
        var page = PageScript.On(Standard, held: Tuned("ZombieDamage"));

        Assert.Equal(6.0, page.Number("state.focusIdx"));
    }

    [Fact]
    public void The_search_box_shows_only_the_values_it_finds()
    {
        var page = PageScript.On(Standard, isOpen: true);
        var all = page.Text("rowsShown()");

        page.Run("typePanel({ act: 'find' }, 'dish quality')");
        Assert.Equal("DishQuality", page.Text("rowsShown()"));

        page.Run("typePanel({ act: 'find' }, 'zzzz')");
        Assert.Equal("", page.Text("rowsShown()"));
        Assert.Contains("Nothing matches.", page.Text("panelHtml()"));

        page.Run("typePanel({ act: 'find' }, '')");
        Assert.Equal(all, page.Text("rowsShown()"));
    }

    [Fact]
    public void Changed_only_shows_just_the_changed_values()
    {
        var page = PageScript.On(Standard, isOpen: true, held: Tuned("ZombieDamage"));

        page.Run("clickPanel({ act: 'only' })");

        Assert.Equal("ZombieDamage", page.Text("rowsShown()"));
    }

    // The section picked in the strip could be hidden by a search, so the search goes.
    [Fact]
    public void Picking_a_setting_in_the_strip_clears_the_search()
    {
        var page = PageScript.On(Standard, isOpen: true);
        var all = page.Text("rowsShown()");

        page.Run("typePanel({ act: 'find' }, 'dish quality'); clickPanel({ act: 'jump', type: 4 })");

        Assert.Equal(all, page.Text("rowsShown()"));
    }

    [Fact]
    public void Text_that_is_no_number_is_refused_and_a_number_after_it_is_taken()
    {
        var page = PageScript.On(Standard, isOpen: true);

        page.Run("typePanel({ act: 'num', key: 'DishQuality' }, 'abc', true)");
        Assert.Contains("This setting does not take that value.", page.Text("panelHtml()"));
        Assert.Equal("", page.Text("markOn('Self-Production')"));

        page.Run("typePanel({ act: 'num', key: 'DishQuality' }, '20', true)");
        Assert.DoesNotContain("This setting does not take that value.", page.Text("panelHtml()"));
        Assert.Contains("data-key=\"DishQuality\" value=\"+20\"", page.Text("panelHtml()"));
        Assert.Equal("8", page.Text("markOn('Self-Production')"));
    }

    [Fact]
    public void Undo_brings_back_what_Reset_all_cleared()
    {
        var page = PageScript.On(Standard, isOpen: true, held: Tuned("ZombieDamage"));

        page.Run("clickPanel({ act: 'reset-all' })");
        Assert.Equal("", page.Text("markOn('Zombie Horde Intensity')"));

        page.Run("clickPanel({ act: 'undo' })");
        Assert.Equal("4", page.Text("markOn('Zombie Horde Intensity')"));
    }
}
