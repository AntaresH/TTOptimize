# Console UI Framework (`TTOptimize.ConsoleUI`)

`TTOptimize.ConsoleUI` provides a cell-buffered console rendering engine (**Conxel**) and a multi-step command wizard framework for interactive terminal play.

---

## 1. Rendering Architecture (`TTOptimize.ConsoleUI.View`)

- **`Conxel` / `ConxelCanvas` / `ConxelPane`**: 2D character + `RgbColor` foreground/background cell buffers positioned by `PaneId` (`Board`, `Events`, `Commands`, `Results`).
- **`IConxelMasterLayout`**: Defines pane geometry (`CreatePanes()`). Each game implements this and registers it keyed by `gameId`.
- **`IConxelPaneBuilder<TData>`**: Converts render payloads (`BoardRenderData`, `EventLogRenderData`, `ResultsRenderData`, `CommandRenderData`) into a `ConxelCanvas`.
- **`ConxelCompiler`**: Compiles/diff-renders `ConxelPane`s to the terminal console.
- **`ConxelView`**: Implements `IGameView`, owns the pane dictionary from `IConxelMasterLayout`, subscribes to `ICommandTerminal.OutputChanged` to refresh `PaneId.Commands`, and unsubscribes on `Dispose()`.
- **`IGameConsoleBranding`**: Optional interface for games that supply an `AsciiLogo` banner during interactive setup.

---

## 2. Input & Wizard Architecture (`TTOptimize.ConsoleUI.Input`)

- **`ICommandTerminal` / `ConxelTerminal`**: Buffered command-pane writer with checkpointed zones (`BeginZone`, `ResetZone`, `EndZone`, `Flush`) that emits `OutputChanged(CommandRenderData)`.
- **`ITerminalWizard`**: Contract for interactive command handlers (`CommandKey`, `Description`, `CanExecute`, `RunConsoleDialog`).
- **`BaseTerminalWizard`**: Base class providing `PromptForParameter()` and `ReadLineOrEscape()` (handling `Escape` via `ConsoleUserBackException` and `X` via `ConsoleUserAbortException`).
- **`BasePresentationWizard`**: Marker base class for read-only/presentation wizards.

---

## 3. DI Registration

[Registration.cs](../../TTOptimize.ConsoleUI/Registration.cs) exposes:
- `AddTTOptimizeConsoleUI()`: Registers `ConxelCompiler` (singleton) and `ICommandTerminal` → `ConxelTerminal` (scoped).
- `AddConxelViewForGame(string gameKey)`: Registers `IGameView` → `ConxelView` keyed by `gameKey`, resolving the game's keyed `IConxelMasterLayout` and `IConxelPaneBuilder<T>` services.
