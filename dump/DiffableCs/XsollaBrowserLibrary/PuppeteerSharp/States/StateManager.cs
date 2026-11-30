namespace PuppeteerSharp.States;

internal class StateManager
{
	private State _currentState; //Field offset: 0x10
	[CompilerGenerated]
	private State <Initial>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private State <Starting>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private StartedState <Started>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private State <Exiting>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private State <Killing>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private ExitedState <Exited>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private State <Disposed>k__BackingField; //Field offset: 0x48

	public State CurrentState
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	internal State Disposed
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	internal ExitedState Exited
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	internal State Exiting
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	internal State Initial
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	internal State Killing
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	internal StartedState Started
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	internal State Starting
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	public StateManager() { }

	public State get_CurrentState() { }

	[CompilerGenerated]
	internal State get_Disposed() { }

	[CompilerGenerated]
	internal ExitedState get_Exited() { }

	[CompilerGenerated]
	internal State get_Exiting() { }

	[CompilerGenerated]
	internal State get_Initial() { }

	[CompilerGenerated]
	internal State get_Killing() { }

	[CompilerGenerated]
	internal StartedState get_Started() { }

	[CompilerGenerated]
	internal State get_Starting() { }

	public void set_CurrentState(State value) { }

	[CompilerGenerated]
	internal void set_Disposed(State value) { }

	[CompilerGenerated]
	internal void set_Exited(ExitedState value) { }

	[CompilerGenerated]
	internal void set_Exiting(State value) { }

	[CompilerGenerated]
	internal void set_Initial(State value) { }

	[CompilerGenerated]
	internal void set_Killing(State value) { }

	[CompilerGenerated]
	internal void set_Started(StartedState value) { }

	[CompilerGenerated]
	internal void set_Starting(State value) { }

	public bool TryEnter(LauncherBase p, State fromState, State toState) { }

}
