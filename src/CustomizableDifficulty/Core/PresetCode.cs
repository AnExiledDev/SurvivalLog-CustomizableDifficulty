using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.Json.Nodes;
using ExiledToolkit.Kit;

namespace CustomizableDifficulty.Core;

/// <summary>Why a pasted text gave no preset.</summary>
public enum CodeProblem
{
    Empty,
    NotACode,

    /// <summary>The text holds a Mod Manager profile code and no preset code.</summary>
    ModManagerCode,

    /// <summary>The code does not read, or lines are missing from it.</summary>
    Broken,

    TooBig
}

/// <summary>What pasting a code did: the preset to add to Yours, under a free name, or the words that say why not.</summary>
public sealed record Pasted(Preset? Preset, string WordKey);

/// <summary>
/// A preset as a share code a player can paste in a chat: "SLCD1-" and lines of tab-separated fields, packed by
/// Exiled's Toolkit. A code is cleaned exactly like the presets file, so a code can never hold what a saved preset
/// could not. Lines with a letter this version does not know are skipped, so a later version can add lines.
/// </summary>
public static class PresetCode
{
    public const string Prefix = "SLCD1-";
    public const int MaxCodeLength = 100_000;
    public const int MaxUnpackedBytes = 400_000;

    private const string ModManagerPrefix = "SLMM1-";

    public static string Write(Preset preset)
    {
        var lines = new List<string> { "n\t" + ShareCodec.EscapeField(preset.Name) };
        var levels = new StringBuilder("l");

        foreach (var level in preset.Levels) levels.Append('\t').Append(level.ToString(CultureInfo.InvariantCulture));

        lines.Add(levels.ToString());

        foreach (var pair in preset.Shown) lines.Add("v\t" + ShareCodec.EscapeField(pair.Key) + "\t" + pair.Value.ToString("R", CultureInfo.InvariantCulture));

        if (preset.ExtraWaves is { } waves) lines.Add(waves ? "w\t1" : "w\t0");

        if (preset.Rules != null)
        {
            lines.Add("o");

            foreach (var pair in preset.Rules) lines.Add("r\t" + ShareCodec.EscapeField(pair.Key) + "\t" + ShareCodec.EscapeField(pair.Value));
        }

        // The last line counts the lines between the first and itself, so a code cut short is refused, not read in part.
        lines.Add("e\t" + (lines.Count - 1).ToString(CultureInfo.InvariantCulture));

        return ShareCodec.Pack(Prefix, string.Join("\n", lines));
    }

    public static (Preset? Preset, CodeProblem? Problem) Read(string? pasted)
    {
        var (text, problem) = ShareCodec.Unpack(pasted, Prefix, MaxCodeLength, MaxUnpackedBytes);

        if (problem is { } found)
        {
            return found switch
            {
                ShareProblem.Empty => (null, CodeProblem.Empty),
                ShareProblem.NotACode when pasted != null && pasted.Contains(ModManagerPrefix, StringComparison.Ordinal) => (null, CodeProblem.ModManagerCode),
                ShareProblem.NotACode => (null, CodeProblem.NotACode),
                ShareProblem.TooBig => (null, CodeProblem.TooBig),
                _ => (null, CodeProblem.Broken)
            };
        }

        var lines = new List<string>((text ?? "").Split('\n'));

        while (lines.Count > 0 && lines[lines.Count - 1].Length == 0) lines.RemoveAt(lines.Count - 1);

        if (lines.Count < 2) return (null, CodeProblem.Broken);

        var first = lines[0].Split('\t');
        var last = lines[lines.Count - 1].Split('\t');

        if (first.Length != 2 || first[0] != "n") return (null, CodeProblem.Broken);

        if (last.Length != 2 || last[0] != "e" || !int.TryParse(last[1], NumberStyles.None, CultureInfo.InvariantCulture, out var count) || count != lines.Count - 2) return (null, CodeProblem.Broken);

        var item = new JsonObject { ["name"] = ShareCodec.UnescapeField(first[1]) };
        var values = new JsonObject();
        JsonObject? rules = null;
        var valueLines = 0;
        var ruleLines = 0;

        item["values"] = values;

        for (var i = 1; i < lines.Count - 1; i++)
        {
            var parts = lines[i].Split('\t');

            switch (parts[0])
            {
                case "l":
                    var levels = new JsonArray();

                    for (var p = 1; p < parts.Length; p++) levels.Add(int.TryParse(parts[p], NumberStyles.Integer, CultureInfo.InvariantCulture, out var level) ? level : Knobs.StandardLevel);

                    item["levels"] = levels;
                    break;
                case "v":
                    if (++valueLines > Knobs.All.Count) return (null, CodeProblem.TooBig);

                    if (parts.Length == 3 && double.TryParse(parts[2], NumberStyles.Float, CultureInfo.InvariantCulture, out var value) && double.IsFinite(value)) values[ShareCodec.UnescapeField(parts[1])] = value;

                    break;
                case "w":
                    if (parts.Length == 2 && parts[1] is "0" or "1") item["extraWaves"] = parts[1] == "1";

                    break;
                case "o":
                    rules ??= new JsonObject();
                    break;
                case "r":
                    if (++ruleLines > Presets.MaxRules) return (null, CodeProblem.TooBig);

                    if (parts.Length == 3 && rules != null) rules[ShareCodec.UnescapeField(parts[1])] = ShareCodec.UnescapeField(parts[2]);

                    break;
            }
        }

        if (rules != null) item["rules"] = rules;

        return Presets.Read(item) is { } preset ? (preset, null) : (null, CodeProblem.Broken);
    }

    /// <summary>The note in <see cref="PanelTexts.Notes"/> for a problem.</summary>
    public static string WordKey(CodeProblem problem) => problem switch
    {
        CodeProblem.Empty => "codeEmpty",
        CodeProblem.NotACode => "codeNotACode",
        CodeProblem.ModManagerCode => "codeModManager",
        CodeProblem.TooBig => "codeTooBig",
        _ => "codeBroken"
    };

    /// <summary>A pasted code as a preset to add to <paramref name="yours"/>, under a free name, or why it can't be added.</summary>
    public static Pasted Paste(string? pasted, IReadOnlyList<Preset> yours)
    {
        var (preset, problem) = Read(pasted);

        if (preset == null) return new Pasted(null, WordKey(problem ?? CodeProblem.Broken));

        return FreeName(preset.Name, yours) is { } name ? new Pasted(preset with { Name = name }, "added") : new Pasted(null, "full");
    }

    /// <summary>
    /// The name a pasted preset is added under: its own, or with " 2", " 3" and so on when one of the player's presets
    /// or a built-in one has it (any case), cut so the whole name stays within the limit. Null when the list is full.
    /// </summary>
    public static string? FreeName(string name, IReadOnlyList<Preset> yours)
    {
        if (yours.Count >= Presets.MaxPresets) return null;

        if (!IsTaken(name, yours)) return name;

        for (var number = 2; ; number++)
        {
            var suffix = " " + number.ToString(CultureInfo.InvariantCulture);
            var stem = name.Length + suffix.Length > Presets.MaxNameLength ? name.Substring(0, Presets.MaxNameLength - suffix.Length).TrimEnd() : name;
            var candidate = stem + suffix;

            if (!IsTaken(candidate, yours)) return candidate;
        }
    }

    private static bool IsTaken(string name, IReadOnlyList<Preset> yours)
    {
        if (BuiltInPresets.IsBuiltInName(name)) return true;

        foreach (var preset in yours)
        {
            if (string.Equals(preset.Name, name, StringComparison.OrdinalIgnoreCase)) return true;
        }

        return false;
    }
}
