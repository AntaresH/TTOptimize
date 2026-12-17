using TTOptimize.ConsoleUI.View;
using TTOptimize.Core.Setup;

namespace SplendidWonders.CLI;

public class SplendidWondersConsoleBranding : IGameConsoleBranding
{
    public string AsciiLogo => _logo;

    private readonly string _logo =
        "   _____       _                _ _     _  __          __             _               \r\n" +
        "  / ____|     | |              | (_)   | | \\ \\        / /            | |              \r\n" +
        " | (___  _ __ | | ___ _ __   __| |_  __| |  \\ \\  /\\  / /__  _ __   __| | ___ _ __ ___ \r\n" +
        "  \\___ \\| '_ \\| |/ _ \\ '_ \\ / _` | |/ _` |   \\ \\/  \\/ / _ \\| '_ \\ / _` |/ _ \\ '__/ __|\r\n" +
        "  ____) | |_) | |  __/ | | | (_| | | (_| |    \\  /\\  / (_) | | | | (_| |  __/ |  \\__ \\\r\n" +
        " |_____/| .__/|_|\\___|_| |_|\\__,_|_|\\__,_|     \\/  \\/ \\___/|_| |_|\\__,_|\\___|_|  |___/\r\n" +
        "        | |                                                                           \r\n" +
        "        |_|                                                                           \r\n";
}
