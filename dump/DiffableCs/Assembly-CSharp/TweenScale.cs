//Type is in global namespace

[AddComponentMenu("NGUI/Tween/Tween Scale")]
public class TweenScale : UITweener
{
	public Vector3 from; //Field offset: 0x80
	public Vector3 to; //Field offset: 0x8C
	public bool updateTable; //Field offset: 0x98
	private Transform 七三业专丙丄丝上丈; //Field offset: 0xA0
	private UITable 丈上一不丂丐且丅丙; //Field offset: 0xA8

	public Transform 上专七万丂丅丑七丙
	{
		 get { } //Length: 136
	}

	[Obsolete("Use 'value' instead")]
	public Vector3 丏上丗七丙丈下丑上
	{
		 get { } //Length: 71
		 set { } //Length: 65
	}

	public Vector3 丞丟丙丅下万丒丙七
	{
		 get { } //Length: 71
		 set { } //Length: 65
	}

	public TweenScale() { }

	public static TweenScale Begin(GameObject 丂丄丝丂业一丝丆丟, float 丆丒丂上丌万丟丗丗, Vector3 丏上丗七丙丈下丑上) { }

	public Transform get_cachedTransform() { }

	public Vector3 get_scale() { }

	public Vector3 get_value() { }

	public void set_scale(Vector3 丞丟丙丅下万丒丙七) { }

	public void set_value(Vector3 丞丟丙丅下万丒丙七) { }

	[ContextMenu("Set 'To' to current value")]
	public virtual void SetEndToCurrentValue() { }

	[ContextMenu("Set 'From' to current value")]
	public virtual void SetStartToCurrentValue() { }

	private void 丑万丒不不东三上丐() { }

	private void 丕丛七丄丄丂万丞不() { }

	protected virtual void 世丆丑丛丗丒丅丁三(float 下丞下丙丛且丙丅丛, bool 丘且丆丆丒且三丕丟) { }

}
