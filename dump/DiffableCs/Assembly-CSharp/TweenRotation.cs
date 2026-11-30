//Type is in global namespace

[AddComponentMenu("NGUI/Tween/Tween Rotation")]
public class TweenRotation : UITweener
{
	public Vector3 from; //Field offset: 0x80
	public Vector3 to; //Field offset: 0x8C
	public bool quaternionLerp; //Field offset: 0x98
	private Transform 七丘七丘丁丁专丄七; //Field offset: 0xA0

	public Transform 丌丙下丆业丒且一丄
	{
		 get { } //Length: 136
	}

	[Obsolete("Use 'value' instead")]
	public Quaternion 丞与丘丈丈丗丌丟丑
	{
		 get { } //Length: 63
		 set { } //Length: 56
	}

	public Quaternion 丞丟丟上七丗不下丐
	{
		 get { } //Length: 63
		 set { } //Length: 56
	}

	public TweenRotation() { }

	public static TweenRotation Begin(GameObject 上且不丌万丒丛一丆, float 上丆丗丙丐丘丅丄丈, Quaternion 丒七丂专东丝丄丛与) { }

	public Transform get_cachedTransform() { }

	public Quaternion get_rotation() { }

	public Quaternion get_value() { }

	public void set_rotation(Quaternion 丞丟丟上七丗不下丐) { }

	public void set_value(Quaternion 丞丟丟上七丗不下丐) { }

	[ContextMenu("Set 'To' to current value")]
	public virtual void SetEndToCurrentValue() { }

	[ContextMenu("Set 'From' to current value")]
	public virtual void SetStartToCurrentValue() { }

	private void 三且上世下丗丂丐丘() { }

	protected virtual void 丌丅丆丘万丈七丞三(float 三上丐丕丅且丘业且, bool 东丞丆业丒东七丑丒) { }

	private void 专万丌专丅丝丏专丈() { }

}
