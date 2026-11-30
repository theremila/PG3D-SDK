//Type is in global namespace

[AddComponentMenu("NGUI/Tween/Tween Alpha")]
public class TweenAlpha : UITweener
{
	[Range(0, 1)]
	public float from; //Field offset: 0x80
	[Range(0, 1)]
	public float to; //Field offset: 0x84
	private bool 丁与上七丟下丘一且; //Field offset: 0x88
	private UIRect 专丘不丗下东下且丙; //Field offset: 0x90
	private Material 三且丗丁专丒丁三丛; //Field offset: 0x98
	private SpriteRenderer 丄三丟三丈丐业丑业; //Field offset: 0xA0

	[Obsolete("Use 'value' instead")]
	public float 丝上丏一与丘丅丞丈
	{
		 get { } //Length: 7
		 set { } //Length: 8
	}

	public float 丞丟丟上七丗不下丐
	{
		 get { } //Length: 351
		 set { } //Length: 508
	}

	public TweenAlpha() { }

	public static TweenAlpha Begin(GameObject 上且不丌万丒丛一丆, float 上丆丗丙丐丘丅丄丈, float 丝上丏一与丘丅丞丈) { }

	public float get_alpha() { }

	public float get_value() { }

	public void set_alpha(float 丞丟丟上七丗不下丐) { }

	public void set_value(float 丞丟丟上七丗不下丐) { }

	public virtual void SetEndToCurrentValue() { }

	public virtual void SetStartToCurrentValue() { }

	protected virtual void 丌丅丆丘万丈七丞三(float 三上丐丕丅且丘业且, bool 东丞丆业丒东七丑丒) { }

	private void 丟丟一一东东丟丘丏() { }

}
