using TTOptimize.Core.GameAbstractions;
using TTOptimize.Core.InputAbstractions;

namespace TTOptimize.ConsoleUI.Input;

public abstract class BaseActionWizard : BaseTerminalWizard
{
    protected BaseActionWizard(ICommandTerminal commandTerminal) : base(commandTerminal)
    {
    }

    protected abstract GameAction? ParseInput(string input);

    protected GameCommand PromptForParameter()
    {
        _commandTerminal.Flush();
        _commandTerminal.BeginZone();

        try
        {
            while (true)
            {
                string? input = ReadLineOrEscape();

                if (input is null)
                {
                    _commandTerminal.ResetZone();
                    throw new ConsoleUserBackException();
                }

                if (string.IsNullOrEmpty(input))
                {
                    _commandTerminal.ResetZone();
                    continue;
                }

                if (input.ToUpper() == "X")
                {
                    _commandTerminal.ResetZone();
                    throw new ConsoleUserAbortException();
                }

                GameAction? generatedAction = ParseInput(input);

                if (generatedAction != null)
                {
                    return new GameCommand()
                    {
                        Action = generatedAction,
                        CommandText = $"{CommandKey} {input}"
                    };
                }
                else
                {
                    _commandTerminal.ResetZone();
                }
            }
        }
        finally
        {
            _commandTerminal.EndZone();
        }
    }
}
