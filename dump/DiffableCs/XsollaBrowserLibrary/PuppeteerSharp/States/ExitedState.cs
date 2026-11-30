namespace PuppeteerSharp.States;

internal class ExitedState : State
{

	public ExitedState(StateManager stateManager) { }

	public void EnterFrom(LauncherBase p, State fromState) { }

	public virtual Task ExitAsync(LauncherBase p, TimeSpan timeout) { }

	public virtual Task KillAsync(LauncherBase p) { }

	public virtual Task WaitForExitAsync(LauncherBase p) { }

}
