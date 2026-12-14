# ADR 0001: Keyed DI Services per Game

- **Status**: Accepted
- **Context**: **TTOptimize** hosts multiple game modules inside a single .NET process (`TTOptimize.ConsoleHost`), while `TTOptimize.Engine` must remain completely decoupled from concrete game implementations and avoid using a raw Service Locator inside business logic.

## Decision

1. Each game registers its concrete implementations of `IGameStateFactory`, `IGameRules`, `IAgentFactory`, `IMatchMetricsExtractor`, `IGameInput`, `IConxelMasterLayout`, and `IConxelPaneBuilder<T>` as **Keyed Services** using the game's unique `gameId` string (e.g., `"splendidWonders"`).
2. `GameContextFactory` (`IGameContextFactory`) is the sole boundary that creates an `IServiceScope` per match and resolves those keyed services into a `GameContext` `IDisposable` record.
3. In headless mode (`IsGameInteractive == false`), `GameContextFactory` skips resolving `IGameView` and `IGameInput` and sets them to `null`.

## Consequences

- **Positive**: Adding a new game requires zero changes to `TTOptimize.Engine`; headless batch runs allocate no UI objects; scoped resources (`ConxelView`, `ConxelTerminal`) are disposed automatically at the end of each match.
- **Trade-off**: Any service not keyed by `gameId` (such as `IEnumerable<ITerminalWizard>`) is shared across all registered games unless explicitly keyed or scoped per game.
