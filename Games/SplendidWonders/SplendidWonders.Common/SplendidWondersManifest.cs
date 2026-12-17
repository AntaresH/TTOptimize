using SplendidWonders.Common.Setup;
using TTOptimize.Core.Setup;

namespace SplendidWonders.Common;

public class SplendidWondersManifest : IGameManifest
{
    public const string SPLENDID_WONDERS_KEY = "splendidWonders";
    public const string SPLENDID_WONDERS = "Splendid Wonders";

    public string GameId => SPLENDID_WONDERS_KEY;
    public string DisplayName => SPLENDID_WONDERS;
    public string Description => "Erőforrás-menedzsment és tablóépítő kártyajáték.";
    public Type ConfigurationType => typeof(SplendidWondersConfiguration);
}
