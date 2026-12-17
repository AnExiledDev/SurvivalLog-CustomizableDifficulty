using System.Collections.Generic;

namespace CustomizableDifficulty.Core;

/// <summary>The counter map of the run being started and the runs before it, as the save holds them.</summary>
public interface ISaveCounters
{
    IReadOnlyDictionary<string, int> Current();

    /// <summary>Oldest first.</summary>
    IReadOnlyList<IReadOnlyDictionary<string, int>?> History();

    void Put(IReadOnlyDictionary<string, int> entries);

    void Remove(string key);
}

/// <summary>What the game tells us about a world as it starts.</summary>
/// <param name="IsNewGame">The difficulty screen's levels went into this save just now, so the panel's values belong to it.</param>
public sealed record WorldFacts(bool IsTutorial, bool IsChallenge, bool IsNewGame, IReadOnlyList<int>? Levels);

/// <summary>The world now running, its own values, and the values it sets for other mods' world rules (stored numbers by rule id).</summary>
public sealed record RunningWorld(IReadOnlyList<int>? Levels, Rules Rules, IReadOnlyDictionary<string, int> Others);

/// <summary>
/// The mod's whole state: global defaults, what the new-game panel holds, and the world now running. Every method
/// returns the row writes to make; the caller makes them. The tutorial and challenges get the game's rows only.
/// </summary>
public sealed class Difficulty
{
    private static readonly IReadOnlyDictionary<string, int> NoOthers = new Dictionary<string, int>();

    private Rules? _pending;
    private IReadOnlyDictionary<string, int> _pendingOthers = NoOthers;
    // The Prep Time row the running world started with, one value per slot.
    private readonly float[] _startPrep = new float[Knobs.Slots];

    public Difficulty(Rules global)
    {
        Global = global;
    }

    public Rules Global { get; private set; }

    public RunningWorld? World { get; private set; }

    public Rules? Pending => _pending;

    /// <summary>What the new-game panel holds; the next new world takes it, with the values it sets for other mods' rules.</summary>
    public void HoldForNewGame(Rules rules, IReadOnlyDictionary<string, int>? others = null)
    {
        _pending = rules;
        _pendingOthers = others ?? NoOthers;
    }

    public List<RowWrite> Start(WorldFacts facts, ISaveCounters save, Table table)
    {
        var pending = _pending;
        var pendingOthers = _pendingOthers;
        _pending = null;
        _pendingOthers = NoOthers;
        World = null;

        if (facts.IsTutorial || facts.IsChallenge) return Resolver.Reset(table);

        if (facts.IsNewGame && pending != null) save.Put(WorldCounters.Encode(pending, pendingOthers));
        else if (WorldCounters.CarryForward(save.Current(), save.History()) is { } carried) save.Put(carried);

        var counters = save.Current();
        var marked = WorldCounters.IsMarked(counters);
        var rules = marked ? WorldCounters.Decode(counters) : Rules.None;
        World = new RunningWorld(facts.Levels, rules, marked ? WorldCounters.Others(counters) : NoOthers);

        var writes = Resolver.Plan(facts.Levels, rules, Global, table, keepPrep: false);
        var prepLevel = Knobs.LevelOf(facts.Levels, Knobs.PrepType);

        foreach (var write in writes)
        {
            if (write.Type == Knobs.PrepType && write.Level == prepLevel) _startPrep[write.Slot - 1] = write.Value;
        }

        return writes;
    }

    /// <summary>
    /// New levels for the running world, picked while it plays. The game reads the levels from the save each time it
    /// needs one, so the caller writes them there; this returns the rows to match. Prep Time keeps what the world
    /// started with: its row at the new level gets the values the countdown started on, so the countdown ends where it
    /// was going to, and the new level counts from the next restart. Null when there is no world, the world has no
    /// levels (pure endless), or the levels are not six levels from 1 to 4 or are the same as now. Whatever the world
    /// keeps after the six (Time Flow) stays as it is.
    /// </summary>
    public List<RowWrite>? ChangeLevels(IReadOnlyList<int> levels, Table table)
    {
        if (World is not { } world || Knobs.Own(world.Levels) is not { } before) return null;

        if (levels.Count != Knobs.Types) return null;

        var same = true;

        for (var i = 0; i < Knobs.Types; i++)
        {
            if (levels[i] is < 1 or > Knobs.Levels) return null;

            if (levels[i] != before[i]) same = false;
        }

        if (same) return null;

        var kept = new List<int>(levels);

        for (var i = Knobs.Types; i < world.Levels!.Count; i++) kept.Add(world.Levels[i]);

        World = world with { Levels = kept };

        var writes = Resolver.Plan(World.Levels, World.Rules, Global, table, keepPrep: true);
        var prepLevel = Knobs.LevelOf(World.Levels, Knobs.PrepType);

        for (var level = 1; level <= Knobs.Levels; level++)
        {
            for (var slot = 1; slot <= Knobs.Slots; slot++)
            {
                writes.Add(new RowWrite(Knobs.PrepType, level, slot, level == prepLevel ? _startPrep[slot - 1] : table[Knobs.PrepType, level, slot]));
            }
        }

        return writes;
    }

    /// <summary>New global defaults; a running world takes them at once, except Prep Time, which waits for its next restart.</summary>
    public List<RowWrite>? UseGlobal(Rules global, Table? table)
    {
        Global = global;

        return World is { } world && table != null ? Resolver.Plan(world.Levels, world.Rules, Global, table, keepPrep: true) : null;
    }

    /// <summary>
    /// A world started that the mod cannot run (the game's table was not loaded): nothing of the last world is kept,
    /// and values held for a new game are used up the same way Start would use them.
    /// </summary>
    public void Leave()
    {
        _pending = null;
        _pendingOthers = NoOthers;
        World = null;
    }

    public List<RowWrite> Close(Table table)
    {
        World = null;

        return Resolver.Reset(table);
    }

    /// <summary>Whether the running world wants the extra major horde waves; null outside a world the mod runs.</summary>
    public bool? WantedExtraWaves() => World is { } world ? Resolver.ExtraWaves(world.Levels, world.Rules, Global) : null;

    /// <summary>Struggling Survivor's values as the running world sets them (<see cref="ExtraParams.Overrides"/>).</summary>
    public float[]? ExtraOverrides() => ExtraParams.Overrides(World, Global);

    /// <summary>Prep Time as the running world sets it (seconds), or null when it follows global or the level.</summary>
    public double? WorldPrep() => World?.Rules.Get(Knobs.Prep);

    /// <summary>Every world rule value the running world sets, its own and other mods', by rule id; null outside a world.</summary>
    public Dictionary<string, int>? WorldRuleValues()
    {
        if (World is not { } world) return null;

        var values = OwnRules.Encode(world.Rules);

        foreach (var pair in world.Others) values[pair.Key] = pair.Value;

        return values;
    }

    /// <summary>
    /// A world rule was set (the stored number) or cleared (null) while the world plays, through the Mod Manager or
    /// another mod. The save keeps it. A change to one of this mod's own values also changes the rows, which are
    /// returned (Prep Time waits for the next restart, as a global change does); null when no row changes.
    /// </summary>
    public List<RowWrite>? ChangeWorldRule(string id, int? stored, ISaveCounters save, Table? table)
    {
        if (World is not { } world) return null;

        save.Put(new Dictionary<string, int> { [WorldCounters.MarkKey] = 1 });

        if (OwnRules.KnobOf(id) is { } knob)
        {
            var rules = world.Rules.With(knob, stored is { } number ? number / OwnRules.Scale : null);
            var key = WorldCounters.KeyOf(knob);

            if (rules.Get(knob) is { } raw) save.Put(new Dictionary<string, int> { [key] = WorldCounters.Store(raw) });
            else save.Remove(key);

            World = world with { Rules = rules };
        }
        else if (OwnRules.IsWaves(id))
        {
            var waves = OwnRules.WavesOf(stored);
            var rules = world.Rules.WithWaves(waves);

            if (waves is { } flag) save.Put(new Dictionary<string, int> { [WorldCounters.WavesKey] = flag ? 1 : 0 });
            else save.Remove(WorldCounters.WavesKey);

            World = world with { Rules = rules };
        }
        else
        {
            var others = new Dictionary<string, int>(world.Others);
            var key = WorldCounters.RulePrefix + id;

            if (stored is { } number)
            {
                others[id] = number;
                save.Put(new Dictionary<string, int> { [key] = number });
            }
            else
            {
                others.Remove(id);
                save.Remove(key);
            }

            World = world with { Others = others };

            return null;
        }

        return table != null ? Resolver.Plan(World.Levels, World.Rules, Global, table, keepPrep: true) : null;
    }
}

/// <summary>
/// This mod's own values as world rules: its Global cfg entries carry the world-rule tag, so the Mod Manager shows and
/// edits them per world. Ids are the plugin GUID, the section and the key, joined by "|". A value is stored as the
/// shown number times 1000; extra waves is its place in the Default, On, Off list.
/// </summary>
public static class OwnRules
{
    public const string Guid = "com.dev.survivallog.customizabledifficulty";
    public const string Section = "Global";
    public const string WavesKey = "ExtraMajorHordeWaves";
    public const double Scale = 1000;

    public static string IdOf(string key) => Guid + "|" + Section + "|" + key;

    /// <summary>
    /// One of the values in the mod's Global section, which the panel shows as its own sliders. The mod's other world
    /// rules (the Endless section) are kept and shown like another mod's.
    /// </summary>
    public static bool IsGlobal(string id) => id.StartsWith(IdOf(""), System.StringComparison.Ordinal);

    public static Knob? KnobOf(string id) => IsGlobal(id) ? Knobs.Find(id.Substring(IdOf("").Length)) : null;

    public static bool IsWaves(string id) => id == IdOf(WavesKey);

    /// <summary>Default (0), and anything not in the list, follows global.</summary>
    public static bool? WavesOf(int? stored) => stored switch
    {
        1 => true,
        2 => false,
        _ => null
    };

    public static Dictionary<string, int> Encode(Rules rules)
    {
        var values = new Dictionary<string, int>();

        foreach (var knob in Knobs.All)
        {
            if (rules.Get(knob) is { } raw) values[IdOf(knob.Key)] = (int)System.Math.Round(knob.ToShown(raw) * Scale);
        }

        if (rules.ExtraWaves is { } waves) values[IdOf(WavesKey)] = waves ? 1 : 2;

        return values;
    }
}
