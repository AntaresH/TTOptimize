# Simulation Engine Lifecycle (`TTOptimize.Engine`)

`TTOptimize.Engine` orchestrates single matches, high-throughput batches, DI scoping, metrics collection, and statistics aggregation.

---

## 1. Per-Match DI Scoping (`IGameContextFactory` & `GameContext`)

`GameContextFactory` resolves game-specific **Keyed Services** inside a fresh `IServiceScope` per match:

- Required keyed services: `IGameStateFactory`, `IGameRules`, `IAgentFactory`.
- Optional keyed service: `IMatchMetricsExtractor`.
- Interactive-only keyed services: `IGameView`, `IGameInput` (resolved only when `ISettingsService.IsGameInteractive == true`; otherwise `null`).

`GameContext` implements `IDisposable`, disposing the `IServiceScope` (and any scoped UI resources such as `ConxelView`) when the match finishes.

---

## 2. Execution Flow

```text
GameSessionManager.RunSingleMatch / RunBatch
  └─▶ ExecuteMatch (per match)
        ├─▶ GameContextFactory.CreateContext(gameId)
        ├─▶ CreateAgents(slotConfigs, context.AgentFactory, context.Input)
        ├─▶ context.StateFactory.Create(configuration)
        ├─▶ GameSession.Execute()
        │     └─▶ GameOrchestrator.Run()
        │           ├─▶ _rules.Explore(currentState)
        │           ├─▶ activeAgent.DecideCommand(...)
        │           ├─▶ _rules.Validate(command.Action)
        │           └─▶ _rules.Reduce(currentState, command.Action)
        ├─▶ MatchMetricsCollector.Collect(...) ──▶ MatchRecord
        └─▶ Dispose GameContext
  ├─▶ IMatchRepository.SaveMatch / SaveMatchesBulk
  └─▶ MatchStatisticsAggregator.ProcessMatches(...)
```

---

## 3. Key Components

- **`GameOrchestrator`**: Pure state-machine loop raising `TurnStarted`, `ValidationFailed`, and `ActionExecuted` events.
- **`GameSession`**: Subscribes to orchestrator events, refreshes `IGameView` when `activeAgent is HumanAgent`, forwards validation errors to `IGameInput`, records `ActionLogEntry` history, and measures elapsed wall-clock time (`SessionResult`).
- **`MatchMetricsCollector`**: Produces `BasePlayerMetrics` (rank, winner flag, VP, turn count, action counts/ratios) and `BaseGameMetrics`, then delegates to `IMatchMetricsExtractor` if present.
- **`MatchStatisticsAggregator`**: Updates `AgentStatistics`, `MatchupStatistics`, and `GameStatistics` in memory for the batch and upserts them via `IStatisticsRepository`.
