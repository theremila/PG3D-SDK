//Type is in global namespace

public class GadgetTouchButton : TouchButton
{
	private static GadgetTouchButton 丂三三七丝丑丑丅下; //Field offset: 0x0
	public UITexture duration; //Field offset: 0x88
	public UITexture cooldown; //Field offset: 0x90
	public GameObject cooldownEnds; //Field offset: 0x98
	[SerializeField]
	private UIBasicSprite gadgetIcon; //Field offset: 0xA0
	private 下七丈丑业万一丛丟 丛丝下丁三丅丙丅万; //Field offset: 0xA8
	private bool 丐丁专丏丈丞丌丗丂; //Field offset: 0xB0
	private bool 万丐东丁与丝且丙丁; //Field offset: 0xB1
	private bool 丂丒不丘丘丑丏丛丂; //Field offset: 0xB2
	private GadgetCategory 丗一专丁不丘下丞东; //Field offset: 0xB4
	private bool 丑丟七丟丂丅丕丘万; //Field offset: 0xB8
	public GameObject daterIcon; //Field offset: 0xC0
	public GameObject daterCounter; //Field offset: 0xC8
	public GameObject daterPrice; //Field offset: 0xD0
	public UILabel daterCounterLabel; //Field offset: 0xD8
	public GameObject cantUseGadgetObj; //Field offset: 0xE0
	private int 丐丁丛丛世丌丆丗专; //Field offset: 0xE8
	[HideInInspector]
	public bool canShowSniperHint; //Field offset: 0xEC
	private bool 丁世丅不不丅专丆东; //Field offset: 0xED

	public UIBasicSprite 丁专专专丟丄丈东丕
	{
		 get { } //Length: 119
	}

	public bool 丂丁丘丏丙丁世东丒
	{
		 get { } //Length: 5
	}

	private bool 丆丒三专丕丗与丛下
	{
		private get { } //Length: 90
		private set { } //Length: 147
	}

	public static GadgetTouchButton 丙七丏业丏丞丛三丅
	{
		 get { } //Length: 54
	}

	public GadgetTouchButton() { }

	public virtual void ButtonUpdate() { }

	public virtual bool CanPress() { }

	public void DeactivateGadgetButton() { }

	public void EnableSniperHint() { }

	public UIBasicSprite get_GadgetIcon() { }

	public static GadgetTouchButton get_PressedGadget() { }

	public bool get_Pressing() { }

	public virtual bool IsActive() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public virtual bool OnPress(bool 丘东丌丌丌万丕丗丝, Vector3 上丁丄东专丅丂丏下) { }

	public virtual void OnPressed(bool 且不丘丞七丞丐七丛) { }

	public bool Press(bool 丘东丌丌丌万丕丗丝) { }

	public virtual void Reset() { }

	public void RestartCooldownGadget() { }

	public void SetupDaterButton() { }

	internal static bool 一丞丕丐丏丈不丌丕() { }

	private static bool 万下丈丄一丝业业业() { }

	private void 丌丛丟丆下丂丅专专() { }

	internal void 与丄万丆丗丆上万丒(Texture 七世丈与丘丗与丞丛, 下七丈丑业万一丛丟 丄丞专且世丞丗丘万, GadgetCategory 丗一专丁不丘下丞东) { }

	internal static int 丏丄丝且三七上丘丕() { }

	private void 丏丆丒丘三丑丙不丑(与丐东丏上与丟与丞 丑丑东且上不丅丛丙) { }

	private bool 丑三上丒丁业世丕东() { }

	private void 丒丆丘专丟丙与丑丂() { }

	private bool 东与丕与丆丐丐世丌() { }

	private void 丝丑上丝业下七丗且(与万世下丒丙业丝丌 七丏与七丆丐丞丞下, 与丐东丏上与丟与丞 丑丑东且上不丅丛丙) { }

	private void 丝专丄丂丑丐丂与丝(bool 丞丟丙丅下万丒丙七) { }

	private void 丝丕丑与丕丟丐丒世() { }

}
