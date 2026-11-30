namespace Rilisoft;

public class BankShopViewGuiElement : GuiElementBase
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<UISprite> <>9__29_2; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 一丏丞丝丕不丏丈丌(UISprite s) { }

	}

	public enum 与丟一下业丁丈丌丐 : int
	{
		Shop = 0,
		Bank = 1,
	}

	[SerializeField]
	private bool _openBankByClick; //Field offset: 0x30
	[SerializeField]
	private PrefabHandler _prefabHandler; //Field offset: 0x38
	[Header("settings")]
	[SerializeField]
	private 与丟一下业丁丈丌丐 _viewType; //Field offset: 0x40
	[SerializeField]
	public bool HideButtons; //Field offset: 0x44
	[SerializeField]
	public bool InteractionEnabled; //Field offset: 0x45
	public bool ShowCoins; //Field offset: 0x46
	public bool ShowPixelBucks; //Field offset: 0x47
	[Header("Only used when ShowTickets = true, shows event gui, not ticket gui")]
	public bool ShowEventCurrency; //Field offset: 0x48
	public bool ShowOnlyEventCurrency; //Field offset: 0x49
	public bool ShowTickets; //Field offset: 0x4A
	[SerializeField]
	public bool X3Enabled; //Field offset: 0x4B
	[SerializeField]
	public string desiredCurrency; //Field offset: 0x50
	[CompilerGenerated]
	private BankShopView <七丐三丏丛丏丐一丟>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private bool <东丝丈丒一与七丘上>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private EventHandler 丒丙上业世下丏不丏; //Field offset: 0x68

	internal event EventHandler 丒丙上业世下丏不丏
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal 与丟一下业丁丈丌丐 丁七丙丆丙三丟丘丞
	{
		internal get { } //Length: 4
		internal set { } //Length: 4
	}

	internal BankShopView 下丝丕丗万业丄七丒
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private bool 丛丕丈丆丁业东丈丁
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public virtual bool 丟三不丂丝下丆丝丙
	{
		 get { } //Length: 35
	}

	public BankShopViewGuiElement() { }

	public virtual bool get_IsVisible() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	internal 与丟一下业丁丈丌丐 丂丒下丘丛丐丝丄丅() { }

	[CompilerGenerated]
	private void 丄丝丁下丅丝丄丑三(ButtonHandler 丞丟丂世丑业丝丅上) { }

	[CompilerGenerated]
	private void 丅万丑丁东丞丞丌丝(ButtonHandler 丞丟丂世丑业丝丅上) { }

	internal void 三丄丕丟丕三业丞丝() { }

	protected virtual void 上丒一丐不专三上专() { }

	[CompilerGenerated]
	private void 丌东专一丒世丞丑专(BankShopView 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private bool 丌丝东下丑三丗丐专() { }

	protected virtual void 与丟丘且专丏不丟上() { }

	private void 丐专丙丏丞下丈七三(object 丂且一丙丅丄丆丕下, EventArgs 丗丈丅丛丛丙丒丆与) { }

	[CompilerGenerated]
	internal void 丕上丄丈一丌不下与(EventHandler 丞丟丟上七丗不下丐) { }

	internal void 世丄不丝丞七一丒丐(与丟一下业丁丈丌丐 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private void 世不丁世丈专丕丑一(bool 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal void 丙丈丁七丘上万丟七(EventHandler 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal BankShopView 丝丂丘与不下世七七() { }

}
