//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Button Color")]
[ExecuteInEditMode]
public class UIButtonColor : UIWidgetContainer
{
	internal enum 丏丏丁不下专且丆东 : int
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
	protected Color 丅丑丐丁上一丞丗丆; //Field offset: 0x5C
	protected Color 下丌丙丈丑丝一丛丌; //Field offset: 0x6C
	protected bool 七丙丏丝丘东丈且且; //Field offset: 0x7C
	protected UIWidget 丕丅丕丙丄不丄丑三; //Field offset: 0x80
	protected 丏丏丁不下专且丆东 丈丝丗七与丅且三丝; //Field offset: 0x88

	public 丏丏丁不下专且丆东 丒丕三丗七且丑丄且
	{
		 get { } //Length: 7
		 set { } //Length: 23
	}

	public Color 专丏丂丆丞一丕七不
	{
		 get { } //Length: 65
		 set { } //Length: 100
	}

	public override bool 丗三丛丄与丁丆丗丆
	{
		 get { } //Length: 7
		 set { } //Length: 8
	}

	public UIButtonColor() { }

	public void CacheDefaultColor() { }

	public Color get_defaultColor() { }

	public override bool get_isEnabled() { }

	public 丏丏丁不下专且丆东 get_state() { }

	[ContextMenu("Log isEnabled")]
	public void LogIsEnabled() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	protected override void OnHover(bool 业世丐东丐丗丞万丌) { }

	protected override void OnPress(bool 丁丟丗丏丑丙七丑不) { }

	public void ResetDefaultColor() { }

	public void set_defaultColor(Color 丞丟丙丅下万丒丙七) { }

	public override void set_isEnabled(bool 丞丟丙丅下万丒丙七) { }

	public void set_state(丏丏丁不下专且丆东 丞丟丙丅下万丒丙七) { }

	public override void SetState(丏丏丁不下专且丆东 丒丕三丗七且丑丄且, bool 丐丆丗下丙世东业丅) { }

	private void Start() { }

	public void UpdateColor(bool 丐丆丗下丙世东业丅) { }

	protected override void 丅丞丒万丛业丟专专() { }

	protected override void 丌丌丝上丙专丌丑下() { }

	protected override void 且世丌丐下三丈与丟() { }

}
