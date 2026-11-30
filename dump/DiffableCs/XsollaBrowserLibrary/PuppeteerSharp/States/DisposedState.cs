namespace PuppeteerSharp.States;

internal class DisposedState : State
{

	public DisposedState(StateManager stateManager) { }

	public virtual void Dispose(LauncherBase p) { }

	public virtual Task EnterFromAsync(LauncherBase p, State fromState, TimeSpan timeSpan) { }

	public virtual Task ExitAsync(LauncherBase p, TimeSpan timeout) { }

	public virtual Task KillAsync(LauncherBase p) { }

	public virtual Task StartAsync(LauncherBase p) { }

}
