using System.Collections.Generic;

namespace CustomizableDifficulty.Core;

/// <summary>The counter map of the run being started and the runs before it, as the save holds them.</summary>
public interface ISaveCounters
{
    IReadOnlyDictionary<string, int> Current();

    /// <summary>Oldest first.</summary>
    IReadOnlyList<IReadOnlyDictionary<string, int>?> History();

    void Put(IReadOnlyDictionary<string, int> entries);
}

/// <summary>What the game tells us about a world as it starts.</summary>
/// <param name="IsNewGame">The difficulty screen's levels went into this save just now, so the panel's values belong to it.</param>
public sealed record WorldFacts(bool IsTutorial, bool IsChallenge, bool IsNewGame, IReadOnlyList<int>? Levels);

/// <summary>The world now running and its own values.</summary>
public sealed record RunningWorld(IReadOnlyList<int>? Levels, Rules Rules);

/// <summary>
/// The mod's whole state: global defaults, what the new-game panel holds, and the world now running. Every method
/// returns the row writes to make; the caller makes them. The tutorial and challenges get the game's rows only.
/// </summary>
public sealed class Difficulty
{
    private Rules? _pending;

    public Difficulty(Rules global)
    {
        Global = global;
    }

    public Rules Global { get; private set; }

    public RunningWorld? World { get; private set; }

    public Rules? Pending => _pending;

    /// <summary>What the new-game panel holds; the next new world takes it.</summary>
    public void HoldForNewGame(Rules rules) => _pending = rules;

    public List<RowWrite> Start(WorldFacts facts, ISaveCounters save, Table table)
    {
        var pending = _pending;
        _pending = null;
        World = null;

        if (facts.IsTutorial || facts.IsChallenge) return Resolver.Reset(table);

        if (facts.IsNewGame && pending != null) save.Put(WorldCounters.Encode(pending));
        else if (WorldCounters.CarryForward(save.Current(), save.History()) is { } carried) save.Put(carried);

        var counters = save.Current();
        var rules = WorldCounters.IsMarked(counters) ? WorldCounters.Decode(counters) : Rules.None;
        World = new RunningWorld(facts.Levels, rules);

        return Resolver.Plan(facts.Levels, rules, Global, table, keepPrep: false);
    }

    /// <summary>New global defaults; a running world takes them at once, except Prep Time, which waits for its next restart.</summary>
    public List<RowWrite>? UseGlobal(Rules global, Table? table)
    {
        Global = global;

        return World is { } world && table != null ? Resolver.Plan(world.Levels, world.Rules, Global, table, keepPrep: true) : null;
    }

    public List<RowWrite> Close(Table table)
    {
        World = null;

        return Resolver.Reset(table);
    }

    /// <summary>Whether the running world wants the extra major horde waves; null outside a world the mod runs.</summary>
    public bool? WantedExtraWaves() => World is { } world ? Resolver.ExtraWaves(world.Levels, world.Rules, Global) : null;
}
