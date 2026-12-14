# Writing Bots & Agents

In **TTOptimize**, in-game entities (`IPlayer`) are strictly decoupled from decision-makers (`IAgent`). Bots live in `<GameName>.Agents` (or `TTOptimize.Core.Agents` for game-agnostic bots).

---

## 1. The `IAgent` Contract

Every agent implements `IAgent` (or subclasses `ComputerAgent` in `TTOptimize.Core.Agents`):

- **`Name`**: Display name for the player slot (e.g., `"Metalhead"`).
- **`SubjectId`**: Deterministic grouping key used by `MatchStatisticsAggregator` to aggregate `AgentStatistics` and `MatchupStatistics` across matches.
- **`DecideCommand(IGameState gameState, IReadOnlyList<GameAction> validActions)`**: Selects one of the legal `GameAction`s and returns a `GameCommand`.

### `SubjectId` Conventions
- `HumanAgent` uses `$"Human:{Name}"`.
- `RandomAgent` uses `nameof(RandomAgent)`.
- Custom bots should use a stable, versioned identifier (e.g., `"WeightedHeuristic:V1"` or `"MCTS:1000sims"`) so tuning changes are tracked separately in `agent_statistics` and `matchup_statistics`.

---

## 2. Exposing Agents via `IAgentFactory`

Games expose their supported agents by subclassing `BaseAgentFactory`:

```csharp
public sealed class MyGameAgentFactory : BaseAgentFactory
{
    public const string HEURISTIC_V1_ID = "heuristic_v1";

    protected override IEnumerable<AgentDescriptor> GameSpecificAgents =>
    [
        new AgentDescriptor(HEURISTIC_V1_ID, "My Heuristic Bot (V1)")
    ];

    protected override IAgent? CreateGameSpecificAgent(string agentTypeId, string displayName, IGameInput? input)
    {
        return agentTypeId.ToLowerInvariant() switch
        {
            HEURISTIC_V1_ID => new MyHeuristicAgent(displayName),
            _ => null
        };
    }
}
```

`BaseAgentFactory` already provides `"human"` (`HumanAgent`) and `"random"` (`RandomAgent`) out of the box.

Register your factory as a **Keyed Service** in `<GameName>.Agents/Registration.cs`:

```csharp
services.AddKeyedScoped<IAgentFactory, MyGameAgentFactory>(MyGameConstants.GameId);
```

*(Note: `GameContextFactory` resolves `IAgentFactory` with `GetRequiredKeyedService<IAgentFactory>(gameId)`, so every runnable game should register an `IAgentFactory` keyed to its `GameId`.)*
