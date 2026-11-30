//Type is in global namespace

[AddComponentMenu("NGUI/Tween/Tween Position")]
public class TweenPosition : UITweener
{
	public Vector3 from; //Field offset: 0x80
	public Vector3 to; //Field offset: 0x8C
	[HideInInspector]
	public bool worldSpace; //Field offset: 0x98
	private Transform 七丘七丘丁丁专丄七; //Field offset: 0xA0
	private UIRect 专丘不丗下东下且丙; //Field offset: 0xA8

	[Obsolete("Use 'value' instead")]
	public Vector3 三三丟丝丕丝上丕专
	{
		 get { } //Length: 110
		 set { } //Length: 39
	}

	public Transform 丌丙下丆业丒且一丄
	{
		 get { } //Length: 136
	}

	public Vector3 丞丟丟上七丗不下丐
	{
		 get { } //Length: 110
		 set { } //Length: 408
	}

	public TweenPosition() { }

	private void Awake() { }

	public static TweenPosition Begin(GameObject 上且不丌万丒丛一丆, float 上丆丗丙丐丘丅丄丈, Vector3 丝不丗丙丏丌万丌丂) { }

	public static TweenPosition Begin(GameObject 上且不丌万丒丛一丆, float 上丆丗丙丐丘丅丄丈, Vector3 丝不丗丙丏丌万丌丂, bool 万不丅丁不东世丑丂) { }

	public Transform get_cachedTransform() { }

	public Vector3 get_position() { }

	public Vector3 get_value() { }

	public void set_position(Vector3 丞丟丟上七丗不下丐) { }

	public void set_value(Vector3 丞丟丟上七丗不下丐) { }

	[ContextMenu("Set 'To' to current value")]
	public virtual void SetEndToCurrentValue() { }

	[ContextMenu("Set 'From' to current value")]
	public virtual void SetStartToCurrentValue() { }

	private void 三且上世下丗丂丐丘() { }

	protected virtual void 丌丅丆丘万丈七丞三(float 三上丐丕丅且丘业且, bool 东丞丆业丒东七丑丒) { }

	private void 专万丌专丅丝丏专丈() { }

}
