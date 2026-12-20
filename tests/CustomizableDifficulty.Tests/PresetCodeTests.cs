using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Nodes;
using CustomizableDifficulty.Core;
using ExiledToolkit.Kit;
using Xunit;

namespace CustomizableDifficulty.Tests;

public class PresetCodeTests
{
    private static readonly Preset[] NoPresets = new Preset[0];

    private static Preset Mine(string name = "Mine") =>
        new(name, new[] { 3, 2, 1, 4, 2, 3 }, new Dictionary<string, double> { ["Morale"] = -10 }, true, new Dictionary<string, string> { ["a/b"] = "48" });

    private static string Code(string text) => ShareCodec.Pack(PresetCode.Prefix, text);

    private static string Problem(string? pasted) => PresetCode.Paste(pasted, NoPresets).WordKey;

    [Fact]
    public void A_preset_comes_back_from_its_code_with_every_field()
    {
        var rules = new Dictionary<string, string> { ["Game Rules/Rules/NoRot"] = "a\tb\nc%25 中文 d", ["Loot Restock/Loot/Days"] = "3" };
        var shown = new Dictionary<string, double> { ["StartingMoney"] = 1.35, ["PrepHours"] = -4.5, ["HungerSpeed"] = 0.45 };
        var preset = new Preset("我的 噩梦 %09 run", new[] { 1, 2, 3, 4, 1, 2 }, shown, false, rules);

        var (back, problem) = PresetCode.Read(PresetCode.Write(preset));

        Assert.Null(problem);
        Assert.NotNull(back);
        Assert.Equal(preset.Name, back.Name);
        Assert.Equal(preset.Levels, back.Levels);
        Assert.Equal(shown, back.Shown);
        Assert.False(back.ExtraWaves);
        Assert.Equal(rules, back.Rules);
    }

    [Fact]
    public void A_code_keeps_no_rules_apart_from_an_empty_rules_list_and_no_waves_choice()
    {
        var plain = new Preset("Plain", new[] { 2, 2, 2, 2, 2, 2 }, new Dictionary<string, double>(), null);

        var noRules = PresetCode.Read(PresetCode.Write(plain)).Preset;
        var emptyRules = PresetCode.Read(PresetCode.Write(plain with { Rules = new Dictionary<string, string>() })).Preset;

        Assert.NotNull(noRules);
        Assert.NotNull(emptyRules);
        Assert.Null(noRules.Rules);
        Assert.Null(noRules.ExtraWaves);
        Assert.NotNull(emptyRules.Rules);
        Assert.Empty(emptyRules.Rules);
    }

    // A code shared today must still read after any change to how codes are written.
    [Fact]
    public void A_code_from_this_version_still_reads()
    {
        const string pinned = "SLCD1-ATQAy_9uCU1pbmUKbAkzCTIJMQk0CTIJMwp2CU1vcmFsZQktMTAKdwkxCm8KcglhL2IJNDgKZQk1";
        const string text = "n\tMine\nl\t3\t2\t1\t4\t2\t3\nv\tMorale\t-10\nw\t1\no\nr\ta/b\t48\ne\t5";

        var (back, problem) = PresetCode.Read(pinned);

        Assert.Null(problem);
        Assert.NotNull(back);
        Assert.Equal("Mine", back.Name);
        Assert.Equal(new[] { 3, 2, 1, 4, 2, 3 }, back.Levels);
        Assert.Equal(-10, back.Shown["Morale"]);
        Assert.True(back.ExtraWaves);
        Assert.Equal("48", back.Rules?["a/b"]);
        Assert.Equal(text, ShareCodec.Unpack(PresetCode.Write(Mine()), PresetCode.Prefix, PresetCode.MaxCodeLength, PresetCode.MaxUnpackedBytes).Text);
    }

    // Spaces are taken out before the code is looked for, so words right after it would run into it; a full stop ends it.
    [Fact]
    public void A_code_with_words_around_it_still_reads() =>
        Assert.Equal("Mine", PresetCode.Read("try this one:\n" + PresetCode.Write(Mine()) + ". Have fun").Preset?.Name);

    [Theory]
    [InlineData("n\tMine\nl\t3\t2\t1\t4\t2\t3\nw\t1\no\nr\ta/b\t48\ne\t5")]
    [InlineData("n\tMine\nl\t3\t2\t1\t4\t2\t3\nv\tMorale\t-10\nw\t1\no\nr\ta/b\t48\ne\t6")]
    [InlineData("n\tMine\nl\t3\t2\t1\t4\t2\t3\nv\tMorale\t-10\nw\t1\no\nr\ta/b\t48")]
    [InlineData("l\t3\t2\t1\t4\t2\t3\nv\tMorale\t-10\ne\t1")]
    [InlineData("n\tMine\ne\tx")]
    [InlineData("n\t   \ne\t0")]
    public void A_code_missing_a_line_or_with_a_wrong_count_is_broken(string text)
    {
        Assert.Equal((null, CodeProblem.Broken), PresetCode.Read(Code(text)));
        Assert.Equal("codeBroken", Problem(Code(text)));
    }

    [Fact]
    public void A_code_cut_short_is_broken()
    {
        var code = PresetCode.Write(Mine());

        Assert.Equal("codeBroken", Problem(code.Substring(0, code.Length / 2)));
        Assert.Equal("codeBroken", Problem(code.Substring(0, PresetCode.Prefix.Length + 10)));
    }

    [Theory]
    [InlineData(null, "codeEmpty")]
    [InlineData("", "codeEmpty")]
    [InlineData("  \n ", "codeEmpty")]
    [InlineData("hello there", "codeNotACode")]
    [InlineData("SLCD1-", "codeNotACode")]
    [InlineData("SLMM1-ATQAy_9uCU1pbmUK", "codeModManager")]
    [InlineData("my profile: SLMM1-abc", "codeModManager")]
    [InlineData("SLCD1-A", "codeBroken")]
    [InlineData("SLCD1-AAAAAAAA", "codeBroken")]
    public void Each_problem_gives_its_words(string? pasted, string wordKey) => Assert.Equal(wordKey, Problem(pasted));

    [Fact]
    public void A_preset_code_next_to_a_mod_manager_code_still_reads() =>
        Assert.Equal("added", Problem("SLMM1-abc " + PresetCode.Write(Mine())));

    [Fact]
    public void Every_problem_has_words_in_both_languages()
    {
        foreach (var problem in new[] { CodeProblem.Empty, CodeProblem.NotACode, CodeProblem.ModManagerCode, CodeProblem.Broken, CodeProblem.TooBig })
        {
            var key = PresetCode.WordKey(problem);

            Assert.NotEqual(key, PanelTexts.Note(key, false));
            Assert.NotEqual(key, PanelTexts.Note(key, true));
        }

        Assert.Equal("That is a Mod Manager profile code. Paste it on the Mods screen.", PanelTexts.Note("codeModManager", false));
    }

    [Fact]
    public void A_code_too_long_to_paste_is_too_big() =>
        Assert.Equal("codeTooBig", Problem(PresetCode.Prefix + new string('A', PresetCode.MaxCodeLength)));

    [Fact]
    public void A_code_with_more_values_than_sliders_is_too_big()
    {
        var text = new StringBuilder("n\tMine");

        for (var i = 0; i <= Knobs.All.Count; i++) text.Append("\nv\tMorale\t1");

        text.Append("\ne\t").Append(Knobs.All.Count + 1);

        Assert.Equal((null, CodeProblem.TooBig), PresetCode.Read(Code(text.ToString())));
    }

    [Fact]
    public void A_code_with_more_rules_than_a_preset_keeps_is_too_big()
    {
        var text = new StringBuilder("n\tMine\no");

        for (var i = 0; i <= Presets.MaxRules; i++) text.Append("\nr\tid").Append(i).Append("\t1");

        text.Append("\ne\t").Append(Presets.MaxRules + 2);

        Assert.Equal((null, CodeProblem.TooBig), PresetCode.Read(Code(text.ToString())));
    }

    // A code can never hold what a saved preset could not: it is cleaned exactly like the presets file.
    [Fact]
    public void A_code_is_cleaned_like_the_presets_file()
    {
        var text = "n\t  " + new string('x', 45) + "  \nl\t9\t0\t3\tz\nv\tMorale\t500\nv\tStartingMoney\t1.33\nv\tFlying\t2\nv\tHungerSpeed\tlots\nw\tmaybe\nq\tfrom a later version\no\nr\tid\t   \nr\tok\t  7  \ne\t10";
        var item = new JsonObject
        {
            ["name"] = "  " + new string('x', 45) + "  ",
            ["levels"] = new JsonArray(9, 0, 3, 2),
            ["values"] = new JsonObject { ["Morale"] = 500.0, ["StartingMoney"] = 1.33, ["Flying"] = 2.0 },
            ["rules"] = new JsonObject { ["id"] = "   ", ["ok"] = "  7  " }
        };

        var (back, problem) = PresetCode.Read(Code(text));
        var file = Presets.Read(item);

        Assert.Null(problem);
        Assert.NotNull(back);
        Assert.NotNull(file);
        Assert.Equal(new string('x', 40), back.Name);
        Assert.Equal(new[] { 2, 2, 3, 2, 2, 2 }, back.Levels);
        Assert.Equal(new Dictionary<string, double> { ["Morale"] = 100, ["StartingMoney"] = 1.35 }, back.Shown);
        Assert.Null(back.ExtraWaves);
        Assert.Equal(new Dictionary<string, string> { ["ok"] = "7" }, back.Rules);
        Assert.Equal(file.Name, back.Name);
        Assert.Equal(file.Levels, back.Levels);
        Assert.Equal(file.Shown, back.Shown);
        Assert.Equal(file.Rules, back.Rules);
    }

    [Fact]
    public void A_pasted_preset_whose_name_is_taken_gets_the_next_number()
    {
        var code = PresetCode.Write(Mine());

        var first = PresetCode.Paste(code, NoPresets);
        var second = PresetCode.Paste(code, new[] { Mine() });
        var third = PresetCode.Paste(code, new[] { Mine("MINE"), Mine("mine 2") });

        Assert.Equal(("added", "Mine"), (first.WordKey, first.Preset?.Name));
        Assert.Equal(("added", "Mine 2"), (second.WordKey, second.Preset?.Name));
        Assert.Equal(("added", "Mine 3"), (third.WordKey, third.Preset?.Name));
    }

    [Theory]
    [InlineData("Builder", "Builder 2")]
    [InlineData("nightmare", "nightmare 2")]
    [InlineData("噩梦", "噩梦 2")]
    [InlineData("拾荒求生", "拾荒求生 2")]
    public void A_pasted_preset_never_takes_a_built_in_name(string name, string expected) =>
        Assert.Equal(expected, PresetCode.Paste(PresetCode.Write(Mine(name)), NoPresets).Preset?.Name);

    [Fact]
    public void A_long_pasted_name_stays_within_the_limit_with_its_number()
    {
        var name = new string('a', 39) + "b";
        var spaced = new string('a', 37) + " bc";

        Assert.Equal(new string('a', 38) + " 2", PresetCode.FreeName(name, new[] { Mine(name) }));
        Assert.Equal(new string('a', 37) + " 2", PresetCode.FreeName(spaced, new[] { Mine(spaced) }));

        var taken = Enumerable.Range(2, 8).Select(n => Mine(new string('a', 38) + " " + n)).Prepend(Mine(name)).Append(Mine(new string('a', 37) + " 10")).ToArray();

        Assert.Equal(new string('a', 37) + " 11", PresetCode.FreeName(name, taken));
    }

    [Fact]
    public void A_full_list_takes_no_pasted_preset()
    {
        var full = Enumerable.Range(0, Presets.MaxPresets).Select(n => Mine("Preset " + n)).ToArray();

        var pasted = PresetCode.Paste(PresetCode.Write(Mine()), full);

        Assert.Null(pasted.Preset);
        Assert.Equal("full", pasted.WordKey);
        Assert.Null(PresetCode.FreeName("Other", full));
    }

    [Fact]
    public void A_pasted_preset_keeps_its_values_under_its_new_name()
    {
        var pasted = PresetCode.Paste(PresetCode.Write(Mine()), new[] { Mine() }).Preset;

        Assert.NotNull(pasted);
        Assert.Equal(new[] { 3, 2, 1, 4, 2, 3 }, pasted.Levels);
        Assert.Equal(-10, pasted.Shown["Morale"]);
    }

    [Fact]
    public void The_page_asks_to_copy_a_preset_by_name()
    {
        var command = Assert.IsType<PageCommand.CopyCode>(PageCommand.Parse("slmod|cdiff|copy|  My | preset "));

        Assert.Equal("My | preset", command.Name);
    }

    [Fact]
    public void The_page_sends_the_pasted_text_as_it_is()
    {
        var pasted = "SLCD1-abc|def\n中文 \"quoted\"";

        var command = Assert.IsType<PageCommand.PasteCode>(PageCommand.Parse("slmod|cdiff|paste|" + System.Text.Json.JsonSerializer.Serialize(pasted)));

        Assert.Equal(pasted, command.Text);
        Assert.Equal("", Assert.IsType<PageCommand.PasteCode>(PageCommand.Parse("slmod|cdiff|paste|\"\"")).Text);
    }

    [Theory]
    [InlineData("slmod|cdiff|copy|   ")]
    [InlineData("slmod|cdiff|copy")]
    [InlineData("slmod|cdiff|paste|not json")]
    [InlineData("slmod|cdiff|paste|SLCD1-abc")]
    [InlineData("slmod|cdiff|paste|5")]
    [InlineData("slmod|cdiff|paste|null")]
    [InlineData("slmod|cdiff|paste|{\"text\":\"x\"}")]
    [InlineData("slmod|cdiff|paste|")]
    public void Bad_copy_and_paste_messages_are_unknown(string message) => Assert.IsType<PageCommand.Unknown>(PageCommand.Parse(message));

    [Fact]
    public void Page_data_carries_a_note_with_its_words_filled_in()
    {
        var english = JsonNode.Parse(PageData.Build(Tables.Distinct(), Rules.None, NoPresets, false, false, null, true, new PageNote(3, "paste", true, "added", "Mine 2")))?["note"];
        var chinese = JsonNode.Parse(PageData.Build(Tables.Distinct(), Rules.None, NoPresets, true, false, null, true, new PageNote(4, "copy", false, "copyFailed")))?["note"];

        Assert.NotNull(english);
        Assert.NotNull(chinese);
        Assert.Equal(3, english["id"]?.GetValue<int>());
        Assert.Equal("paste", english["kind"]?.GetValue<string>());
        Assert.True(english["ok"]?.GetValue<bool>());
        Assert.Equal("Added \"Mine 2\" to Yours.", english["text"]?.GetValue<string>());
        Assert.Equal("copy", chinese["kind"]?.GetValue<string>());
        Assert.False(chinese["ok"]?.GetValue<bool>());
        Assert.Equal("无法复制代码。", chinese["text"]?.GetValue<string>());
    }

    [Fact]
    public void Page_data_says_whether_share_codes_are_on_and_has_no_note_until_one_is_made()
    {
        var on = JsonNode.Parse(PageData.Build(Tables.Distinct(), Rules.None, NoPresets, false, false, null, true));
        var off = JsonNode.Parse(PageData.Build(Tables.Distinct(), Rules.None, NoPresets, false, false));

        Assert.True(on?["shareCodes"]?.GetValue<bool>());
        Assert.False(off?["shareCodes"]?.GetValue<bool>());
        Assert.Null(on?["note"]);
    }
}
