//Type is in global namespace

[AddComponentMenu("NGUI/Tween/Tween Orthographic Size")]
[RequireComponent(typeof(Camera))]
public class TweenOrthoSize : UITweener
{
	public float from; //Field offset: 0x80
	public float to; //Field offset: 0x84
	private Camera 丄丄丌东丝丏丙丄丛; //Field offset: 0x88

	[Obsolete("Use 'value' instead")]
	public float 七且专业专丕丂东丞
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

	public TweenOrthoSize() { }

	public static TweenOrthoSize Begin(GameObject 丂丄丝丂业一丝丆丟, float 丆丒丂上丌万丟丗丗, float 丌丆丆丘丞丁一丘且) { }

	public Camera get_cachedCamera() { }

	public float get_orthoSize() { }

	public float get_value() { }

	public void set_orthoSize(float 丞丟丙丅下万丒丙七) { }

	public void set_value(float 丞丟丙丅下万丒丙七) { }

	public virtual void SetEndToCurrentValue() { }

	public virtual void SetStartToCurrentValue() { }

	protected virtual void 世丆丑丛丗丒丅丁三(float 下丞下丙丛且丙丅丛, bool 丘且丆丆丒且三丕丟) { }

}
