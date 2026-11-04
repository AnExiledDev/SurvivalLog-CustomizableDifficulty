using System.Collections.Generic;

namespace CustomizableDifficulty.Core;

/// <summary>
/// Another mod's world rule as the new-game panel lists it. <see cref="Kind"/> is "bool", "choice", "int" or
/// "number"; <see cref="Global"/> is the mod's own setting, as its cfg holds it.
/// </summary>
public sealed record OtherRule(string Id, string Mod, string Key, string Description, string Kind, IReadOnlyList<string> Choices, string Global, double? Min, double? Max)
{
    /// <summary>The description in the game's language: mods write English, a line break, then Chinese.</summary>
    public string Text(bool isChinese)
    {
        var lines = Description.Replace("\r", "").Split('\n', 2);
        var english = lines[0].Trim();
        var chinese = lines.Length > 1 ? lines[1].Trim() : "";

        return isChinese && chinese.Length > 0 ? chinese : english;
    }
}
