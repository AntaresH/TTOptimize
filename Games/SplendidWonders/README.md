# Splendid Wonders

**Splendid Wonders** (`gameId`: `splendidWonders`) is the reference tabletop game module built on **TTOptimize**.

---

## 1. Module Projects

| Project | Purpose |
| :--- | :--- |
| [SplendidWonders.Common](SplendidWonders.Common/SplendidWonders.Common.csproj) | `GameState`, `Player`, `DevelopmentCard`, `Leader`, `TokenGroup`, `GameAction` subtypes, `SplendidWondersConfiguration`, `SplendidWondersPlayerMetrics`, `SplendidWondersGameMetrics`. |
| [SplendidWonders.Gameplay](SplendidWonders.Gameplay/SplendidWonders.Gameplay.csproj) | `Rules`, `StateFactory`, `ActionExplorer` (7 per-action `IActionExplorer<T>`), `StateReducer` (6 `IStateReducer<T>`), `SplendidWondersMetricsExtractor`. |
| [SplendidWonders.Agents](SplendidWonders.Agents/SplendidWonders.Agents.csproj) | `SplendidWondersAgentFactory` and `WeightedActionAgent` (`weighted_v1`). |
| [SplendidWonders.CLI](SplendidWonders.CLI/SplendidWonders.CLI.csproj) | `SplendidWondersManifest`, `MasterLayout`, `BoardBuilder`, `EventLogBuilder`, `ResultsBuilder`, `Conxel` widgets, `SplendidWondersInput`, and 10 `ITerminalWizard`s. |
| [SplendidWonders.Gameplay.Tests](SplendidWonders.Gameplay.Tests/SplendidWonders.Gameplay.Tests.csproj) | NUnit unit tests covering action explorers and state reducers. |

---

## 2. Configuration (`SplendidWondersConfiguration`)

| Property | Type | Default | Setup Param |
| :--- | :--- | :--- | :--- |
| `PlayerCount` | `int` | `2` | Yes (`2..4`) |
| `UseRandomSeed` | `bool` | `true` | Yes |
| `Seed` | `int` | `0` | Yes (`0..100000`, active when `UseRandomSeed == false`) |
| `VictoryPointsThreshold` | `int` | `15` | No (drives `VariantId => $"VP{VictoryPointsThreshold}"`) |
| `UseExtendedLeaders` | `bool` | `true` | No |

---

## 3. Available Agents (`SplendidWondersAgentFactory`)

| Index | `AgentTypeId` | Display Name | Notes |
| :---: | :--- | :--- | :--- |
| `1` | `human` | Human Player | Interactive CLI via `SplendidWondersInput` |
| `2` | `random` | Random Agent | Uniform random legal action (`RandomAgent`) |
| `3` | `weighted_v1` | Weighted Heuristic Bot (V1) | `WeightedActionAgent` |

---

## 4. Running Tests

```powershell
dotnet test Games/SplendidWonders/SplendidWonders.Gameplay.Tests/SplendidWonders.Gameplay.Tests.csproj
```
