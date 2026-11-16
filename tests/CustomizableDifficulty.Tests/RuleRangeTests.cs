using CustomizableDifficulty.Core;
using Xunit;

namespace CustomizableDifficulty.Tests;

// A setting with no range of its own still gets a slider when its description says what range it takes.
public class RuleRangeTests
{
    [Fact]
    public void A_description_that_says_from_and_to_gives_the_slider_its_ends()
    {
        var range = OtherRule.RangeIn("Meals and ingredients. From 0.25 to 20: 1 is the game's pace.\n餐食。0.25 到 20。");

        Assert.Equal((0.25, 20.0), range);
    }

    [Fact]
    public void A_range_written_high_to_low_still_runs_low_to_high()
    {
        Assert.Equal((10.0, 350.0), OtherRule.RangeIn("From 350 to 10 meters."));
    }

    [Theory]
    [InlineData("Days between restocks.")]
    [InlineData("From 5 to 5.")]
    [InlineData("Days between restocks.\nFrom 1 to 30")]
    public void No_range_without_a_from_and_to_in_the_english_line(string description)
    {
        Assert.Null(OtherRule.RangeIn(description));
    }
}
