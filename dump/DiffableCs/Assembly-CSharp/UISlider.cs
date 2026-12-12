//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/NGUI Slider")]
[ExecuteInEditMode]
public class UISlider : UIProgressBar
{
	private enum 上七七丑丂丌下丛丌 : int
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
	private 上七七丑丂丌下丛丌 direction; //Field offset: 0x7C
	[HideInInspector]
	[SerializeField]
	protected bool mInverted; //Field offset: 0x80

	[Obsolete("Use 'value' instead")]
	public float 丐丐丈丄下丘万丕丈
	{
		 get { } //Length: 7
		 set { } //Length: 8
	}

	[Obsolete("Use 'fillDirection' instead")]
	public bool 丒丒东与东丑且丌丄
	{
		 get { } //Length: 7
		 set { } //Length: 3
	}

	public bool 丝丙专三丛业丐东世
	{
		 get { } //Length: 243
	}

	public UISlider() { }

	public bool get_inverted() { }

	public bool get_isColliderEnabled() { }

	public float get_sliderValue() { }

	private void OnDisable() { }

	public virtual void OnPan(Vector2 一丏上丌丈丈丘万丁) { }

	public void set_inverted(bool 丞丟丙丅下万丒丙七) { }

	public void set_sliderValue(float 丞丟丙丅下万丒丙七) { }

	protected void 丄丕丈丈与丅丅世丄(GameObject 丂丄丝丂业一丝丆丟, Vector2 一丏上丌丈丈丘万丁) { }

	protected void 万丌世丒丛丗丌丁世(GameObject 丂丄丝丂业一丝丆丟, Vector2 一丏上丌丈丈丘万丁) { }

	protected void 上世丞丅丛且丅丄万(GameObject 丂丄丝丂业一丝丆丟, bool 丁丟丗丏丑丙七丑不) { }

	protected virtual void 丌丑丒丑丗丗万丘丏() { }

	protected void 丒丙丆下丛不丌丝专(GameObject 丂丄丝丂业一丝丆丟, bool 丁丟丗丏丑丙七丑不) { }

	protected virtual void 丙东丗丂上上且丅丆() { }

	[Obsolete]
	protected void 丝丌丟丕丟丆一万下(GameObject 丂丄丝丂业一丝丆丟, Vector2 一丏上丌丈丈丘万丁) { }

	[Obsolete]
	protected void 丟下三不上丂专业下(GameObject 丂丄丝丂业一丝丆丟, Vector2 一丏上丌丈丈丘万丁) { }

}
