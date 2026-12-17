using TTOptimize.ConsoleUI.Input;

namespace SplendidWonders.CLI.Input.Wizards;

public abstract class SplendidWondersBaseWizard : BaseActionWizard
{
    protected ISplendidWondersInputPresenter _inputPresenter;

    protected SplendidWondersBaseWizard(ICommandTerminal commandTerminal, ISplendidWondersInputPresenter inputPresenter) : base(commandTerminal)
    {
        _inputPresenter = inputPresenter;
    }
}
