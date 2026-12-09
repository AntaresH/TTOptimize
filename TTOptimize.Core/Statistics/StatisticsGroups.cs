namespace TTOptimize.Core.Statistics;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public sealed class TrackEntityFrequenciesAttribute : Attribute
{
    public string? CategoryName { get; }
    public TrackEntityFrequenciesAttribute(string? categoryName = null) => CategoryName = categoryName;
}

public class AgentStatistics : StatisticsGroup<AgentAggregationKey>
{
    public int SampleCount { get; set; }
    public RunningMetric VictoryPoints { get; set; } = new();
    public RunningMetric TurnCount { get; set; } = new();
    public Dictionary<string, RunningMetric> ActionRatios { get; set; } = new();
    public Dictionary<string, RunningMetric> CustomMetrics { get; set; } = new();
}

public class MatchupStatistics : StatisticsGroup<MatchupAggregationKey>
{
    public int Encounters { get; set; }
    public int SubjectAWins { get; set; }
    public int SubjectBWins { get; set; }
    public int Ties { get; set; }

    public double SubjectAWinRate => Encounters > 0 ? (double)SubjectAWins / Encounters : 0.0;
    public double SubjectBWinRate => Encounters > 0 ? (double)SubjectBWins / Encounters : 0.0;
}

public class GameStatistics : StatisticsGroup<GameAggregationKey>
{
    public int TotalMatches { get; set; }
    public int SampleCount { get; set; }
    public RunningMetric TotalTurns { get; set; } = new();
    public RunningMetric MarginOfVictory { get; set; } = new();
    public RunningMetric VictoryPointVariance { get; set; } = new();

    // Pl. "PurchasedCardIds" -> { "Card_L1_01": 142, "Card_L2_05": 89 }
    public Dictionary<string, Dictionary<string, int>> EntityFrequencies { get; set; } = new();
}
