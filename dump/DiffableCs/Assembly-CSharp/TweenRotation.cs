//Type is in global namespace

[AddComponentMenu("NGUI/Tween/Tween Rotation")]
public class TweenRotation : UITweener
{
	public Vector3 from; //Field offset: 0x80
	public Vector3 to; //Field offset: 0x8C
	public bool quaternionLerp; //Field offset: 0x98
	private Transform 七三业专丙丄丝上丈; //Field offset: 0xA0

	[Obsolete("Use 'value' instead")]
	public Quaternion 丆丗世世丟与一丁下
	{
		 get { } //Length: 63
		 set { } //Length: 56
	}

	public Transform 上专七万丂丅丑七丙
	{
		 get { } //Length: 136
	}

	public Quaternion 丞丟丙丅下万丒丙七
	{
		 get { } //Length: 63
		 set { } //Length: 56
	}

	public TweenRotation() { }

	public static TweenRotation Begin(GameObject 丂丄丝丂业一丝丆丟, float 丆丒丂上丌万丟丗丗, Quaternion 下上丑丝丘丌且丈不) { }

	public Transform get_cachedTransform() { }

	public Quaternion get_rotation() { }

	public Quaternion get_value() { }

	public void set_rotation(Quaternion 丞丟丙丅下万丒丙七) { }

	public void set_value(Quaternion 丞丟丙丅下万丒丙七) { }

	[ContextMenu("Set 'To' to current value")]
	public virtual void SetEndToCurrentValue() { }

	[ContextMenu("Set 'From' to current value")]
	public virtual void SetStartToCurrentValue() { }

	private void 丑万丒不不东三上丐() { }

	private void 丕丛七丄丄丂万丞不() { }

	protected virtual void 世丆丑丛丗丒丅丁三(float 下丞下丙丛且丙丅丛, bool 丘且丆丆丒且三丕丟) { }

}
