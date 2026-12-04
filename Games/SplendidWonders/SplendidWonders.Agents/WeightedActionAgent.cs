using TTOptimize.Core.Agents;
using TTOptimize.Core.GameAbstractions;
using TTOptimize.Core.InputAbstractions;

namespace SplendidWonders.Agents;

public class WeightedActionAgent : ComputerAgent
{
    public WeightedActionAgent(string name) : base(name)
    {
    }

    public override string SubjectId => nameof(WeightedActionAgent);

    public override GameCommand DecideCommand(IGameState gameState, IReadOnlyList<GameAction> validActions)
    {
        var actionWeights = validActions.ToDictionary(va => va, _ => 1.0f);

        actionWeights = ApplyWeighting(gameState, actionWeights);

        var chosenAction = ChooseAction(actionWeights, validActions);

        return new GameCommand { Action = chosenAction, CommandText = string.Empty };
    }

    protected virtual GameAction ChooseAction(Dictionary<GameAction, float> actionWeights, IReadOnlyList<GameAction> fallbackActions)
    {
        float totalWeight = 0.0f;
        foreach (float weight in actionWeights.Values)
        {
            if (weight > 0.0f)
            {
                totalWeight += weight;
            }
        }

        if (totalWeight <= 0.0f)
        {
            return fallbackActions[Random.Shared.Next(fallbackActions.Count)];
        }

        float roll = Random.Shared.NextSingle() * totalWeight;
        float cumulative = 0.0f;

        foreach (var (action, weight) in actionWeights)
        {
            if (weight <= 0.0f) continue;

            cumulative += weight;
            if (cumulative >= roll)
            {
                return action;
            }
        }

        return actionWeights.Last(kvp => kvp.Value > 0.0f).Key;
    }

    protected virtual Dictionary<GameAction, float> ApplyWeighting(IGameState gameState, Dictionary<GameAction, float> sourceWeighting)
    {
        return sourceWeighting;
    }
}
