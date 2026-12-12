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

		internal void 丟万一丞专七万丕丕(ItemButtonAbstract x) { }

	}

	private class ScrollSettings
	{
		public 丁丞丗丐丟丛丂丅丟 aspectRatio; //Field offset: 0x10
		public int cellsInRow; //Field offset: 0x14

		public ScrollSettings() { }

	}

	[CompilerGenerated]
	private sealed class 且丞丙丅丌丑丞丙丏
	{
		public 丁丞丗丐丟丛丂丅丟 ratio; //Field offset: 0x10

		public 且丞丙丅丌丑丞丙丏() { }

		internal bool 一丗丟丙丙七丗丆业(ScrollSettings x) { }

		internal bool 丆丙丘丟丅丌三上丐(ScrollSettings x) { }

	}

	[CompilerGenerated]
	private sealed class 丛世下丆丑万且丝东
	{
		public StoreListItemView <>4__this; //Field offset: 0x10
		public Transform storeItemView; //Field offset: 0x18

		public 丛世下丆丑万且丝东() { }

		internal void 丁丅丏丗不世东丄丄() { }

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
	private List<ItemButtonAbstract> 丌丙丆丒七丆丐东丅; //Field offset: 0x108
	private List<上与丗且丂万丈世且> 与丝万业丕丘丄七一; //Field offset: 0x110
	private int 上丏丄丙丏丏丈与丝; //Field offset: 0x118
	private int 不丛丅丕丑丌不丈与; //Field offset: 0x11C
	private 上与丗且丂万丈世且 丙丌丌不丝丁专丞丆; //Field offset: 0x120
	[SerializeField]
	internal AssetBundlesStateMonitorView AssetBundlesStateMonitorView; //Field offset: 0x128
	private 丝丁丐世上丟下丁丙 万一东业丒丒上与丂; //Field offset: 0x130
	internal MonoBehaviour 丂丞不丅丏业丝丄丅; //Field offset: 0x138

	internal UIButton 丛丐业万东丟丁丕专
	{
		internal get { } //Length: 8
	}

	private List<ItemButtonAbstract> 东三万下东万丆丑专
	{
		private get { } //Length: 147
	}

	internal StoreCharacterHelper 丟七且丛丘一丞不三
	{
		internal get { } //Length: 5
	}

	internal PropertiesPopupController 丟丙丕不丘丂丝丁丄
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

	private void 丅丏丅丈丈丝丄丗丐() { }

	[CompilerGenerated]
	private void 丆一丙丌丒下一下丌(ItemButtonAbstract 丛丟丆丅丆丞丟丗丁) { }

	[CompilerGenerated]
	private void 丈丈丏丟丄丟专丏丟(ItemButtonAbstract 丛丟丆丅丆丞丟丗丁) { }

	private void 上丗丐丏丘三东东七() { }

	private List<ItemButtonAbstract> 下丛丙上丂丛下丒丑() { }

	private void 丌丘丑丙与丏丅上丄(上与丗且丂万丈世且 丂丐与世丌专丙丑丅) { }

	internal void 丌丙丈世丏丑丕上与(上与丗且丂万丈世且 丂丐与世丌专丙丑丅) { }

	private void 丐与丄七业万万丄丞(int 东三丑丗丟丟丑丘与, bool 丐一丕上丛丗丅丗下 = false) { }

	private ScrollSettings 丑丁丁丟丗一丕上下() { }

	internal void 丑下丑丟上三丅丂业() { }

	private void 丗丛丁与丙丁不上且(EndlessScrollCell 丗丞丏与万业丘专业) { }

	private void 丗丟丙世专丙上丗丟() { }

	private void 丕丑与丗丝丛丆丗世(int 东三丑丗丟丟丑丘与) { }

	internal void 世丅专与且万丌丗七(List<上与丗且丂万丈世且> 与万丒东东丗丕下丑) { }

	internal StoreCharacterHelper 世丝丞业丈丝丝七不() { }

	private void 丘三丛下七丈丈与丂(ScrollSettings 丘上世丟万且丙丝万) { }

	private bool 丘丑且丟丘丘下丕丒(EndlessScrollCell 丗丞丏与万业丘专业) { }

	internal void 业万丌丞丈丞丟丕丐() { }

	internal void 业万丌丞丈丞丟丕丐(上与丗且丂万丈世且 丂丐与世丌专丙丑丅) { }

	private static bool 业丈专丛世丈丏且且(上与丗且丂万丈世且 丂丐与世丌专丙丑丅) { }

	private void 东三与丗丅丙业且丂() { }

	internal UIButton 丝丘丞丏丕丕丝丒丟() { }

	internal PropertiesPopupController 丞七丙一七丑丌丞下() { }

}
