using LiteDB;
using TTOptimize.Core.Statistics;

namespace TTOptimize.Persistence;

public class LiteDbStatisticsRepository : IStatisticsRepository
{
    private readonly ILiteCollection<AgentStatistics> _agentStats;
    private readonly ILiteCollection<MatchupStatistics> _matchupStats;
    private readonly ILiteCollection<GameStatistics> _gameStats;

    public LiteDbStatisticsRepository(LiteDatabase database)
    {
        _agentStats = database.GetCollection<AgentStatistics>("agent_statistics");
        _matchupStats = database.GetCollection<MatchupStatistics>("matchup_statistics");
        _gameStats = database.GetCollection<GameStatistics>("game_statistics");

        _agentStats.EnsureIndex(x => x.Key.GameId);
        _matchupStats.EnsureIndex(x => x.Key.GameId);
        _gameStats.EnsureIndex(x => x.Key.GameId);
    }

    public AgentStatistics? GetAgentStatistics(AgentAggregationKey key) => _agentStats.FindById(key.ToGroupId());
    public void UpsertAgentStatistics(AgentStatistics stats) => _agentStats.Upsert(stats);

    public MatchupStatistics? GetMatchupStatistics(MatchupAggregationKey key) => _matchupStats.FindById(key.ToGroupId());
    public void UpsertMatchupStatistics(MatchupStatistics stats) => _matchupStats.Upsert(stats);

    public GameStatistics? GetGameStatistics(GameAggregationKey key) => _gameStats.FindById(key.ToGroupId());
    public void UpsertGameStatistics(GameStatistics stats) => _gameStats.Upsert(stats);
}
