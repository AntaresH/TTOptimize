using System;
using System.Collections.Generic;
using System.Text;

namespace TTOptimize.Core.Statistics;

public interface IAggregationKey
{
    string ToGroupId();
}


public sealed record class AgentAggregationKey : IAggregationKey
{
    public string GameId { get; init; } = string.Empty;
    public string VariantId { get; init; } = string.Empty;
    public int PlayerCount { get; init; }
    public string SubjectId { get; init; } = string.Empty;
    public bool WinnersOnly { get; init; }

    public AgentAggregationKey() { }

    public AgentAggregationKey(string gameId, string variantId, int playerCount, string subjectId, bool winnersOnly = false)
    {
        GameId = gameId;
        VariantId = variantId;
        PlayerCount = playerCount;
        SubjectId = subjectId;
        WinnersOnly = winnersOnly;
    }

    public string ToGroupId() =>
        $"{GameId}|{VariantId}|{PlayerCount}P|{SubjectId}|{(WinnersOnly ? "Winners" : "All")}";
}

public sealed record class MatchupAggregationKey : IAggregationKey
{
    public string GameId { get; init; } = string.Empty;
    public string VariantId { get; init; } = string.Empty;
    public int PlayerCount { get; init; }
    public string SubjectA { get; init; } = string.Empty;
    public string SubjectB { get; init; } = string.Empty;

    public MatchupAggregationKey() { }

    public MatchupAggregationKey(string gameId, string variantId, int playerCount, string firstSubject, string secondSubject)
    {
        GameId = gameId;
        VariantId = variantId;
        PlayerCount = playerCount;

        if (string.CompareOrdinal(firstSubject, secondSubject) <= 0)
        {
            SubjectA = firstSubject;
            SubjectB = secondSubject;
        }
        else
        {
            SubjectA = secondSubject;
            SubjectB = firstSubject;
        }
    }

    public string ToGroupId() => $"{GameId}|{VariantId}|{PlayerCount}P|{SubjectA}_vs_{SubjectB}";
}

public sealed record class GameAggregationKey : IAggregationKey
{
    public string GameId { get; init; } = string.Empty;
    public string VariantId { get; init; } = string.Empty;
    public int PlayerCount { get; init; }
    public bool WinnersOnly { get; init; }

    public GameAggregationKey() { }

    public GameAggregationKey(string gameId, string variantId, int playerCount, bool winnersOnly = false)
    {
        GameId = gameId;
        VariantId = variantId;
        PlayerCount = playerCount;
        WinnersOnly = winnersOnly;
    }

    public string ToGroupId() =>
        $"{GameId}|{VariantId}|{PlayerCount}P|{(WinnersOnly ? "Winners" : "All")}";
}

