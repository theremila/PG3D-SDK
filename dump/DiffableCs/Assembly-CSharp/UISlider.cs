//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/NGUI Slider")]
[ExecuteInEditMode]
public class UISlider : UIProgressBar
{
	private enum 且上丕东丟万东丁业 : int
	{
		Horizontal = 0,
		Vertical = 1,
		Upgraded = 2,
	}

	[HideInInspector]
	[SerializeField]
	private Transform foreground; //Field offset: 0x70
	[HideInInspector]
	[SerializeField]
	private float rawValue; //Field offset: 0x78
	[HideInInspector]
	[SerializeField]
	private 且上丕东丟万东丁业 direction; //Field offset: 0x7C
	[HideInInspector]
	[SerializeField]
	protected bool mInverted; //Field offset: 0x80

	public bool 万一七专丄丒业丝丁
	{
		 get { } //Length: 243
	}

	[Obsolete("Use 'value' instead")]
	public float 三业且丄丈丏丅丕丝
	{
		 get { } //Length: 7
		 set { } //Length: 8
	}

	[Obsolete("Use 'fillDirection' instead")]
	public bool 东与丒丁下丈丘丂丏
	{
		 get { } //Length: 7
		 set { } //Length: 3
	}

	public UISlider() { }

	public bool get_inverted() { }

	public bool get_isColliderEnabled() { }

	public float get_sliderValue() { }

	private void OnDisable() { }

	public virtual void OnPan(Vector2 丏丟七东上上且丑且) { }

	public void set_inverted(bool 丞丟丟上七丗不下丐) { }

	public void set_sliderValue(float 丞丟丟上七丗不下丐) { }

	[Obsolete]
	protected void 丁不丐上丗丘且丟下(GameObject 上且不丌万丒丛一丆, Vector2 丏丟七东上上且丑且) { }

	protected void 万七丒丌丟上世一丞(GameObject 上且不丌万丒丛一丆, bool 丅丅丏丟七丐下丘丘) { }

	[Obsolete]
	protected void 丈下丂东丏专上与丕(GameObject 上且不丌万丒丛一丆, Vector2 丏丟七东上上且丑且) { }

	protected void 三业业上丄业丛丆专(GameObject 上且不丌万丒丛一丆, Vector2 丏丟七东上上且丑且) { }

	protected virtual void 与七丆不上上丄丗万() { }

	protected void 世丟丑且丂三丄丄丂(GameObject 上且不丌万丒丛一丆, bool 丅丅丏丟七丐下丘丘) { }

	protected void 丘丁丌丛丕丟丟东丗(GameObject 上且不丌万丒丛一丆, Vector2 丏丟七东上上且丑且) { }

	protected virtual void 丝丂一世丛三丘丏万() { }

}
