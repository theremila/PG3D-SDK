namespace CoreHapticsUnity;

public class HapticParameterCurve : IEvent
{
	public ParameterCurve ParameterCurve; //Field offset: 0x10

	public HapticParameterCurve(float time, ParameterIDType id, ParameterCurveControlPoint[] points) { }

}
