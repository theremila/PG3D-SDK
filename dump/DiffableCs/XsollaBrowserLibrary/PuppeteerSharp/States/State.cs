namespace PuppeteerSharp.States;

internal abstract class State
{
	[CompilerGenerated]
	private StateManager <StateManager>k__BackingField; //Field offset: 0x10

	public StateManager StateManager
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public State(StateManager stateManager) { }

	public override void Dispose(LauncherBase p) { }

	public override Task EnterFromAsync(LauncherBase p, State fromState) { }

	public override Task EnterFromAsync(LauncherBase p, State fromState, TimeSpan timeout) { }

	public override Task ExitAsync(LauncherBase p, TimeSpan timeout) { }

	[CompilerGenerated]
	public StateManager get_StateManager() { }

	private Exception InvalidOperation(string operationName) { }

	protected static void Kill(LauncherBase p) { }

	public override Task KillAsync(LauncherBase p) { }

	internal override void Leave(LauncherBase p) { }

	[CompilerGenerated]
	public void set_StateManager(StateManager value) { }

	public override Task StartAsync(LauncherBase p) { }

	public virtual string ToString() { }

	public override Task WaitForExitAsync(LauncherBase p) { }

}
