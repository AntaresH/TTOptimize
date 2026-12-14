# ADR 0002: LiteDB Document Storage & Polymorphic Metrics

- **Status**: Accepted
- **Context**: Each game defines its own configuration (`IGameConfiguration`), player metrics (`BasePlayerMetrics` subtypes), and match-level metrics (`BaseGameMetrics` subtypes). Batch simulations (100–10,000+ matches) need fast bulk writes and incremental statistical summaries without per-game SQL schema migrations.

## Decision

1. Use **LiteDB v5** (embedded document store) via `IMatchRepository` and `IStatisticsRepository`.
2. Store `MatchRecord` documents in the `matches` collection with polymorphic `IGameConfiguration`, `List<IPlayerMetrics>`, and `IGameMetrics` fields.
3. Maintain pre-aggregated `AgentStatistics`, `MatchupStatistics`, and `GameStatistics` collections keyed by deterministic `IAggregationKey.ToGroupId()` strings, updated incrementally via `RunningMetric` (Welford's online algorithm).

## Consequences

- **Positive**: Zero schema migrations when adding games or custom `[TrackMetric]` properties; single-file database (`ttoptimize.db`); fast bulk inserts (`InsertBulk`) and O(1) incremental statistics updates.
- **Trade-off**: LiteDB uses file-level locking, so external inspection tools (e.g., LiteDB Studio) cannot write or open the file while `TTOptimize.ConsoleHost` is running; raw `matches` and `*_statistics` are persisted in separate calls rather than a single cross-collection transaction.
