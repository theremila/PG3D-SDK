namespace CoreHapticsUnity;

public class ParameterCurve
{
	public string ParameterID; //Field offset: 0x10
	public float Time; //Field offset: 0x18
	public ParameterCurveControlPoint[] ParameterCurveControlPoints; //Field offset: 0x20

	public ParameterCurve(float time, ParameterIDType id, ParameterCurveControlPoint[] points) { }

}
