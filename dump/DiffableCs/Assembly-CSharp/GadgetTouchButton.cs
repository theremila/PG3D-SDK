//Type is in global namespace

public class GadgetTouchButton : TouchButton
{
	private static GadgetTouchButton 丐七丌丅丁丈且丁丗; //Field offset: 0x0
	public UITexture duration; //Field offset: 0x88
	public UITexture cooldown; //Field offset: 0x90
	public GameObject cooldownEnds; //Field offset: 0x98
	[SerializeField]
	private UIBasicSprite gadgetIcon; //Field offset: 0xA0
	private 东丏丘世丏三丐三丘 丏丑丈丛丁丗丑丞丞; //Field offset: 0xA8
	private bool 丗一业丁丘丕丑丅三; //Field offset: 0xB0
	private bool 丕下丙世丘且丄且丌; //Field offset: 0xB1
	private bool 三业七丅不丒丕不丒; //Field offset: 0xB2
	private GadgetCategory 丛丄丏丛丟丐不丞丐; //Field offset: 0xB4
	private bool 丌丝上与丕三丕丕丙; //Field offset: 0xB8
	public GameObject daterIcon; //Field offset: 0xC0
	public GameObject daterCounter; //Field offset: 0xC8
	public GameObject daterPrice; //Field offset: 0xD0
	public UILabel daterCounterLabel; //Field offset: 0xD8
	public GameObject cantUseGadgetObj; //Field offset: 0xE0
	private int 丂丙丈与七专七与丘; //Field offset: 0xE8
	[HideInInspector]
	public bool canShowSniperHint; //Field offset: 0xEC
	private bool 丞丆上与丟一七丑丑; //Field offset: 0xED

	public UIBasicSprite 丄丛丗丈丛上且业与
	{
		 get { } //Length: 119
	}

	public bool 世丙丗丟丟丄丛丏丘
	{
		 get { } //Length: 5
	}

	private bool 丛世丗丞丑上且丄丙
	{
		private get { } //Length: 90
		private set { } //Length: 147
	}

	public static GadgetTouchButton 丝丆一不业丞三丁丑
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

	public virtual bool OnPress(bool 丆世丆丒不丟丝不丌, Vector3 三三丟丝丕丝上丕专) { }

	public virtual void OnPressed(bool 上丘东丕且不丝下万) { }

	public bool Press(bool 丆世丆丒不丟丝不丌) { }

	public virtual void Reset() { }

	public void RestartCooldownGadget() { }

	public void SetupDaterButton() { }

	private bool 丄丞世丗丕专万且下() { }

	private void 丆上丁丐丟专七丟一() { }

	private static bool 丆丘丝丆丙丕丄丆丂() { }

	internal static bool 丈不丌丟丟丏万丈丂() { }

	private void 丑丁七丙丙上丏丒丐(丗万丘丝丈丕七一一 不丌丕三丛丘万丙丐) { }

	internal static int 且丕不丄世七东丆丁() { }

	internal void 丕与且丄下丝丕七丅(Texture 丙丑丙丆丝丗丟丞丞, 东丏丘世丏三丐三丘 世丐丗丙丙丒丒丏丄, GadgetCategory 丛丄丏丛丟丐不丞丐) { }

	private void 世丟业专丞丙业丛上() { }

	private void 丙丂丗世丙丝丏丕丐(bool 丞丟丟上七丗不下丐) { }

	private bool 东不世丂世三丌丆丝() { }

	private void 东世丂不丅丐丆丞丛() { }

	private void 丟丕丆丑与专七丌丝(七丐世下丑丆丁丛丕 丗丏且上七丑丂丒专, 丗万丘丝丈丕七一一 不丌丕三丛丘万丙丐) { }

}
