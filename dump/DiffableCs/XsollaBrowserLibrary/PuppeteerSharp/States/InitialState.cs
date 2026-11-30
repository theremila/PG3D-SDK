namespace PuppeteerSharp.States;

internal class InitialState : State
{

	public InitialState(StateManager stateManager) { }

	public virtual Task ExitAsync(LauncherBase p, TimeSpan timeout) { }

	private Exception InvalidOperation(string v) { }

	public virtual Task KillAsync(LauncherBase p) { }

	public virtual Task StartAsync(LauncherBase p) { }

	public virtual Task WaitForExitAsync(LauncherBase p) { }

}
