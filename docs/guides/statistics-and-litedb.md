# Statistics & Inspecting LiteDB

**TTOptimize** persists both raw per-match records and pre-aggregated statistical projections in LiteDB v5 (`TTOptimize.Persistence/ttoptimize.db`).

---

## 1. Collections in `ttoptimize.db`

| Collection | Record Type | Purpose |
| :--- | :--- | :--- |
| `matches` | `MatchRecord` | Raw match outcome: `GameId`, `BatchRunId`, `GameOverReason`, polymorphic `IGameConfiguration`, `List<IPlayerMetrics>`, `IGameMetrics`. |
| `agent_statistics` | `AgentStatistics` | Per-`SubjectId` metrics (`VictoryPoints`, `TurnCount`, `ActionRatios`, `CustomMetrics`) using `RunningMetric` (Welford online mean/variance/min/max). |
| `matchup_statistics` | `MatchupStatistics` | Pairwise head-to-head encounters, wins, and ties between distinct `SubjectId`s. |
| `game_statistics` | `GameStatistics` | Match-level aggregates (`TotalMatches`, `TotalTurns`, `MarginOfVictory`, `VictoryPointVariance`, `EntityFrequencies`). |

---

## 2. Custom Metrics via Attributes

- **`[TrackMetric("DisplayName")]`**: Place on numeric properties of a `BasePlayerMetrics` subclass. `MatchStatisticsAggregator` discovers them via reflection and tracks them into `AgentStatistics.CustomMetrics`.
- **`[TrackEntityFrequencies("CategoryName")]`**: Place on `IEnumerable<string>` properties of `IPlayerMetrics` to count entity occurrences into `GameStatistics.EntityFrequencies`.

---

## 3. Inspecting `ttoptimize.db`

1. Stop any running `TTOptimize.ConsoleHost` process (LiteDB uses file-level locking).
2. Open `TTOptimize.Persistence/ttoptimize.db` with **LiteDB.Studio** or **Verdure LiteDB Studio**.
3. Example queries in LiteDB Studio:

```sql
-- Check top-level match count for Splendid Wonders
SELECT COUNT(*) FROM matches WHERE GameId = "splendidWonders";

-- Inspect aggregated agent performance
SELECT _id, SampleCount, VictoryPoints.Mean, TurnCount.Mean FROM agent_statistics;

-- Inspect head-to-head win counts
SELECT _id, Encounters, SubjectAWins, SubjectBWins, Ties FROM matchup_statistics;
```
