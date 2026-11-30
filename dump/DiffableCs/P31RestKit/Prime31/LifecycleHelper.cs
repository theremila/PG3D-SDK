namespace Prime31;

public class LifecycleHelper : MonoBehaviour
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Action<Boolean> onApplicationPausedEvent; //Field offset: 0x20

	public event Action<Boolean> onApplicationPausedEvent
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public LifecycleHelper() { }

	[CompilerGenerated]
	public void add_onApplicationPausedEvent(Action<Boolean> value) { }

	private void OnApplicationPause(bool paused) { }

	[CompilerGenerated]
	public void remove_onApplicationPausedEvent(Action<Boolean> value) { }

}
