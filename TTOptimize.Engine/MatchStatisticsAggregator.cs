using System.Collections.Concurrent;
using System.Reflection;
using TTOptimize.Core.Statistics;

namespace TTOptimize.Engine;

public class MatchStatisticsAggregator
{
    private readonly IStatisticsRepository _repository;

    private static readonly ConcurrentDictionary<Type, IReadOnlyList<(string Name, PropertyInfo Prop)>> _metricCache = new();
    private static readonly ConcurrentDictionary<Type, IReadOnlyList<(string Category, PropertyInfo Prop)>> _entityFreqCache = new();

    public MatchStatisticsAggregator(IStatisticsRepository repository)
    {
        _repository = repository;
    }

    public void ProcessMatches(IEnumerable<MatchRecord> records)
    {
        var agentCache = new Dictionary<string, AgentStatistics>();
        var matchupCache = new Dictionary<string, MatchupStatistics>();
        var gameCache = new Dictionary<string, GameStatistics>();

        foreach (MatchRecord record in records)
        {
            string gameId = record.GameId;
            string variantId = record.GameConfiguration.VariantId;
            int playerCount = record.PlayerMetrics.Count;

            ProcessAgentLayer(agentCache, gameId, variantId, playerCount, record.PlayerMetrics);
            ProcessMatchupLayer(matchupCache, gameId, variantId, playerCount, record.PlayerMetrics);
            ProcessGameLayer(gameCache, gameId, variantId, playerCount, record);
        }

        foreach (var item in agentCache.Values) _repository.UpsertAgentStatistics(item);
        foreach (var item in matchupCache.Values) _repository.UpsertMatchupStatistics(item);
        foreach (var item in gameCache.Values) _repository.UpsertGameStatistics(item);
    }

    private void ProcessAgentLayer(
        Dictionary<string, AgentStatistics> cache,
        string gameId, string variantId, int playerCount,
        IReadOnlyList<IPlayerMetrics> players)
    {
        foreach (IPlayerMetrics player in players)
        {
            AccumulateAgent(cache, new AgentAggregationKey(gameId, variantId, playerCount, player.SubjectId, false), player);
            if (player.IsWinner)
            {
                AccumulateAgent(cache, new AgentAggregationKey(gameId, variantId, playerCount, player.SubjectId, true), player);
            }
        }
    }

    private void AccumulateAgent(Dictionary<string, AgentStatistics> cache, AgentAggregationKey key, IPlayerMetrics metrics)
    {
        string id = key.ToGroupId();
        if (!cache.TryGetValue(id, out AgentStatistics? stats))
        {
            stats = _repository.GetAgentStatistics(key) ?? new AgentStatistics { Key = key };
            cache[id] = stats;
        }

        stats.SampleCount++;
        stats.VictoryPoints.Track(metrics.VictoryPoints);
        stats.TurnCount.Track(metrics.TurnCount);

        foreach (var (actionName, ratio) in metrics.ActionRatios)
        {
            if (!stats.ActionRatios.TryGetValue(actionName, out RunningMetric? rm))
            {
                rm = new RunningMetric();
                stats.ActionRatios[actionName] = rm;
            }
            rm.Track(ratio);
        }

        var trackedProps = _metricCache.GetOrAdd(metrics.GetType(), t => DiscoverAttributes<TrackMetricAttribute>(t, a => a.DisplayName));
        foreach (var (name, prop) in trackedProps)
        {
            if (prop.GetValue(metrics) is { } val)
            {
                if (!stats.CustomMetrics.TryGetValue(name, out RunningMetric? cm))
                {
                    cm = new RunningMetric();
                    stats.CustomMetrics[name] = cm;
                }
                cm.Track(Convert.ToDouble(val));
            }
        }
    }

    private void ProcessMatchupLayer(
        Dictionary<string, MatchupStatistics> cache,
        string gameId, string variantId, int playerCount,
        IReadOnlyList<IPlayerMetrics> players)
    {
        for (int i = 0; i < players.Count; i++)
        {
            for (int j = i + 1; j < players.Count; j++)
            {
                IPlayerMetrics p1 = players[i];
                IPlayerMetrics p2 = players[j];

                // Azonos ágenstípusok egymás elleni párjait kihagyjuk
                if (string.Equals(p1.SubjectId, p2.SubjectId, StringComparison.Ordinal))
                    continue;

                var key = new MatchupAggregationKey(gameId, variantId, playerCount, p1.SubjectId, p2.SubjectId);
                string id = key.ToGroupId();

                if (!cache.TryGetValue(id, out MatchupStatistics? stats))
                {
                    stats = _repository.GetMatchupStatistics(key) ?? new MatchupStatistics { Key = key };
                    cache[id] = stats;
                }

                stats.Encounters++;

                if (p1.Rank == p2.Rank)
                {
                    stats.Ties++;
                }
                else
                {
                    string winnerSubject = p1.Rank < p2.Rank ? p1.SubjectId : p2.SubjectId;
                    if (winnerSubject == key.SubjectA) stats.SubjectAWins++;
                    else stats.SubjectBWins++;
                }
            }
        }
    }

    private void ProcessGameLayer(
        Dictionary<string, GameStatistics> cache,
        string gameId, string variantId, int playerCount,
        MatchRecord record)
    {
        // Meccsszintű pontszórás és győzelmi különbség kiszámítása
        var orderedScores = record.PlayerMetrics.Select(p => (double)p.VictoryPoints).OrderByDescending(vp => vp).ToList();
        double margin = orderedScores.Count >= 2 ? orderedScores[0] - orderedScores[1] : 0.0;
        double avgScore = orderedScores.Average();
        double variance = orderedScores.Count > 1
            ? orderedScores.Sum(vp => Math.Pow(vp - avgScore, 2)) / (orderedScores.Count - 1)
            : 0.0;

        UpdateGameGroup(cache, new GameAggregationKey(gameId, variantId, playerCount, false), record, record.PlayerMetrics, margin, variance);
        UpdateGameGroup(cache, new GameAggregationKey(gameId, variantId, playerCount, true), record, record.PlayerMetrics.Where(p => p.IsWinner), margin, variance);
    }

    private void UpdateGameGroup(
        Dictionary<string, GameStatistics> cache,
        GameAggregationKey key,
        MatchRecord record,
        IEnumerable<IPlayerMetrics> targetPlayers,
        double margin,
        double variance)
    {
        string id = key.ToGroupId();
        if (!cache.TryGetValue(id, out GameStatistics? stats))
        {
            stats = _repository.GetGameStatistics(key) ?? new GameStatistics { Key = key };
            cache[id] = stats;
        }

        stats.TotalMatches++;
        stats.TotalTurns.Track(record.GameMetrics.TotalTurns);
        stats.MarginOfVictory.Track(margin);
        stats.VictoryPointVariance.Track(variance);

        foreach (IPlayerMetrics player in targetPlayers)
        {
            stats.SampleCount++;
            var freqProps = _entityFreqCache.GetOrAdd(player.GetType(), t => DiscoverAttributes<TrackEntityFrequenciesAttribute>(t, a => a.CategoryName));

            foreach (var (category, prop) in freqProps)
            {
                if (prop.GetValue(player) is IEnumerable<string> entityIds)
                {
                    if (!stats.EntityFrequencies.TryGetValue(category, out Dictionary<string, int>? counts))
                    {
                        counts = new Dictionary<string, int>();
                        stats.EntityFrequencies[category] = counts;
                    }

                    foreach (string entityId in entityIds)
                    {
                        counts[entityId] = counts.GetValueOrDefault(entityId, 0) + 1;
                    }
                }
            }
        }
    }

    private static IReadOnlyList<(string Name, PropertyInfo Prop)> DiscoverAttributes<TAttr>(
        Type type, Func<TAttr, string?> nameSelector) where TAttr : Attribute
    {
        return type
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Select(p => (Prop: p, Attr: p.GetCustomAttribute<TAttr>()))
            .Where(x => x.Attr != null)
            .Select(x => (nameSelector(x.Attr!) ?? x.Prop.Name, x.Prop))
            .ToList();
    }
}
