using TTOptimize.Core.GameAbstractions;
using TTOptimize.Core.InputAbstractions;

namespace TTOptimize.ConsoleUI.Input;

public interface ITerminalWizard
{
    string CommandKey { get; }
    string Description { get; }

    bool CanExecute(IGameState state, IEnumerable<GameAction> validActions);

    GameCommand? RunConsoleDialog(IGameState state, IEnumerable<GameAction> validActions);
}
