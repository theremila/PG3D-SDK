//Type is in global namespace

[AddComponentMenu("NGUI/Tween/Tween Field of View")]
[RequireComponent(typeof(Camera))]
public class TweenFOV : UITweener
{
	public float from; //Field offset: 0x80
	public float to; //Field offset: 0x84
	private Camera 丁丞丁七丂丈东丅业; //Field offset: 0x88

	[Obsolete("Use 'value' instead")]
	public float 丁丕丗与丟丌丙下丒
	{
		 get { } //Length: 35
		 set { } //Length: 52
	}

	public Camera 丆与万丆丌专丂专专
	{
		 get { } //Length: 153
	}

	public float 丞丟丟上七丗不下丐
	{
		 get { } //Length: 35
		 set { } //Length: 52
	}

	public TweenFOV() { }

	public static TweenFOV Begin(GameObject 上且不丌万丒丛一丆, float 上丆丗丙丐丘丅丄丈, float 丄丗丈万丆丅丅丏不) { }

	public Camera get_cachedCamera() { }

	public float get_fov() { }

	public float get_value() { }

	public void set_fov(float 丞丟丟上七丗不下丐) { }

	public void set_value(float 丞丟丟上七丗不下丐) { }

	[ContextMenu("Set 'To' to current value")]
	public virtual void SetEndToCurrentValue() { }

	[ContextMenu("Set 'From' to current value")]
	public virtual void SetStartToCurrentValue() { }

	private void 三且上世下丗丂丐丘() { }

	protected virtual void 丌丅丆丘万丈七丞三(float 三上丐丕丅且丘业且, bool 东丞丆业丒东七丑丒) { }

	private void 专万丌专丅丝丏专丈() { }

}
