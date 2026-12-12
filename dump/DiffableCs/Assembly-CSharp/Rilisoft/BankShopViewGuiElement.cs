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

		internal void 上丞丒丙丐丘丆业丒(UISprite s) { }

	}

	public enum 丞万一丈丆丟丞丄业 : int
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
	private 丞万一丈丆丟丞丄业 _viewType; //Field offset: 0x40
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
	private BankShopView <丟七上丛丁专东丆丅>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private bool <不丈与三丅世七且丒>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private EventHandler 一世丞东且七丂且丟; //Field offset: 0x68

	internal event EventHandler 一世丞东且七丂且丟
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	private bool 七七东丆丐且丏丌东
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal BankShopView 丏且丒丂与丙丌世丈
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal 丞万一丈丆丟丞丄业 丒丆丟下丆丟丅丏不
	{
		internal get { } //Length: 4
		internal set { } //Length: 4
	}

	public virtual bool 丞丑不丂丝丟丒东七
	{
		 get { } //Length: 35
	}

	public BankShopViewGuiElement() { }

	public virtual bool get_IsVisible() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	protected virtual void 丁丌丌且万丅丁丏丆() { }

	protected virtual void 丂丟丐业七丏丟丆不() { }

	[CompilerGenerated]
	private bool 丄丌丘丌世丕丂丏七() { }

	[CompilerGenerated]
	private void 万丞丈丁下丈丏丝且(BankShopView 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	private void 丈丝一丙丁丐不丞一(ButtonHandler 专业一丐丈丂且丛丅) { }

	private void 下世世丈丏七丒丟专(object 丑丝东不且丂七且丞, EventArgs 丁上一与一业丑丗不) { }

	[CompilerGenerated]
	private void 丏丒丒丛且丌且丝丑(ButtonHandler 专业一丐丈丂且丛丅) { }

	internal void 丒丁万丄与丕一专丆() { }

	internal 丞万一丈丆丟丞丄业 专丌七丌丈丈万丝丐() { }

	[CompilerGenerated]
	private void 专业万丟丐丘丒且三(bool 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal void 丕万丂下丌丙三丄丗(EventHandler 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal void 丛丆不一丏丝万丄丆(EventHandler 丞丟丙丅下万丒丙七) { }

	internal void 东丈七丏与丐七丝丄(丞万一丈丆丟丞丄业 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal BankShopView 丝与与三与与丒东丏() { }

}
