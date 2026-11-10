using System;
using System.Collections.Generic;
using CustomizableDifficulty.Core;
using ExiledToolkit.Game;
using GameCore.HotUpdate;

namespace CustomizableDifficulty.Adapters;

/// <summary>
/// The game's 24 difficulty rows. The game's values are copied the first time the table is seen, before the mod
/// writes any, and copied again only when the game loads a new table (a new dictionary), so a row the mod wrote is never
/// taken for the game's value.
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

        if (rows == null || writes.Count == 0) return;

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
            }
        }

        if (missing > 0) _log($"{missing} difficulty values had no row in the game's table and were skipped");
    }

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

        return table;
    }

    private static int Key(int type, int level) => type * 10 + level;

    private static Il2CppSystem.Collections.Generic.Dictionary<int, Config_DifficultyParam>? Rows() => GameSingleton.Existing<ConfigManager>()?._Config_DifficultyParam_Dict;
}
