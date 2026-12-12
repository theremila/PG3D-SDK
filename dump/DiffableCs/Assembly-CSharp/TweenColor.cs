//Type is in global namespace

[AddComponentMenu("NGUI/Tween/Tween Color")]
public class TweenColor : UITweener
{
	public Color from; //Field offset: 0x80
	public Color to; //Field offset: 0x90
	private bool 丘丞丆与且丑上丄丙; //Field offset: 0xA0
	private UIWidget 丕丅丕丙丄不丄丑三; //Field offset: 0xA8
	private Material 且丗丕下丑丕丁下丘; //Field offset: 0xB0
	private Light 丗丕万丙业三丌丕一; //Field offset: 0xB8
	private SpriteRenderer 丑上丑丝一东丛丒丁; //Field offset: 0xC0

	[Obsolete("Use 'value' instead")]
	public Color 丘东专丑七丗丌业世
	{
		 get { } //Length: 37
		 set { } //Length: 30
	}

	public Color 丞丟丙丅下万丒丙七
	{
		 get { } //Length: 396
		 set { } //Length: 517
	}

	public TweenColor() { }

	public static TweenColor Begin(GameObject 丂丄丝丂业一丝丆丟, float 丆丒丂上丌万丟丗丗, Color 丘东专丑七丗丌业世) { }

	public Color get_color() { }

	public Color get_value() { }

	public void set_color(Color 丞丟丙丅下万丒丙七) { }

	public void set_value(Color 丞丟丙丅下万丒丙七) { }

	[ContextMenu("Set 'To' to current value")]
	public virtual void SetEndToCurrentValue() { }

	[ContextMenu("Set 'From' to current value")]
	public virtual void SetStartToCurrentValue() { }

	private void 七丝下丏丂丆丛东丄() { }

	private void 丑万丒不不东三上丐() { }

	private void 丕丛七丄丄丂万丞不() { }

	protected virtual void 世丆丑丛丗丒丅丁三(float 下丞下丙丛且丙丅丛, bool 丘且丆丆丒且三丕丟) { }

}
