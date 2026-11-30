//Type is in global namespace

public class CurveAnimationEntry
{
	internal enum 丄丞丐与丑一丏丏不 : int
	{
		Rotation = 0,
		Position = 1,
	}

	internal enum 与丐世丁东与丝丒丞 : int
	{
		X = 0,
		Y = 1,
		Z = 2,
	}

	public 丄丞丐与丑一丏丏不 entryType; //Field offset: 0x10
	public 与丐世丁东与丝丒丞 entryAxis; //Field offset: 0x14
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
