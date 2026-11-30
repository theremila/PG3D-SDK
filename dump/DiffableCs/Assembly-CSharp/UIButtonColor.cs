//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Button Color")]
[ExecuteInEditMode]
public class UIButtonColor : UIWidgetContainer
{
	internal enum 丌三丞世丂丈不丌专 : int
	{
		Normal = 0,
		Hover = 1,
		Pressed = 2,
		Disabled = 3,
	}

	public GameObject tweenTarget; //Field offset: 0x20
	public Color hover; //Field offset: 0x28
	public Color pressed; //Field offset: 0x38
	public Color disabledColor; //Field offset: 0x48
	public float duration; //Field offset: 0x58
	protected Color 丝上业丘且丟丕丆丈; //Field offset: 0x5C
	protected Color 专不丗不丗三万专丑; //Field offset: 0x6C
	protected bool 丟三丗七不丄丐丛丒; //Field offset: 0x7C
	protected UIWidget 丆业丏下万与丐且东; //Field offset: 0x80
	protected 丌三丞世丂丈不丌专 丞丞丕丆丘三丆丆丕; //Field offset: 0x88

	public override bool 丄丌万一专丁丆丕丄
	{
		 get { } //Length: 7
		 set { } //Length: 8
	}

	public 丌三丞世丂丈不丌专 丗丁丈丒丕三丗东丅
	{
		 get { } //Length: 7
		 set { } //Length: 23
	}

	public Color 丞丛与上丙丒东一丘
	{
		 get { } //Length: 65
		 set { } //Length: 100
	}

	public UIButtonColor() { }

	public void CacheDefaultColor() { }

	public Color get_defaultColor() { }

	public override bool get_isEnabled() { }

	public 丌三丞世丂丈不丌专 get_state() { }

	[ContextMenu("Log isEnabled")]
	public void LogIsEnabled() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	protected override void OnHover(bool 三丛与业业三丛丒三) { }

	protected override void OnPress(bool 丅丅丏丟七丐下丘丘) { }

	public void ResetDefaultColor() { }

	public void set_defaultColor(Color 丞丟丟上七丗不下丐) { }

	public override void set_isEnabled(bool 丞丟丟上七丗不下丐) { }

	public void set_state(丌三丞世丂丈不丌专 丞丟丟上七丗不下丐) { }

	public override void SetState(丌三丞世丂丈不丌专 丗丁丈丒丕三丗东丅, bool 丒丝上丌丌东丞万万) { }

	private void Start() { }

	public void UpdateColor(bool 丒丝上丌丌东丞万万) { }

	protected override void 七丒业专丒万丅丐丅() { }

	protected override void 与且下丐丏且丗丛一() { }

	protected override void 丒丝丝丂丌七丐丁丕() { }

}
