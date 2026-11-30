namespace CoreHapticsUnity;

public class EventParameter
{
	public string ParameterID; //Field offset: 0x10
	public float ParameterValue; //Field offset: 0x18

	public EventParameter(HapticsType id, float value) { }

}
