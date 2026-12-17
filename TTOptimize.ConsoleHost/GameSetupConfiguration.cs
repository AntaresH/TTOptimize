using TTOptimize.ConsoleUI.View;
using TTOptimize.Core.Setup;

namespace TTOptimize.ConsoleHost;

public record class GameSetupConfiguration
{
    public required IGameManifest Manifest { get; init; }
    public IGameConsoleBranding? ConsoleBranding { get; init; }
}
