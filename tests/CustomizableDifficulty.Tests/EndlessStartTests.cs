using CustomizableDifficulty.Core;
using Xunit;

namespace CustomizableDifficulty.Tests;

/// <summary>
/// The difficulty screen before a new pure endless world. Each test plays the game's calls in the game's order: a press
/// of start on the select screen, the start event it sends, and what the difficulty screen sends after. The select
/// screen's modes are the game's: 0 story, 1 pure endless, 2 challenge.
/// </summary>
public class EndlessStartTests
{
    private const int StoryMode = 0;
    private const int EndlessMode = 1;

    private bool _isOn = true;

    private EndlessStart NewStart() => new(() => _isOn);

    /// <summary>A pure endless pick, as far as the game sending its endless start.</summary>
    private static bool PickEndless(EndlessStart start)
    {
        start.PickStarting(EndlessMode, isEndlessMode: true);

        var showsScreen = start.ShowsScreen(isEndless: true);

        if (showsScreen) start.ScreenShown();

        start.PickDone();

        return showsScreen;
    }

    [Fact]
    public void A_pure_endless_pick_opens_the_screen_and_its_confirm_starts_endless()
    {
        var start = NewStart();

        Assert.True(PickEndless(start));
        Assert.True(start.TakesConfirm(isEndless: false));
    }

    [Fact]
    public void Only_the_first_confirm_turns_endless_on()
    {
        var start = NewStart();

        PickEndless(start);
        start.TakesConfirm(isEndless: false);

        Assert.False(start.TakesConfirm(isEndless: false));
    }

    [Fact]
    public void A_story_pick_and_its_confirm_are_left_alone()
    {
        var start = NewStart();

        start.PickStarting(StoryMode, isEndlessMode: false);
        start.PickDone();

        Assert.False(start.TakesConfirm(isEndless: false));
    }

    [Fact]
    public void A_challenge_confirm_sends_endless_and_never_opens_the_screen()
    {
        var start = NewStart();

        // The game opens the challenge setup from the select screen in mode 2, with endless mode on.
        start.PickStarting(EndlessStart.ChallengeMode, isEndlessMode: true);

        Assert.False(start.ShowsScreen(isEndless: true));

        start.PickDone();

        Assert.False(start.ShowsScreen(isEndless: true));
        Assert.False(start.TakesConfirm(isEndless: true));
    }

    [Fact]
    public void An_endless_start_outside_a_pick_never_opens_the_screen()
    {
        var start = NewStart();

        PickEndless(start);
        start.TakesConfirm(isEndless: false);

        Assert.False(start.ShowsScreen(isEndless: true));
    }

    [Fact]
    public void Turned_off_the_pick_starts_endless_the_way_the_game_does()
    {
        _isOn = false;

        var start = NewStart();

        Assert.False(PickEndless(start));
        Assert.False(start.TakesConfirm(isEndless: false));
    }

    [Fact]
    public void Turned_off_while_the_screen_is_open_the_confirm_still_starts_endless()
    {
        var start = NewStart();

        PickEndless(start);
        _isOn = false;

        Assert.True(start.TakesConfirm(isEndless: false));
    }

    [Fact]
    public void Back_on_the_endless_screen_opens_the_endless_select_screen_once()
    {
        var start = NewStart();

        PickEndless(start);
        start.BackPressed();

        Assert.Equal(EndlessMode, start.SelectMode(StoryMode));

        start.BackDone();

        Assert.Equal(StoryMode, start.SelectMode(StoryMode));
    }

    [Fact]
    public void After_back_a_confirm_from_a_story_screen_is_left_alone()
    {
        var start = NewStart();

        PickEndless(start);
        start.BackPressed();
        start.SelectMode(StoryMode);
        start.BackDone();

        Assert.False(start.TakesConfirm(isEndless: false));
    }

    [Fact]
    public void Back_on_a_story_screen_opens_the_story_select_screen()
    {
        var start = NewStart();

        start.PickStarting(StoryMode, isEndlessMode: false);
        start.PickDone();
        start.BackPressed();

        Assert.Equal(StoryMode, start.SelectMode(StoryMode));
    }

    [Fact]
    public void A_new_story_pick_forgets_an_endless_screen_left_open()
    {
        var start = NewStart();

        PickEndless(start);
        start.PickStarting(StoryMode, isEndlessMode: false);
        start.PickDone();

        Assert.False(start.TakesConfirm(isEndless: false));
    }

    [Fact]
    public void A_pick_that_could_not_be_read_forgets_an_endless_screen_left_open()
    {
        var start = NewStart();

        PickEndless(start);
        start.Cancel();

        Assert.False(start.TakesConfirm(isEndless: false));
    }

    [Fact]
    public void Other_select_screens_open_in_the_mode_the_game_asks_for()
    {
        var start = NewStart();

        PickEndless(start);

        Assert.Equal(EndlessStart.ChallengeMode, start.SelectMode(EndlessStart.ChallengeMode));
        Assert.True(start.TakesConfirm(isEndless: false));
    }
}
