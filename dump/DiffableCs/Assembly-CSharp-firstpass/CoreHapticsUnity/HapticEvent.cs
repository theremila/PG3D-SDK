namespace CoreHapticsUnity;

public class HapticEvent : IEvent
{
	public Event Event; //Field offset: 0x10

	public HapticEvent(float time, EventType eventType, EventParameter[] parameters, float duration = 0) { }

}
