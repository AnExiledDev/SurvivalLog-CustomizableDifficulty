using System;
using System.Collections.Generic;
using CustomizableDifficulty.Core;
using ExiledToolkit;
using ExiledToolkit.Game;
using GameCore.HotUpdate;

namespace CustomizableDifficulty.Adapters;

/// <summary>
/// The game's 24 difficulty rows of the six settings. The game's values are copied the first time the table is seen,
/// before the mod writes any, and copied again only when the game loads a new table (a new dictionary), so a row the
/// mod wrote is never taken for the game's value. Each value written is reported to Mod Manager, and one that matches
/// the game's counts as put back. Struggling Survivor's values are copied too, as the game reads them, and never
/// written (<see cref="ExtraParams"/>).
/// </summary>
internal sealed class GameRows
{
    private readonly Action<string> _log;
    private Il2CppSystem.Collections.Generic.Dictionary<int, Config_DifficultyParam>? _seen;
    private Table? _table;

    public GameRows(Action<string> log)
    {
        _log = log;
    }

    /// <summary>The game's values, or null before the game has loaded its tables.</summary>
    public Table? Table()
    {
        var rows = Rows();

        if (rows == null) return null;

        if (_table != null && _seen != null && _seen.Pointer == rows.Pointer) return _table;

        _seen = rows;
        _table = Copy(rows);

        return _table;
    }

    public void Write(IReadOnlyList<RowWrite> writes)
    {
        var rows = Rows();
        var game = Table();

        if (rows == null || game == null || writes.Count == 0) return;

        var missing = 0;

        foreach (var write in writes)
        {
            if (!rows.TryGetValue(Key(write.Type, write.Level), out var row) || row == null)
            {
                missing++;

                continue;
            }

            switch (write.Slot)
            {
                case 1: row.Value1 = write.Value; break;
                case 2: row.Value2 = write.Value; break;
                case 3: row.Value3 = write.Value; break;
                case 4: row.Value4 = write.Value; break;
                default: continue;
            }

            Report(write, game[write.Type, write.Level, write.Slot]);
        }

        if (missing > 0) _log($"{missing} difficulty values had no row in the game's table and were skipped");
    }

    private static void Report(RowWrite write, float game)
    {
        var table = nameof(Config_DifficultyParam);
        var row = Key(write.Type, write.Level);
        var field = Field(write.Slot);

        if (write.Value == game) Claims.PutBack(OwnRules.Guid, table, row, field);
        else Claims.Wrote(OwnRules.Guid, table, row, field, write.Value);
    }

    private static string Field(int slot) => slot switch
    {
        1 => nameof(Config_DifficultyParam.Value1),
        2 => nameof(Config_DifficultyParam.Value2),
        3 => nameof(Config_DifficultyParam.Value3),
        _ => nameof(Config_DifficultyParam.Value4),
    };

    private static Table Copy(Il2CppSystem.Collections.Generic.Dictionary<int, Config_DifficultyParam> rows)
    {
        var table = new Table();

        for (var type = 1; type <= Knobs.Types; type++)
        {
            // The game falls back to the standard level's row when one is missing, so the copy does too.
            rows.TryGetValue(Key(type, Knobs.StandardLevel), out var standard);

            for (var level = 1; level <= Knobs.Levels; level++)
            {
                var row = rows.TryGetValue(Key(type, level), out var found) && found != null ? found : standard;

                if (row == null) continue;

                table[type, level, 1] = row.Value1;
                table[type, level, 2] = row.Value2;
                table[type, level, 3] = row.Value3;
                table[type, level, 4] = row.Value4;
            }
        }

        CopyExtra(rows, table);

        return table;
    }

    // DifficultyExtraParams.Read gives its default at the standard level without reading a row, and when the level
    // has no row; the copy does the same.
    private static void CopyExtra(Il2CppSystem.Collections.Generic.Dictionary<int, Config_DifficultyParam> rows, Table table)
    {
        for (var type = Knobs.FirstExtraType; type <= Knobs.LastType; type++)
        {
            for (var level = 1; level <= Knobs.Levels; level++)
            {
                var row = level != Knobs.StandardLevel && rows.TryGetValue(Key(type, level), out var found) ? found : null;

                for (var slot = 1; slot <= Knobs.ExtraSlots; slot++) table[type, level, slot] = row == null ? ExtraParams.GameDefault(type, slot) : Value(row, slot);
            }
        }
    }

    private static float Value(Config_DifficultyParam row, int slot) => slot switch
    {
        1 => row.Value1,
        2 => row.Value2,
        3 => row.Value3,
        4 => row.Value4,
        5 => row.Value5,
        _ => row.Value6
    };

    private static int Key(int type, int level) => type * 10 + level;

    private static Il2CppSystem.Collections.Generic.Dictionary<int, Config_DifficultyParam>? Rows() => GameSingleton.Existing<ConfigManager>()?._Config_DifficultyParam_Dict;
}
