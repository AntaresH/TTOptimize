using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SplendidWonders.Agents;
using SplendidWonders.CLI;
using SplendidWonders.Gameplay;
using System.Runtime.InteropServices;
using TTOptimize.ConsoleUI.Input;
using TTOptimize.ConsoleUI.View;
using TTOptimize.Core;
using TTOptimize.Core.Agents;
using TTOptimize.Core.InputAbstractions;
using TTOptimize.Core.Setup;
using TTOptimize.Engine;
using TTOptimize.Persistence;

namespace TTOptimize.ConsoleHost;

public class Program
{
    [DllImport("kernel32.dll")]
    private static extern IntPtr GetConsoleWindow();

    [DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

    private const int SW_MAXIMIZE = 3;

    public static void Main(string[] args)
    {
        IntPtr handle = GetConsoleWindow();

        if (handle != IntPtr.Zero)
        {
            ShowWindow(handle, SW_MAXIMIZE);
        }

        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        var services = new ServiceCollection();

        RegisterServices(args, services);

        var rootProvider = services.BuildServiceProvider();

        RunApp(rootProvider);
    }

    private static void RunApp(ServiceProvider rootProvider)
    {
        var gameSelectionService = rootProvider.GetRequiredService<GameSelectionService>();
        var setupService = rootProvider.GetRequiredService<SetupService>();
        var settingsService = rootProvider.GetRequiredService<ISettingsService>();

        bool stayInApp = true;

        while (stayInApp)
        {
            bool stayInGame = true;

            if (settingsService.IsSetupInteractive)
            {
                Console.Clear();
                DisplayTTOptimizeTitle();
                Console.WriteLine(Strings.PromptGameChooser);
            }

            var gameSetupData = gameSelectionService.SelectGame();
            var agentFactory = rootProvider.GetKeyedService<IAgentFactory>(gameSetupData.Manifest.GameId) ?? new BaseAgentFactory();
            var gameSessionData = setupService.SetupGame(gameSetupData, agentFactory);

            int.TryParse(settingsService[TTOptArguments.BATCHRUNS], out int batchRuns);

            while (stayInGame)
            {
                try
                {
                    var sessionManager = rootProvider.GetRequiredService<GameSessionManager>();

                    if (batchRuns > 1)
                    {
                        var batchExecutionResult = sessionManager.RunBatch(gameSetupData.Manifest.GameId, gameSessionData.GameConfiguration, gameSessionData.Slots, batchRuns);

                        Console.WriteLine();
                        Console.WriteLine($"{Strings.BatchExecutionTime}: {Math.Round(batchExecutionResult.TotalDuration.TotalSeconds, 4)} {Strings.Seconds}");
                    }
                    else
                    {
                        var sessionResult = sessionManager.RunSingleMatch(gameSetupData.Manifest.GameId, gameSessionData.GameConfiguration, gameSessionData.Slots);

                        Console.WriteLine();
                        Console.WriteLine($"{Strings.ExecutionTime}: {Math.Round(sessionResult.ExecutionInfo.Elapsed.TotalSeconds, 4)} {Strings.Seconds}");
                    }
                }
                catch (ConsoleUserAbortException)
                {
                }
                finally
                {
                }

                stayInGame = settingsService.IsSetupInteractive ? StayPrompter(Strings.PromptStayInGame) : false;
            }

            stayInApp = settingsService.IsSetupInteractive ? StayPrompter(Strings.PromptStayInApp) : false;
        }
    }

    private static void RegisterServices(string[] args, ServiceCollection services)
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .AddEnvironmentVariables()
            .AddCommandLine(args)
            .Build();

        var settingsService = new SettingsService(configuration);
        services.AddSingleton<ISettingsService>(settingsService);

        services.AddSingleton<SetupService>();
        services.AddSingleton<GameSelectionService>();

        services.AddTTOptimizeEngine();
        services.AddTTOptimizeConsoleUI();

        string relativeDir = configuration["Persistence:DatabaseDirectory"] ?? "..\\..\\..\\..\\Persistence";
        string dbDir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, relativeDir));
        Directory.CreateDirectory(dbDir);

        string dbPath = Path.Combine(dbDir, configuration["Persistence:DatabaseFileName"] ?? "ttoptimize.db");
        services.AddTTOptimizePersistence(dbPath);

        services.AddTTOptimizePersistence(dbPath);

        services.AddSplendidWondersAgents();
        services.AddSplendidWondersGameplay();

        if (settingsService.IsGameInteractive)
        {
            services.AddSplendidWondersCLI();
            services.AddConxelViewForGame(Games.SPLENDID_WONDERS_KEY);
        }

    }

    private static void DisplayTTOptimizeTitle()
    {
        Console.WriteLine(" _______  _______  _______  ______  _______  __   __   __  __   ______  _______ \r\n" +
                            "|__   __||__   __||   _   ||   _  ||__  __| |  | |  |_|  ||  | |____  ||    ___|\r\n" +
                            "   | |      | |   |  | |  ||  |_| |   | |   |  | |       ||  |  ____| ||   |___ \r\n" +
                            "   | |      | |   |  | |  ||   ___|   | |   |  | | || || ||  | | _____||    ___|\r\n" +
                            "   | |      | |   |  |_|  ||  |       | |   |  | | ||_|| ||  | | |____ |   |___ \r\n" +
                            "   |_|      |_|   |_______||__|       |_|   |__| |_|   |_||__| |______||_______|");
        Console.WriteLine();
        Console.WriteLine();
    }

    private static bool StayPrompter(string message)
    {
        while (true)
        {
            Console.WriteLine(message);

            var userInput = Console.ReadLine().Trim();

            if (userInput == Strings.YesShort || userInput == Strings.YesLong)
            {
                return true;
            }
            else if (userInput == Strings.NoShort || userInput == Strings.NoLong)
            {
                return false;
            }
        }
    }
}