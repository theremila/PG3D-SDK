namespace PuppeteerSharp.States;

internal class StartedState : State
{

	public StartedState(StateManager stateManager) { }

	public virtual Task EnterFromAsync(LauncherBase p, State fromState, TimeSpan timeout) { }

	public virtual Task ExitAsync(LauncherBase p, TimeSpan timeout) { }

	public virtual Task KillAsync(LauncherBase p) { }

	public virtual Task StartAsync(LauncherBase p) { }

}
