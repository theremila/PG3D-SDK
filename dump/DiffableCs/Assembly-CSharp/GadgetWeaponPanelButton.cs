//Type is in global namespace

public class GadgetWeaponPanelButton : PGBehaviour
{
	private static GadgetWeaponPanelButton 丂三三七丝丑丑丅下; //Field offset: 0x0
	public int gadgetId; //Field offset: 0x50
	[HideInInspector]
	public Rect zoneRect; //Field offset: 0x54
	protected bool 丗三丛丄与丁丆丗丆; //Field offset: 0x64
	protected bool 一丆上七丘丆业丄不; //Field offset: 0x65
	protected bool 丕专不丄上丆丒丒万; //Field offset: 0x66
	protected TouchPadController 业丟且丅丛下与三一; //Field offset: 0x68
	public Action<Boolean> onPressed; //Field offset: 0x70
	public Action onClick; //Field offset: 0x78
	protected StateHolder 世丛丌丞一丌丅不丛; //Field offset: 0x80
	protected float 一丞三丆丂丗丏与万; //Field offset: 0x88
	protected UISprite 丄丂下丙丐万丕不丂; //Field offset: 0x90
	protected bool 业丘丛东东丌丂丆丞; //Field offset: 0x98
	protected bool 丐丅下丌丘丂丛丙丑; //Field offset: 0x99
	public UISprite duration; //Field offset: 0xA0
	public UISprite cooldown; //Field offset: 0xA8
	public GameObject cooldownEnds; //Field offset: 0xB0
	public GameObject blockGrey; //Field offset: 0xB8
	[SerializeField]
	private UIBasicSprite gadgetIcon; //Field offset: 0xC0
	private 下七丈丑业万一丛丟 丛丝下丁三丅丙丅万; //Field offset: 0xC8
	private bool 丐丁专丏丈丞丌丗丂; //Field offset: 0xD0
	private bool 万丐东丁与丝且丙丁; //Field offset: 0xD1
	private bool 丂丒不丘丘丑丏丛丂; //Field offset: 0xD2
	private GadgetCategory 丗一专丁不丘下丞东; //Field offset: 0xD4
	public GameObject cantUseGadgetObj; //Field offset: 0xD8
	private int 丐丁丛丛世丌丆丗专; //Field offset: 0xE0
	[HideInInspector]
	public bool canShowSniperHint; //Field offset: 0xE4
	private GameObject 一世且丟丈专丏丏丗; //Field offset: 0xE8
	private UIBasicSprite 丟丗业丞七与不业不; //Field offset: 0xF0
	private bool 丁世丅不不丅专丆东; //Field offset: 0xF8
	private 且世丈万业丛业丈且 东丟丌丌世丁丈一丗; //Field offset: 0x100

	public UIBasicSprite 丁专专专丟丄丈东丕
	{
		 get { } //Length: 119
	}

	public bool 丁丟丗丏丑丙七丑不
	{
		 get { } //Length: 5
	}

	private UIBasicSprite 万一丞丕三丕上丛丂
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

	public bool OnPress(bool 丘东丌丌丌万丕丗丝) { }

	public void OnPressed(bool 且不丘丞七丞丐七丛) { }

	public bool Press(bool 丘东丌丌丌万丕丗丝) { }

	public void Reset() { }

	public void RestartCooldownGadget() { }

	public override void SetEnabled(bool 一丕丝且丌业丕不业) { }

	public override void SetGreenBlink(bool 一丕丝且丌业丕不业) { }

	public override void SetPressed(bool 且不丘丞七丞丐七丛) { }

	public override void SetRedBlink(bool 一丕丝且丌业丕不业) { }

	private void Update() { }

	private UIBasicSprite 丁丅丈丏丂且万丞万() { }

	private void 丌丛丟丆下丂丅专专() { }

	private void 丝丕丑与丕丟丐丒世() { }

	private void 丞丟丘与丗丙万丘丅() { }

}
