namespace CoreHapticsUnity;

public class Event
{
	public float Time; //Field offset: 0x10
	public string EventType; //Field offset: 0x18
	public float EventDuration; //Field offset: 0x20
	public EventParameter[] EventParameters; //Field offset: 0x28

	public Event(float time, EventType eventType, EventParameter[] parameters, float duration = 0) { }

}
