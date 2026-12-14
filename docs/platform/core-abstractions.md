# Core Abstractions (`TTOptimize.Core`)

`TTOptimize.Core` defines the game-, UI-, and persistence-agnostic contracts that all platform and game modules build against.

---

## 1. Game Abstractions (`TTOptimize.Core.GameAbstractions`)

| Type | Role |
| :--- | :--- |
| `IGameState` | Snapshot of a match (`Start()`, `Players`, `ActivePlayer`, `GameProgression`, `GameOverReason`). |
| `IPlayer` | In-game participant identified by starting `Seat` (`1..N`) and `Name`. |
| `IGameConfiguration` | Match configuration (`PlayerCount`, `PlayerNames`, `VariantId`). |
| `IGameStateFactory` | Creates the initial `IGameState` from an `IGameConfiguration`. |
| `IActionExplorer` | Enumerates legal `GameAction`s from an `IGameState`. |
| `IStateReducer` | Applies a `GameAction` to an `IGameState`, producing the next `IGameState`. |
| `IGameRules` | Facade combining `Explore`, `Validate`, `Reduce`, and `GetFinalStandings`. |
| `IPlayerResult` | Final standing (`Player`, `Rank`, `Points`, `Tiebreaker`). |
| `GameAction` & `ActionLogEntry` | Base action type and turn history record (`TurnNumber`, `Action`, `Player`). |

---

## 2. Agent Abstractions (`TTOptimize.Core.Agents`)

- **`IAgent`**: External decision-maker exposing `Name`, `SubjectId`, and `DecideCommand(IGameState, IReadOnlyList<GameAction>)`.
- **`HumanAgent`**: Delegates command decisions to `IGameInput.ReadCommand(...)`; uses `SubjectId => $"Human:{Name}"`.
- **`ComputerAgent` / `RandomAgent`**: Base class for automated bots and built-in uniform random baseline (`SubjectId => nameof(RandomAgent)`).
- **`IAgentFactory` / `BaseAgentFactory`**: Advertises `SupportedAgents` (`AgentDescriptor`) and instantiates agents from `AgentTypeId`, `displayName`, and optional `IGameInput`.
- **`PlayerSlotConfig`**: Binds a `Seat`, `DisplayName`, and `AgentTypeId` during session setup.

---

## 3. Setup, View, Input & Statistics Ports

- **Setup (`TTOptimize.Core.Setup`)**:
  - `IGameManifest`: Game metadata (`GameId`, `DisplayName`, `Description`, `ConfigurationType`).
  - `GameConfigParamAttribute` & `DependsOnAttribute`: Declarative metadata for interactive/CLI setup.
- **View & Input (`ViewAbstractions`, `InputAbstractions`)**:
  - `IGameView`: `InitializeScreen()`, `RefreshBoard(BoardRenderData)`, `RefreshEvents(EventLogRenderData)`, `ShowResults(ResultsRenderData)`.
  - `IGameInput`: `ValidationFailed(string)`, `ReadCommand(IGameState, IEnumerable<GameAction>)`.
  - `ApplicationCommand`, `GameCommand`, `PresentationCommand`.
- **Statistics (`TTOptimize.Core.Statistics`)**:
  - `MatchRecord`, `IPlayerMetrics` (`BasePlayerMetrics`), `IGameMetrics` (`BaseGameMetrics`), `IMatchMetricsExtractor`.
  - `IMatchRepository`, `IStatisticsRepository`.
  - `IAggregationKey` (`AgentAggregationKey`, `MatchupAggregationKey`, `GameAggregationKey`), `StatisticsGroup<TKey>`, `AgentStatistics`, `MatchupStatistics`, `GameStatistics`, `RunningMetric`.
