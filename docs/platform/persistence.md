# Persistence (`TTOptimize.Persistence`)

`TTOptimize.Persistence` implements `IMatchRepository` and `IStatisticsRepository` on top of **LiteDB v5** (`LiteDatabase`).

---

## 1. DI Registration

[Registration.cs](../../TTOptimize.Persistence/Registration.cs) (`AddTTOptimizePersistence(string databaseFilePath)`) registers:

- `LiteDatabase` as a singleton pointing to `databaseFilePath` (defaulting to `TTOptimize.Persistence/ttoptimize.db`).
- `IMatchRepository` → `LiteDbMatchRepository` (singleton).
- `IStatisticsRepository` → `LiteDbStatisticsRepository` (singleton).

---

## 2. Collections & Indexes

### `LiteDbMatchRepository`
- **Collection**: `matches` (`MatchRecord`)
- **Indexes**: `GameId`, `BatchRunId`
- **Operations**:
  - `SaveMatch(MatchRecord)` — single insert.
  - `SaveMatchesBulk(IEnumerable<MatchRecord>)` — bulk insert for batch runs.
  - `GetMatchesByGame(string gameId)` — query by game.

### `LiteDbStatisticsRepository`
- **Collections**:
  - `agent_statistics` (`AgentStatistics`, keyed by `AgentAggregationKey.ToGroupId()`)
  - `matchup_statistics` (`MatchupStatistics`, keyed by `MatchupAggregationKey.ToGroupId()`)
  - `game_statistics` (`GameStatistics`, keyed by `GameAggregationKey.ToGroupId()`)
- **Indexes**: `Key.GameId` on all three collections.
- **Operations**: `Get*` by `IAggregationKey` and `Upsert*` per statistics group.

---

## 3. Polymorphic Serialization Notes

`MatchRecord` stores `IGameConfiguration`, `List<IPlayerMetrics>`, and `IGameMetrics` polymorphically via LiteDB's `_type` discriminator, allowing each game to persist its own configuration and metric subtypes without schema migrations.
