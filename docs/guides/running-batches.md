# Running Interactive & Batch Simulations

`TTOptimize.ConsoleHost` uses standard .NET layered `IConfiguration` to run single interactive matches, mixed human-vs-bot matches, or headless high-throughput batches.

---

## 1. Configuration Precedence

Sources are loaded in [Program.cs](../../TTOptimize.ConsoleHost/Program.cs) in this order (later sources override earlier ones):

1. `TTOptimize.ConsoleHost/appsettings.json` — default persistence path and interactive flags.
2. Environment variables (e.g., `TTOptimize.ConsoleHost/Properties/launchSettings.json` profiles using `Simulation__` prefix).
3. Command-line arguments (`--Simulation:Key value`).

---

## 2. Configuration Keys

### `Persistence` Section
| Key | Default (`appsettings.json`) | Description |
| :--- | :--- | :--- |
| `Persistence:DatabaseDirectory` | `..\..\..\..\TTOptimize.Persistence` | Directory for the LiteDB file, relative to `AppContext.BaseDirectory`. |
| `Persistence:DatabaseFileName` | `ttoptimize.db` | LiteDB database filename. |

### `Simulation` Section
| Key | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `Simulation:SetupInteractive` | `bool` | `true` | Prompts for game, rules, and player slots in console when `true`. |
| `Simulation:GameInteractive` | `bool` | `true` | Enables `IGameView` / `IGameInput`; set `false` for headless runs. |
| `Simulation:BatchRuns` | `int` | `1` | Values `> 1` call `GameSessionManager.RunBatch(...)`. |
| `Simulation:GameId` | `string` | `null` | Game identifier (e.g., `splendidWonders`). |
| `Simulation:PlayerCount` | `int` | `null` | Number of participants. |
| `Simulation:UseRandomSeed` | `bool` | `null` | Uses a random seed when `true`, or `Simulation:Seed` when `false`. |
| `Simulation:Player{1..4}Type` | `int` | `null` | 1-based index into `IAgentFactory.SupportedAgents` (e.g., `1` = Human, `2` = Random, `3` = Game-specific bot). |
| `Simulation:Player{1..4}Name` | `string` | `null` | Display name for seat `1..4`. |

---

## 3. Example Commands

**Headless 1,000-match batch run:**
```powershell
dotnet run --project TTOptimize.ConsoleHost -- --Simulation:SetupInteractive false --Simulation:GameInteractive false --Simulation:GameId splendidWonders --Simulation:PlayerCount 4 --Simulation:BatchRuns 1000 --Simulation:UseRandomSeed true --Simulation:Player1Type 2 --Simulation:Player2Type 2 --Simulation:Player3Type 2 --Simulation:Player4Type 2
```

**Using a Visual Studio / `launchSettings.json` profile:**
```powershell
dotnet run --project TTOptimize.ConsoleHost --launch-profile "SplendidWonders 4Randx1000"
```
