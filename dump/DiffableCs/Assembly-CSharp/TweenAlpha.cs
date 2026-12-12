//Type is in global namespace

[AddComponentMenu("NGUI/Tween/Tween Alpha")]
public class TweenAlpha : UITweener
{
	[Range(0, 1)]
	public float from; //Field offset: 0x80
	[Range(0, 1)]
	public float to; //Field offset: 0x84
	private bool 丘丞丆与且丑上丄丙; //Field offset: 0x88
	private UIRect 丐不不丞且丆丛东丑; //Field offset: 0x90
	private Material 且丗丕下丑丕丁下丘; //Field offset: 0x98
	private SpriteRenderer 丑上丑丝一东丛丒丁; //Field offset: 0xA0

	[Obsolete("Use 'value' instead")]
	public float 丗丑丝丛不丄业丁万
	{
		 get { } //Length: 7
		 set { } //Length: 8
	}

	public float 丞丟丙丅下万丒丙七
	{
		 get { } //Length: 351
		 set { } //Length: 508
	}

	public TweenAlpha() { }

	public static TweenAlpha Begin(GameObject 丂丄丝丂业一丝丆丟, float 丆丒丂上丌万丟丗丗, float 丗丑丝丛不丄业丁万) { }

	public float get_alpha() { }

	public float get_value() { }

	public void set_alpha(float 丞丟丙丅下万丒丙七) { }

	public void set_value(float 丞丟丙丅下万丒丙七) { }

	public virtual void SetEndToCurrentValue() { }

	public virtual void SetStartToCurrentValue() { }

	private void 七丝下丏丂丆丛东丄() { }

	protected virtual void 世丆丑丛丗丒丅丁三(float 下丞下丙丛且丙丅丛, bool 丘且丆丆丒且三丕丟) { }

}
