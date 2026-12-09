namespace TTOptimize.Core.Statistics;

public interface IStatisticsRepository
{
    AgentStatistics? GetAgentStatistics(AgentAggregationKey key);
    void UpsertAgentStatistics(AgentStatistics stats);

    MatchupStatistics? GetMatchupStatistics(MatchupAggregationKey key);
    void UpsertMatchupStatistics(MatchupStatistics stats);

    GameStatistics? GetGameStatistics(GameAggregationKey key);
    void UpsertGameStatistics(GameStatistics stats);
}