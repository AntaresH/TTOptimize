using TTOptimize.Core.GameAbstractions;

namespace TTOptimize.Core.Statistics;

public record class MatchRecord
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string GameId { get; init; }
    public Guid? BatchRunId { get; init; }
    public string GameOverReason { get; init; } = string.Empty;

    public IGameConfiguration GameConfiguration { get; init; } = default!;

    public List<IPlayerMetrics> PlayerMetrics { get; init; } = [];

    public IGameMetrics GameMetrics { get; init; } = default!;
}