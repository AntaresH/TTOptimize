using SplendidWonders.Common.Setup;
using TTOptimize.Core.Setup;

namespace SplendidWonders.Common;

public class SplendidWondersManifest : IGameManifest
{
    public string GameId => Games.SPLENDID_WONDERS_KEY;
    public string DisplayName => Games.SPLENDID_WONDERS;
    public string Description => "Erőforrás-menedzsment és tablóépítő kártyajáték.";
    public Type ConfigurationType => typeof(SplendidWondersConfiguration);
}
