//Type is in global namespace

[AddComponentMenu("NGUI/Tween/Tween Scale")]
public class TweenScale : UITweener
{
	public Vector3 from; //Field offset: 0x80
	public Vector3 to; //Field offset: 0x8C
	public bool updateTable; //Field offset: 0x98
	private Transform 七丘七丘丁丁专丄七; //Field offset: 0xA0
	private UITable 东丆三三丘丐丞下七; //Field offset: 0xA8

	[Obsolete("Use 'value' instead")]
	public Vector3 丂不丆丏丏一专丁丏
	{
		 get { } //Length: 71
		 set { } //Length: 65
	}

	public Transform 丌丙下丆业丒且一丄
	{
		 get { } //Length: 136
	}

	public Vector3 丞丟丟上七丗不下丐
	{
		 get { } //Length: 71
		 set { } //Length: 65
	}

	public TweenScale() { }

	public static TweenScale Begin(GameObject 上且不丌万丒丛一丆, float 上丆丗丙丐丘丅丄丈, Vector3 丂不丆丏丏一专丁丏) { }

	public Transform get_cachedTransform() { }

	public Vector3 get_scale() { }

	public Vector3 get_value() { }

	public void set_scale(Vector3 丞丟丟上七丗不下丐) { }

	public void set_value(Vector3 丞丟丟上七丗不下丐) { }

	[ContextMenu("Set 'To' to current value")]
	public virtual void SetEndToCurrentValue() { }

	[ContextMenu("Set 'From' to current value")]
	public virtual void SetStartToCurrentValue() { }

	private void 三且上世下丗丂丐丘() { }

	protected virtual void 丌丅丆丘万丈七丞三(float 三上丐丕丅且丘业且, bool 东丞丆业丒东七丑丒) { }

	private void 专万丌专丅丝丏专丈() { }

}
