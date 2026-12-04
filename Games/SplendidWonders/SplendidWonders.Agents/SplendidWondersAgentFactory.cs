using TTOptimize.Core.Agents;
using TTOptimize.Core.InputAbstractions;

namespace SplendidWonders.Agents;

public sealed class SplendidWondersAgentFactory : BaseAgentFactory
{
    public const string WEIGHTED_ACTION_V1_ID = "weighted_v1";

    protected override IEnumerable<AgentDescriptor> GameSpecificAgents =>
    [
        new AgentDescriptor(WEIGHTED_ACTION_V1_ID, "Weighted Heuristic Bot (V1)")
    ];

    protected override IAgent? CreateGameSpecificAgent(string agentTypeId,string displayName, IGameInput? input)
    {
        return agentTypeId.ToLowerInvariant() switch
        {
            WEIGHTED_ACTION_V1_ID => new WeightedActionAgent(displayName),
            _ => null
        };
    }
}
