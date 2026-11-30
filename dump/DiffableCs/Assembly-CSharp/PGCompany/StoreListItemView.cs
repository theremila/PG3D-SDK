namespace PGCompany;

internal class StoreListItemView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<ItemButtonAbstract> <>9__52_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 丁丝丒丂世丙丑世丝(ItemButtonAbstract x) { }

	}

	private class ScrollSettings
	{
		public 丘丑丘万丟万丂丏丘 aspectRatio; //Field offset: 0x10
		public int cellsInRow; //Field offset: 0x14

		public ScrollSettings() { }

	}

	[CompilerGenerated]
	private sealed class 丌丟与丒丛东七且一
	{
		public 丘丑丘万丟万丂丏丘 ratio; //Field offset: 0x10

		public 丌丟与丒丛东七且一() { }

		internal bool 丁丈与丐万丏丐丌丕(ScrollSettings x) { }

		internal bool 丈丟丞丘上丆丑与丗(ScrollSettings x) { }

	}

	[CompilerGenerated]
	private sealed class 丘丄不丘专专丗三丕
	{
		public StoreListItemView <>4__this; //Field offset: 0x10
		public Transform storeItemView; //Field offset: 0x18

		public 丘丄不丘专专丗三丕() { }

		internal void 丒丒业丄万东世且丗() { }

	}

	[SerializeField]
	private EndlessScroll _scroll; //Field offset: 0x50
	[SerializeField]
	private UIWidget _scrollHolder; //Field offset: 0x58
	[SerializeField]
	private InventoryItemView _itemView; //Field offset: 0x60
	[SerializeField]
	private List<ScrollSettings> _scrollSettings; //Field offset: 0x68
	[SerializeField]
	private List<UIRect> _rectsToUpdate; //Field offset: 0x70
	[SerializeField]
	private StoreCharacterHelper _character; //Field offset: 0x78
	[SerializeField]
	private GameObject _buttonShoot; //Field offset: 0x80
	[SerializeField]
	private GameObject _lockInfoView; //Field offset: 0x88
	[Header("buttons")]
	[SerializeField]
	private WidgetLayout _widgetLayout; //Field offset: 0x90
	[SerializeField]
	private ItemButtonEquip _buttonEquip; //Field offset: 0x98
	[SerializeField]
	private ItemButtonPurchase _buttonPurchase; //Field offset: 0xA0
	[SerializeField]
	private ItemButtonUpgrade _buttonUpgrade; //Field offset: 0xA8
	[SerializeField]
	private ItemButtonCraft _buttonCraft; //Field offset: 0xB0
	[SerializeField]
	private ItemButtonAddDetail _buttonAddDetail; //Field offset: 0xB8
	[SerializeField]
	private UIButton _buttonShowBlockInfo; //Field offset: 0xC0
	[SerializeField]
	private UIButton _buttonGetPartsWeapons; //Field offset: 0xC8
	[SerializeField]
	private UIButton _buttonToArmory; //Field offset: 0xD0
	[SerializeField]
	private GameObject _boughtArmorClosedByDivision; //Field offset: 0xD8
	[SerializeField]
	private UILabel _boughtArmorClosedByDivisionLabel; //Field offset: 0xE0
	[SerializeField]
	private UISprite _boughtArmorClosedByDivisionShield; //Field offset: 0xE8
	[SerializeField]
	private UIButton _propertiesPopupButton; //Field offset: 0xF0
	[SerializeField]
	private PropertiesPopupController _propertiesPopupController; //Field offset: 0xF8
	public GameObject GadgetBannerGo; //Field offset: 0x100
	private List<ItemButtonAbstract> 丝下丏丝丐丂专业一; //Field offset: 0x108
	private List<三丞丐下丅业丂业丛> 不丙丑丆七丐丁丏丂; //Field offset: 0x110
	private int 东丁丝与丂东丅万与; //Field offset: 0x118
	private int 丞且丛丐丐丟不丟丂; //Field offset: 0x11C
	private 三丞丐下丅业丂业丛 丄七丑丞丐且丁丆专; //Field offset: 0x120
	[SerializeField]
	internal AssetBundlesStateMonitorView AssetBundlesStateMonitorView; //Field offset: 0x128
	private 专丟丝且丅东丈一丂 丈七丞丝丞丈东与丝; //Field offset: 0x130
	internal MonoBehaviour 丙三一丑丈丁丗丘丘; //Field offset: 0x138

	private List<ItemButtonAbstract> 一上丄丈三专丘业上
	{
		private get { } //Length: 147
	}

	internal StoreCharacterHelper 一丙丟丝下东丏丐丞
	{
		internal get { } //Length: 5
	}

	internal PropertiesPopupController 与且丕业丛丕丏三丈
	{
		internal get { } //Length: 8
	}

	internal UIButton 丏丆丛丄丕下专三业
	{
		internal get { } //Length: 8
	}

	public StoreListItemView() { }

	public void GetPartsButtonHandler() { }

	public void HandlePropertiesPopupButton() { }

	private void OnDisable() { }

	public void ShowLockInfo() { }

	public void U_GoToArmory() { }

	public void UpdateRects() { }

	internal StoreCharacterHelper 一业上丘不丕七丅不() { }

	internal void 丆丛丝丝丐丅丙丑丝(三丞丐下丅业丂业丛 世丝业且丐丅丂丐世) { }

	private void 万一东东丛专丅丐丗() { }

	internal void 丈丝丌三丅丒下不丏() { }

	private ScrollSettings 丌丁三丙丏丄丆丗丏() { }

	private static bool 与丝丒丐三东上丙与(三丞丐下丅业丂业丛 世丝业且丐丅丂丐世) { }

	private void 丏丌丞三丏上七丝万(int 丏丛七专三丕丆世一) { }

	private void 专丛丕上丅丄丘丁丕() { }

	private void 丗东丟与三丙丁丒丘(EndlessScrollCell 丐下丝丁丁丏丆万丁) { }

	internal void 且丈七丁丄丙丅不丛() { }

	internal void 且丈七丁丄丙丅不丛(三丞丐下丅业丂业丛 世丝业且丐丅丂丐世) { }

	[CompilerGenerated]
	private void 且丟丕丐丞丟一世丑(ItemButtonAbstract 丈丞丗丞丞丂世丆丒) { }

	internal UIButton 世上世丙丐丗下专丅() { }

	private List<ItemButtonAbstract> 世丏丒专世丆丐丆业() { }

	private void 世丒上一丒丌丌丝丝(三丞丐下丅业丂业丛 世丝业且丐丅丂丐世) { }

	private void 世丗丞三下不丑东丑() { }

	internal void 丙一丈丞上万丑业丝(List<三丞丐下丅业丂业丛> 丌丆东丒万丝业丛丘) { }

	private void 业丐丗丄业且丛七丒(int 丏丛七专三丕丆世一, bool 世专丕丛万不万不丐 = false) { }

	internal PropertiesPopupController 丛丛丁丑丅业丂丝丝() { }

	private void 丛丝丞丗丅丟丝下且() { }

	[CompilerGenerated]
	private void 丝且丞丆丂丆世丕丘(ItemButtonAbstract 丈丞丗丞丞丂世丆丒) { }

	private void 丟丅东业业丟丗丙三(ScrollSettings 丂三上丅丛丁丂且丏) { }

	private bool 丟丞丑丝丝丁东一丞(EndlessScrollCell 丐下丝丁丁丏丆万丁) { }

}
