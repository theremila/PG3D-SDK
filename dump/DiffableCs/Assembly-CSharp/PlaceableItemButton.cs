//Type is in global namespace

public class PlaceableItemButton : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<UIWidget> <>9__31_0; //Field offset: 0x8
		public static Action<UIWidget> <>9__31_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void 丌一七上丂丞与丛下(UIWidget x) { }

		internal void 丕丅丘丝丐丕业丙专(UIWidget x) { }

	}

	[CompilerGenerated]
	private sealed class 业世丒万丏专万丂丐
	{
		public 丂七丙丟丛东丄丑丑 itemParams; //Field offset: 0x10
		public 丆东丛万七一丗与七 itemToBuy; //Field offset: 0x50

		public 业世丒万丏专万丂丐() { }

		internal void 丌三丞一丒丂万丁丅() { }

	}

	private PlaceableItemSettings 丁三业业丘万丑丁一; //Field offset: 0x50
	public SelectableButton selectableButton; //Field offset: 0x58
	[SerializeField]
	protected UILabel title; //Field offset: 0x60
	[SerializeField]
	protected UITextureMasked texture; //Field offset: 0x68
	[SerializeField]
	protected UILabel energyCount; //Field offset: 0x70
	[SerializeField]
	protected List<GameObject> notEnoughEnergy; //Field offset: 0x78
	[SerializeField]
	protected List<UIWidget> notEnoughEnergyWidgets; //Field offset: 0x80
	[SerializeField]
	protected GameObject parametersGO; //Field offset: 0x88
	[SerializeField]
	protected GameObject infoButton; //Field offset: 0x90
	[SerializeField]
	private PropertiesLayout propertiesLayout; //Field offset: 0x98
	[SerializeField]
	private ClanDivisionUI lockedByClanDivision; //Field offset: 0xA0
	[SerializeField]
	private PlaceableItemUpgradableUI upgradableUI; //Field offset: 0xA8
	[SerializeField]
	private PlaceableItemNotUpgradableUI notNpgradableUI; //Field offset: 0xB0
	[SerializeField]
	private GameObject newNotifContainer; //Field offset: 0xB8
	[SerializeField]
	private GameObject unknownItemUI; //Field offset: 0xC0

	public bool 上丛东丘东一万丟丛
	{
		 get { } //Length: 32
	}

	public PlaceableItemSettings 丒不三上丒丛且一不
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public bool 东丂丕丝丑丌丂丅七
	{
		 get { } //Length: 27
	}

	private bool 东丗丗丅丕丙丝丘丆
	{
		private get { } //Length: 153
	}

	public PlaceableItemButton() { }

	public PlaceableItemSettings get_ItemSettings() { }

	public bool get_Selected() { }

	public bool get_ShowingParameters() { }

	public override void HideParameters() { }

	public override void OnClick() { }

	private void OnDestroy() { }

	public override void PlaceButtonPressed() { }

	public override void PurchaseButtonPressed() { }

	public override void RemoveButtonPressed() { }

	public void set_ItemSettings(PlaceableItemSettings 丞丟丟上七丗不下丐) { }

	public void ShowClanDivisionPromo() { }

	public override void ShowParameters() { }

	public override void UpgrdeButtonPressed() { }

	private bool 一万丟丈业丘丑东丈() { }

	private int 丄丝不世丈与丄丌七() { }

	internal override void 丌万一东丁丕丂丅上() { }

	internal override void 丙一丈丞上万丑业丝(PlaceableItemSettings 丏丆业业丘东下三丁, bool 世七丙专世丙万丘丒 = false) { }

	protected override void 业专下丑丂丟丒下丈() { }

	private void 丟丒与丙上丝丈东专(PlaceableItemSettings 丏丆业业丘东下三丁) { }

}
