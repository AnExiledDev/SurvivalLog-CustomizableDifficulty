using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using CustomizableDifficulty.Core;
using Xunit;

namespace CustomizableDifficulty.Tests;

public class PanelTextsTests
{
    private const string Standard = "{ hard: false }";

    private static readonly string[] ValueEnds = { "more", "less", "same", "zero", "total" };

    private static string Script()
    {
        using var stream = typeof(PanelTextsTests).Assembly.GetManifestResourceStream("CustomizableDifficulty.page.js")!;
        using var reader = new StreamReader(stream);

        return reader.ReadToEnd();
    }

    [Fact]
    public void Every_line_the_page_reads_by_name_is_sent_and_every_one_sent_is_read()
    {
        var sent = PanelTexts.Lines.Select(line => line.Name).Where(name => !name.Contains('.')).ToHashSet();
        var read = Regex.Matches(Script(), @"\bword\('([A-Za-z0-9]+)'\)").Select(match => match.Groups[1].Value).Distinct().ToArray();

        Assert.NotEmpty(read);
        Assert.All(read, name => Assert.Contains(name, sent));
        Assert.All(sent, name => Assert.Contains(name, read));
    }

    /// <summary>The page reads a value's sentence as its key plus how it compares to Standard, so each key needs its lines.</summary>
    [Fact]
    public void Every_value_has_a_sentence_for_each_way_it_can_go()
    {
        var sent = PanelTexts.Lines.Select(line => line.Name).ToHashSet();

        foreach (var knob in Knobs.All)
        {
            if (knob.Key == "PrepHours")
            {
                Assert.Contains("PrepHours.total", sent);
                continue;
            }

            Assert.Contains(knob.Key + ".same", sent);
            Assert.Contains(knob.Key + ".more", sent);

            // The chance of bad weather clearing up starts at none, so it can only go up.
            if (knob.Key != "ClearWeather") Assert.Contains(knob.Key + ".less", sent);
        }
    }

    [Fact]
    public void Every_value_sentence_belongs_to_a_value()
    {
        var keys = Knobs.All.Select(knob => knob.Key).ToHashSet();

        foreach (var (name, _) in PanelTexts.Lines.Where(line => line.Name.Contains('.')))
        {
            var parts = name.Split('.');

            Assert.Contains(parts[0], keys);
            Assert.Contains(parts[1], ValueEnds);
        }
    }

    /// <summary>The page fills {n}, {name} and the like by name, so a translation has to keep every one of them.</summary>
    [Fact]
    public void Both_languages_have_the_same_named_slots()
    {
        foreach (var (name, text) in PanelTexts.Lines.Concat(PanelTexts.Notes))
        {
            Assert.True(Slots(text.En) == Slots(text.Zh), $"{name}: \"{text.En}\" and \"{text.Zh}\"");
        }
    }

    /// <summary>Every line a player reads lives in PanelTexts or KnobTexts, where a translation can reach it.</summary>
    [Fact]
    public void The_page_keeps_no_Chinese()
    {
        var script = Script();

        Assert.DoesNotMatch(@"[\u3000-\u9fff\uff00-\uffef]", script);
        Assert.DoesNotMatch(@"\\u[3-9][0-9a-fA-F]{3}", script);
    }

    [Fact]
    public void Each_language_sends_its_own_words()
    {
        Assert.Equal("DIFFICULTY", PageScript.On(Standard).Text("window.__slcdWords.tabDiff"));
        Assert.Equal("难度", PageScript.On(Standard, isChinese: true).Text("window.__slcdWords.tabDiff"));
    }

    /// <summary>Each row says what its value means, found by the value's key, in the game's language.</summary>
    [Theory]
    [InlineData(false, "Morale settles 3.3 points higher than Standard.")]
    [InlineData(true, "心态会稳定在比标准高 3.3 点的位置。")]
    public void Every_row_finds_its_sentence(bool isChinese, string morale)
    {
        var html = PageScript.On(Standard, isOpen: true, held: "{\"levels\":[2,2,2,2,2,2],\"values\":{\"Morale\":3.3}}", isChinese: isChinese).Text("panelHtml()");

        Assert.Contains(morale, html);
        Assert.DoesNotMatch(@"[A-Za-z]+\.(more|less|same|zero|total)\b", html);
    }

    [Fact]
    public void Built_in_names_are_taken_in_either_language()
    {
        var names = BuiltInPresets.Names().ToArray();

        Assert.Contains("builder", names);
        Assert.Contains("噩梦", names);
        Assert.True(BuiltInPresets.IsBuiltInName("拾荒求生"));
    }

    [Fact]
    public void A_note_without_words_shows_its_name()
    {
        Assert.Equal("noSuchNote", PanelTexts.Note("noSuchNote", false));
        Assert.Equal("代码已复制。粘贴到任何地方即可分享这个预设。", PanelTexts.Note("copied", true));
    }

    private static string Slots(string text) =>
        string.Join(",", Regex.Matches(text, @"\{([a-z]+)\}").Select(match => match.Groups[1].Value).Distinct().OrderBy(slot => slot));
}
