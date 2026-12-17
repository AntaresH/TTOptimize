using TTOptimize.Core.GameAbstractions;
using TTOptimize.Core.InputAbstractions;

namespace TTOptimize.ConsoleUI.Input;

public abstract class BaseTerminalWizard : ITerminalWizard
{
    public abstract string CommandKey { get; }
    public abstract string Description { get; }
    public ICommandTerminal _commandTerminal { get; }

    protected BaseTerminalWizard(ICommandTerminal commandTerminal)
    {
        _commandTerminal = commandTerminal;
    }

    public abstract bool CanExecute(IGameState state, IEnumerable<GameAction> validActions);

    public abstract ApplicationCommand? RunConsoleDialog(IGameState state, IEnumerable<GameAction> validActions);

    public string? ReadLineOrEscape()
    {
        var buffer = new System.Text.StringBuilder();

        while (true)
        {
            ConsoleKeyInfo keyInfo = _commandTerminal.ReadKey(intercept: true);

            if (keyInfo.Key == ConsoleKey.Escape)
            {
                Console.WriteLine();
                return null;
            }

            if (keyInfo.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                return buffer.ToString();
            }

            if (keyInfo.Key == ConsoleKey.Backspace)
            {
                if (buffer.Length > 0)
                {
                    buffer.Length--;
                    Console.Write("\b \b");
                }
            }
            else if (!char.IsControl(keyInfo.KeyChar))
            {
                buffer.Append(keyInfo.KeyChar);
                Console.Write(keyInfo.KeyChar);
            }
        }
    }
}
