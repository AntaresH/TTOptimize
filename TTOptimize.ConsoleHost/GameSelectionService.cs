using Microsoft.Extensions.DependencyInjection;
using TTOptimize.ConsoleUI.View;
using TTOptimize.Core;
using TTOptimize.Core.Setup;

namespace TTOptimize.ConsoleHost;

public class GameSelectionService
{
    private readonly ISettingsService _settingsService;
    private readonly IServiceProvider _serviceProvider;

    public GameSelectionService(ISettingsService settingsService, IServiceProvider serviceProvider)
    {
        _settingsService = settingsService;
        _serviceProvider = serviceProvider;
    }

    public GameSetupConfiguration SelectGame()
    {
        var gameArg = _settingsService[TTOptArguments.GAMEID];
        if (gameArg != null)
        {
            var directManifest = _serviceProvider.GetKeyedService<IGameManifest>(gameArg);
            if (directManifest != null)
            {
                return CreateSetupConfig(directManifest);
            }
        }

        var manifests = _serviceProvider.GetKeyedServices<IGameManifest>(KeyedService.AnyKey).ToList();

        if (_settingsService.IsSetupInteractive)
        {
            for (int i = 0; i < manifests.Count; i++)
            {
                Console.WriteLine($"({i + 1}) - {manifests[i].DisplayName} - {manifests[i].Description}");
            }
        }

        while (true)
        {
            string input = Console.ReadLine()?.Trim() ?? string.Empty;

            if (int.TryParse(input, out int parsedNum) && parsedNum > 0 && parsedNum <= manifests.Count)
            {
                return CreateSetupConfig(manifests[parsedNum - 1]);
            }

            var candidateManifest = manifests.FirstOrDefault(man => man.GameId == input);

            if (candidateManifest != null)
            {
                return CreateSetupConfig(candidateManifest);
            }
        }
    }

    private GameSetupConfiguration CreateSetupConfig(IGameManifest manifest)
    {
        return new GameSetupConfiguration
        {
            Manifest = manifest,
            ConsoleBranding = _serviceProvider.GetKeyedService<IGameConsoleBranding>(manifest.GameId)
        };
    }
}
