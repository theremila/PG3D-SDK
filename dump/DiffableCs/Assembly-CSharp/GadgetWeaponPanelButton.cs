//Type is in global namespace

public class GadgetWeaponPanelButton : PGBehaviour
{
	private static GadgetWeaponPanelButton 丐七丌丅丁丈且丁丗; //Field offset: 0x0
	public int gadgetId; //Field offset: 0x50
	[HideInInspector]
	public Rect zoneRect; //Field offset: 0x54
	protected bool 丄丌万一专丁丆丕丄; //Field offset: 0x64
	protected bool 丛丁丄下丟丈丛丗丞; //Field offset: 0x65
	protected bool 下丂丂与丐三丄丄上; //Field offset: 0x66
	protected TouchPadController 丝专丞丒丕丛丐丅丂; //Field offset: 0x68
	public Action<Boolean> onPressed; //Field offset: 0x70
	public Action onClick; //Field offset: 0x78
	protected StateHolder 丂丞丙丆丏丂下丛丛; //Field offset: 0x80
	protected float 丌丒丕丁丞丒不丙丕; //Field offset: 0x88
	protected UISprite 七丒世丑丙丆东七七; //Field offset: 0x90
	protected bool 丒不丅丗业东丟万东; //Field offset: 0x98
	protected bool 业业一与丌丒东丞与; //Field offset: 0x99
	public UISprite duration; //Field offset: 0xA0
	public UISprite cooldown; //Field offset: 0xA8
	public GameObject cooldownEnds; //Field offset: 0xB0
	public GameObject blockGrey; //Field offset: 0xB8
	[SerializeField]
	private UIBasicSprite gadgetIcon; //Field offset: 0xC0
	private 东丏丘世丏三丐三丘 丏丑丈丛丁丗丑丞丞; //Field offset: 0xC8
	private bool 丗一业丁丘丕丑丅三; //Field offset: 0xD0
	private bool 丕下丙世丘且丄且丌; //Field offset: 0xD1
	private bool 三业七丅不丒丕不丒; //Field offset: 0xD2
	private GadgetCategory 丛丄丏丛丟丐不丞丐; //Field offset: 0xD4
	public GameObject cantUseGadgetObj; //Field offset: 0xD8
	private int 丂丙丈与七专七与丘; //Field offset: 0xE0
	[HideInInspector]
	public bool canShowSniperHint; //Field offset: 0xE4
	private GameObject 下东丞丞丐丘丝世万; //Field offset: 0xE8
	private UIBasicSprite 丌丅丂丏丒丟丞丐丝; //Field offset: 0xF0
	private bool 丞丆上与丟一七丑丑; //Field offset: 0xF8
	private 丅丕一丙丙东三丅丞 且业七不丑且丌丈三; //Field offset: 0x100

	public UIBasicSprite 丄丛丗丈丛上且业与
	{
		 get { } //Length: 119
	}

	public bool 丅丅丏丟七丐下丘丘
	{
		 get { } //Length: 5
	}

	private UIBasicSprite 丞丈下三东丟丕丛不
	{
		private get { } //Length: 225
	}

	public GadgetWeaponPanelButton() { }

	private void Awake() { }

	public void ButtonUpdate() { }

	public bool CanPress() { }

	public void DeactivateGadgetButton() { }

	public UIBasicSprite get_GadgetIcon() { }

	public bool get_isPressed() { }

	public bool IsActive() { }

	public override bool IsVisualBlock() { }

	public override void OnClick() { }

	private void OnEnable() { }

	public bool OnPress(bool 丆世丆丒不丟丝不丌) { }

	public void OnPressed(bool 上丘东丕且不丝下万) { }

	public bool Press(bool 丆世丆丒不丟丝不丌) { }

	public void Reset() { }

	public void RestartCooldownGadget() { }

	public override void SetEnabled(bool 下丛万丄丈一丗丘丕) { }

	public override void SetGreenBlink(bool 下丛万丄丈一丗丘丕) { }

	public override void SetPressed(bool 上丘东丕且不丝下万) { }

	public override void SetRedBlink(bool 下丛万丄丈一丗丘丕) { }

	private void Update() { }

	private void 丆上丁丐丟专七丟一() { }

	private void 世丟业专丞丙业丛上() { }

	private UIBasicSprite 业丕丐专丅丑丏丞丕() { }

	private void 丛三业丏一不丌丞丕() { }

}
