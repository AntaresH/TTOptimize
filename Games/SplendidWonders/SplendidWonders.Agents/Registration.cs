using Microsoft.Extensions.DependencyInjection;
using SplendidWonders.Common;
using TTOptimize.Core.Agents;
using TTOptimize.Core.Setup;

namespace SplendidWonders.Agents;

public static class Registration
{
    public static IServiceCollection AddSplendidWondersAgents(this IServiceCollection services)
    {
        services.AddKeyedScoped<IAgentFactory, SplendidWondersAgentFactory>(SplendidWondersManifest.SPLENDID_WONDERS_KEY);

        return services;
    }
}
