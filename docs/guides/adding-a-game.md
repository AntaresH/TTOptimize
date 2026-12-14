# Adding a New Game

This guide walks through integrating a new tabletop game into **TTOptimize** without modifying `TTOptimize.Core` or `TTOptimize.Engine`.

---

## 1. Project Layout

Create a folder under `Games/<GameName>/` following the `SplendidWonders` convention:

```text
Games/<GameName>/
├── <GameName>.Common/           # Models, actions, configuration, metrics types (refs TTOptimize.Core)
├── <GameName>.Gameplay/         # Rules, action explorers, reducers, metrics extractor (refs Core, Common)
├── <GameName>.Agents/           # Optional: game-specific bots & IAgentFactory (refs Core, Common)
├── <GameName>.CLI/              # Optional: Conxel views & input wizards (refs Core, ConsoleUI, Common)
└── <GameName>.Gameplay.Tests/   # Unit tests for rules, explorers, and reducers
```

---

## 2. Define the Domain & Configuration (`<GameName>.Common`)

1. **Game Key Constant**: Define a unique `gameId` string (e.g., `"myGame"`).
2. **State & Players**:
   - Implement `IGameState` (immutable `record class` recommended) with `Start()`, `Players`, `ActivePlayer`, `GameProgression`, and `GameOverReason`.
   - Implement `IPlayer` with `Seat` (`1..N`) and `Name`.
3. **Actions**: Subclass `GameAction` for each legal move in the game.
4. **Configuration**: Implement `IGameConfiguration` (`PlayerCount`, `PlayerNames`, `VariantId`).
   - Decorate configurable properties with `[GameConfigParam("Label", min, max)]` and optional `[DependsOn(nameof(OtherProp), expectedValue)]` so `SetupService` in `TTOptimize.ConsoleHost` can prompt or bind them automatically.
5. **Metrics (Optional)**: Subclass `BasePlayerMetrics` and `BaseGameMetrics` with game-specific fields. Use `[TrackMetric("DisplayName")]` on numeric player properties to auto-aggregate them in `AgentStatistics.CustomMetrics`.

---

## 3. Implement Rules & State Transitions (`<GameName>.Gameplay`)

1. **`IGameStateFactory`**: Create the initial `IGameState` from `IGameConfiguration`.
2. **`IActionExplorer` & `IStateReducer`**: Enumerate legal `GameAction`s for a state and apply pure transitions `(state, action) -> newState`.
3. **`IGameRules`**: Wire `Explore`, `Validate`, `Reduce`, and `GetFinalStandings` (returning `IReadOnlyList<IPlayerResult>`).
4. **`IGameManifest`**: Provide `GameId`, `DisplayName`, `Description`, and `ConfigurationType`.
   - Keeping `IGameManifest` in `Common` or `Gameplay` allows headless batch runs without referencing `<GameName>.CLI`.
5. **`IMatchMetricsExtractor` (Optional)**: Populate `KnownActionTypes` and extract custom `IPlayerMetrics` / `IGameMetrics`.
6. **DI Registration (`Registration.cs`)**: Register all services as **Keyed Services** using your `gameId`:

```csharp
public static IServiceCollection AddMyGameGameplay(this IServiceCollection services)
{
    services.AddSingleton<IGameManifest, MyGameManifest>();
    services.AddKeyedScoped<IGameStateFactory, MyGameStateFactory>(MyGameConstants.GameId);
    services.AddKeyedScoped<IGameRules, MyGameRules>(MyGameConstants.GameId);
    services.AddKeyedScoped<IMatchMetricsExtractor, MyGameMetricsExtractor>(MyGameConstants.GameId);
    return services;
}
```

---

## 4. Add Bots or Interactive CLI (Optional)

- **Agents (`<GameName>.Agents`)**: Subclass `BaseAgentFactory` and register `IAgentFactory` as a keyed service (`AddKeyedScoped<IAgentFactory, MyGameAgentFactory>(gameId)`). See [Writing Bots](writing-bots.md).
- **Console UI (`<GameName>.CLI`)**:
  - Implement `IConxelMasterLayout` and `IConxelPaneBuilder<T>` for `BoardRenderData`, `EventLogRenderData`, `ResultsRenderData`, and `CommandRenderData`.
  - Implement `IGameInput` and `ITerminalWizard` (from `TTOptimize.ConsoleUI.Input`).
  - Optionally implement `IGameConsoleBranding` (`AsciiLogo`) for the interactive title banner.
  - Register `IGameInput`, `IConxelMasterLayout`, and `IConxelPaneBuilder<T>` as **keyed** services under `gameId`.

---

## 5. Wire in `TTOptimize.ConsoleHost`

In [Program.cs](../../TTOptimize.ConsoleHost/Program.cs), add references to your new projects and register them in `RegisterServices`:

```csharp
services.AddMyGameGameplay();
services.AddMyGameAgents(); // or register BaseAgentFactory keyed to your gameId
services.AddMyGameCLI();
services.AddConxelViewForGame(MyGameConstants.GameId);
```
