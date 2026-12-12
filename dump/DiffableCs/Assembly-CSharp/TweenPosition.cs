//Type is in global namespace

[AddComponentMenu("NGUI/Tween/Tween Position")]
public class TweenPosition : UITweener
{
	public Vector3 from; //Field offset: 0x80
	public Vector3 to; //Field offset: 0x8C
	[HideInInspector]
	public bool worldSpace; //Field offset: 0x98
	private Transform 七三业专丙丄丝上丈; //Field offset: 0xA0
	private UIRect 丐不不丞且丆丛东丑; //Field offset: 0xA8

	[Obsolete("Use 'value' instead")]
	public Vector3 上丁丄东专丅丂丏下
	{
		 get { } //Length: 110
		 set { } //Length: 39
	}

	public Transform 上专七万丂丅丑七丙
	{
		 get { } //Length: 136
	}

	public Vector3 丞丟丙丅下万丒丙七
	{
		 get { } //Length: 110
		 set { } //Length: 408
	}

	public TweenPosition() { }

	private void Awake() { }

	public static TweenPosition Begin(GameObject 丂丄丝丂业一丝丆丟, float 丆丒丂上丌万丟丗丗, Vector3 丌丅与丙丈三丟不三) { }

	public static TweenPosition Begin(GameObject 丂丄丝丂业一丝丆丟, float 丆丒丂上丌万丟丗丗, Vector3 丌丅与丙丈三丟不三, bool 丁丑丈三丞丄丆丗三) { }

	public Transform get_cachedTransform() { }

	public Vector3 get_position() { }

	public Vector3 get_value() { }

	public void set_position(Vector3 丞丟丙丅下万丒丙七) { }

	public void set_value(Vector3 丞丟丙丅下万丒丙七) { }

	[ContextMenu("Set 'To' to current value")]
	public virtual void SetEndToCurrentValue() { }

	[ContextMenu("Set 'From' to current value")]
	public virtual void SetStartToCurrentValue() { }

	private void 丑万丒不不东三上丐() { }

	private void 丕丛七丄丄丂万丞不() { }

	protected virtual void 世丆丑丛丗丒丅丁三(float 下丞下丙丛且丙丅丛, bool 丘且丆丆丒且三丕丟) { }

}
