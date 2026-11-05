using System.Collections.Generic;

namespace CustomizableDifficulty.Core;

/// <summary>
/// Another mod's world rule as the new-game panel lists it. <see cref="Section"/> is the cfg section the setting
/// is in; <see cref="Kind"/> is "bool", "choice", "int" or "number"; <see cref="Global"/> is the mod's own
/// setting, as its cfg holds it.
/// </summary>
public sealed record OtherRule(string Id, string Mod, string Section, string Key, string Description, string Kind, IReadOnlyList<string> Choices, string Global, double? Min, double? Max)
{
    /// <summary>The description in the game's language: mods write English, a line break, then Chinese.</summary>
    public string Text(bool isChinese)
    {
        var lines = Description.Replace("\r", "").Split('\n', 2);
        var english = lines[0].Trim();
        var chinese = lines.Length > 1 ? lines[1].Trim() : "";

        return isChinese && chinese.Length > 0 ? chinese : english;
    }

    /// <summary>
    /// The rules with each mod's sections kept together, so the panel draws one heading per section. Sections come in
    /// the order they first appear, and rules keep their order inside a section.
    /// </summary>
    public static IReadOnlyList<OtherRule> BySection(IReadOnlyList<OtherRule> rules)
    {
        var groups = new List<List<OtherRule>>();
        var byKey = new Dictionary<(string Mod, string Section), List<OtherRule>>();

        foreach (var rule in rules)
        {
            if (!byKey.TryGetValue((rule.Mod, rule.Section), out var group))
            {
                group = new List<OtherRule>();
                byKey[(rule.Mod, rule.Section)] = group;
                groups.Add(group);
            }

            group.Add(rule);
        }

        var ordered = new List<OtherRule>(rules.Count);

        foreach (var group in groups) ordered.AddRange(group);

        return ordered;
    }
}
