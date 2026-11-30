//Type is in global namespace

[AddComponentMenu("NGUI/Tween/Tween Width")]
[RequireComponent(typeof(UIWidget))]
public class TweenWidth : UITweener
{
	public int from; //Field offset: 0x80
	public int to; //Field offset: 0x84
	public bool updateTable; //Field offset: 0x88
	private UIWidget 丆业丏下万与丐且东; //Field offset: 0x90
	private UITable 东丆三三丘丐丞下七; //Field offset: 0x98

	public UIWidget 世上上业丌七一上万
	{
		 get { } //Length: 153
	}

	[Obsolete("Use 'value' instead")]
	public int 丘丒下丛丒丂丅丄丐
	{
		 get { } //Length: 32
		 set { } //Length: 43
	}

	public int 丞丟丟上七丗不下丐
	{
		 get { } //Length: 32
		 set { } //Length: 43
	}

	public TweenWidth() { }

	public static TweenWidth Begin(UIWidget 东丟丏业丅且丞一一, float 上丆丗丙丐丘丅丄丈, int 丘丒下丛丒丂丅丄丐) { }

	public UIWidget get_cachedWidget() { }

	public int get_value() { }

	public int get_width() { }

	public void set_value(int 丞丟丟上七丗不下丐) { }

	public void set_width(int 丞丟丟上七丗不下丐) { }

	[ContextMenu("Set 'To' to current value")]
	public virtual void SetEndToCurrentValue() { }

	[ContextMenu("Set 'From' to current value")]
	public virtual void SetStartToCurrentValue() { }

	private void 三且上世下丗丂丐丘() { }

	protected virtual void 丌丅丆丘万丈七丞三(float 三上丐丕丅且丘业且, bool 东丞丆业丒东七丑丒) { }

	private void 专万丌专丅丝丏专丈() { }

}
