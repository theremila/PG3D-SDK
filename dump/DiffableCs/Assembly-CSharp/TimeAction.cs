//Type is in global namespace

public class TimeAction
{
	public double time; //Field offset: 0x10
	public string stateName; //Field offset: 0x18
	internal bool isPlayed; //Field offset: 0x20
	public bool SmoothTransition; //Field offset: 0x21
	public float maxTimeInTransition; //Field offset: 0x24
	internal bool isTransitionEnd; //Field offset: 0x28
	public UnityEvent onTimeRemaning; //Field offset: 0x30
	public UnityEvent onActive; //Field offset: 0x38
	public UnityEvent onDisable; //Field offset: 0x40

	public TimeAction() { }

}
