using Xunit;

namespace CustomizableDifficulty.Tests;

// The panel on the game's difficulty screen, run against a screen laid out like the game's: tags sorted into groups,
// and a Hard page where the game takes no level below 2 for the six settings.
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
    public void Tags_of_settings_the_panel_does_not_tune_get_no_mark()
    {
        var page = PageScript.On(Standard, held: Tuned("StartingMoney"));

        foreach (var tag in new[] { "Day Length", "Self-Production", "Prices", "Power Load" }) Assert.Equal("", page.Text($"markOn('{tag}')"));
        Assert.Equal("1", page.Text("markOn('Starting Funds')"));
    }

    [Fact]
    public void On_Hard_the_lowest_level_is_not_sent_to_the_game()
    {
        var page = PageScript.On(Hard, isOpen: true);

        page.Run("clickPanel({ act: 'level', type: 1, level: 1 })");

        Assert.Equal(0, page.Number("core.sent.length"));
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
    public void On_Hard_the_level_picker_shows_the_lowest_level_greyed_out()
    {
        var html = PageScript.On(Hard, isOpen: true).Text("panelHtml()");

        Assert.DoesNotContain("data-type=\"1\" data-level=\"1\"", html);
        Assert.Contains("<span class=\"off\">L1</span>", html);
        Assert.Contains("data-type=\"1\" data-level=\"2\"", html);
    }

    [Fact]
    public void Off_Hard_the_level_picker_offers_the_lowest_level()
    {
        var html = PageScript.On(Standard, isOpen: true).Text("panelHtml()");

        Assert.Contains("data-type=\"1\" data-level=\"1\"", html);
        Assert.DoesNotContain("class=\"off\"", html);
    }

    // Builder has every level at 1. Hard drops those, so the screen goes to Custom first, as the game does when the
    // player picks Custom.
    [Fact]
    public void On_Hard_loading_a_preset_with_the_lowest_level_leaves_Hard_first()
    {
        var page = PageScript.On(Hard, isOpen: true);

        page.Run("clickPanel({ act: 'load', id: 'b:0' })");

        Assert.Equal(
            "SELECT_PRESET {\"index\":-1}|SET_PARAM {\"index\":11}|SET_PARAM {\"index\":21}|SET_PARAM {\"index\":31}|SET_PARAM {\"index\":41}|SET_PARAM {\"index\":51}|SET_PARAM {\"index\":61}",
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

    // The game keeps Hard on until the player picks another page, so the screen must keep showing Hard.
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
}
