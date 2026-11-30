namespace CoreHapticsUnity;

public class HapticsPattern
{
	public List<IEvent> Pattern; //Field offset: 0x10

	public HapticsPattern(IEnumerable<IEvent> events) { }

	public HapticsPattern(int capacity) { }

	public void AddEvent(IEvent _event) { }

}
