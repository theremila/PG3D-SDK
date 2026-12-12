//Type is in global namespace

[AddComponentMenu("NGUI/Tween/Tween Field of View")]
[RequireComponent(typeof(Camera))]
public class TweenFOV : UITweener
{
	public float from; //Field offset: 0x80
	public float to; //Field offset: 0x84
	private Camera 丄丄丌东丝丏丙丄丛; //Field offset: 0x88

	[Obsolete("Use 'value' instead")]
	public float 三三丈七丄上丛丐下
	{
		 get { } //Length: 35
		 set { } //Length: 52
	}

	public Camera 专丏世丁丛东丄丒丕
	{
		 get { } //Length: 153
	}

	public float 丞丟丙丅下万丒丙七
	{
		 get { } //Length: 35
		 set { } //Length: 52
	}

	public TweenFOV() { }

	public static TweenFOV Begin(GameObject 丂丄丝丂业一丝丆丟, float 丆丒丂上丌万丟丗丗, float 丌丆丆丘丞丁一丘且) { }

	public Camera get_cachedCamera() { }

	public float get_fov() { }

	public float get_value() { }

	public void set_fov(float 丞丟丙丅下万丒丙七) { }

	public void set_value(float 丞丟丙丅下万丒丙七) { }

	[ContextMenu("Set 'To' to current value")]
	public virtual void SetEndToCurrentValue() { }

	[ContextMenu("Set 'From' to current value")]
	public virtual void SetStartToCurrentValue() { }

	private void 丑万丒不不东三上丐() { }

	private void 丕丛七丄丄丂万丞不() { }

	protected virtual void 世丆丑丛丗丒丅丁三(float 下丞下丙丛且丙丅丛, bool 丘且丆丆丒且三丕丟) { }

}
