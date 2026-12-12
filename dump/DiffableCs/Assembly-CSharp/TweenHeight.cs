//Type is in global namespace

[AddComponentMenu("NGUI/Tween/Tween Height")]
[RequireComponent(typeof(UIWidget))]
public class TweenHeight : UITweener
{
	public int from; //Field offset: 0x80
	public int to; //Field offset: 0x84
	public bool updateTable; //Field offset: 0x88
	private UIWidget 丕丅丕丙丄不丄丑三; //Field offset: 0x90
	private UITable 丈上一不丂丐且丅丙; //Field offset: 0x98

	public int 丞丟丙丅下万丒丙七
	{
		 get { } //Length: 32
		 set { } //Length: 43
	}

	public UIWidget 丟丅丕丒丘丗丑业一
	{
		 get { } //Length: 153
	}

	[Obsolete("Use 'value' instead")]
	public int 丟且丗与丙丛七丗万
	{
		 get { } //Length: 32
		 set { } //Length: 43
	}

	public TweenHeight() { }

	public static TweenHeight Begin(UIWidget 一丟业丝七丕与三东, float 丆丒丂上丌万丟丗丗, int 丟且丗与丙丛七丗万) { }

	public UIWidget get_cachedWidget() { }

	public int get_height() { }

	public int get_value() { }

	public void set_height(int 丞丟丙丅下万丒丙七) { }

	public void set_value(int 丞丟丙丅下万丒丙七) { }

	[ContextMenu("Set 'To' to current value")]
	public virtual void SetEndToCurrentValue() { }

	[ContextMenu("Set 'From' to current value")]
	public virtual void SetStartToCurrentValue() { }

	private void 丑万丒不不东三上丐() { }

	private void 丕丛七丄丄丂万丞不() { }

	protected virtual void 世丆丑丛丗丒丅丁三(float 下丞下丙丛且丙丅丛, bool 丘且丆丆丒且三丕丟) { }

}
