//Type is in global namespace

public class CurveAnimationEntry
{
	internal enum 丘丙万丞丒丁三与万 : int
	{
		X = 0,
		Y = 1,
		Z = 2,
	}

	internal enum 丟丈专丁丏丈丕丁丅 : int
	{
		Rotation = 0,
		Position = 1,
	}

	public 丟丈专丁丏丈丕丁丅 entryType; //Field offset: 0x10
	public 丘丙万丞丒丁三与万 entryAxis; //Field offset: 0x14
	public float curveDelay; //Field offset: 0x18
	public AnimationCurve curve; //Field offset: 0x20
	private float _curveTime; //Field offset: 0x28

	public float curveTime
	{
		 get { } //Length: 136
	}

	public CurveAnimationEntry() { }

	public float get_curveTime() { }

}
