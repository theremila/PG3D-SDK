//Type is in global namespace

[AddComponentMenu("NGUI/Tween/Tween Orthographic Size")]
[RequireComponent(typeof(Camera))]
public class TweenOrthoSize : UITweener
{
	public float from; //Field offset: 0x80
	public float to; //Field offset: 0x84
	private Camera 丁丞丁七丂丈东丅业; //Field offset: 0x88

	public Camera 丆与万丆丌专丂专专
	{
		 get { } //Length: 153
	}

	[Obsolete("Use 'value' instead")]
	public float 专万丒丑业丑丘丝丄
	{
		 get { } //Length: 35
		 set { } //Length: 52
	}

	public float 丞丟丟上七丗不下丐
	{
		 get { } //Length: 35
		 set { } //Length: 52
	}

	public TweenOrthoSize() { }

	public static TweenOrthoSize Begin(GameObject 上且不丌万丒丛一丆, float 上丆丗丙丐丘丅丄丈, float 丄丗丈万丆丅丅丏不) { }

	public Camera get_cachedCamera() { }

	public float get_orthoSize() { }

	public float get_value() { }

	public void set_orthoSize(float 丞丟丟上七丗不下丐) { }

	public void set_value(float 丞丟丟上七丗不下丐) { }

	public virtual void SetEndToCurrentValue() { }

	public virtual void SetStartToCurrentValue() { }

	protected virtual void 丌丅丆丘万丈七丞三(float 三上丐丕丅且丘业且, bool 东丞丆业丒东七丑丒) { }

}
