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

		internal void 丁业丛丒与三七世丆(UIWidget x) { }

		internal void 丛七丛丄七丐丛与丆(UIWidget x) { }

	}

	[CompilerGenerated]
	private sealed class 丛丂上丗丕丐丝丑与
	{
		public 上丕丂业丈丐七丆上 itemParams; //Field offset: 0x10
		public 丟七世丄一世一丘上 itemToBuy; //Field offset: 0x50

		public 丛丂上丗丕丐丝丑与() { }

		internal void 下七上专丄丈丞丙丏() { }

	}

	private PlaceableItemSettings 下丄一一丆丆丅丕丘; //Field offset: 0x50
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

	public bool 一丑七丕丂丅不丕丆
	{
		 get { } //Length: 27
	}

	public bool 业丆业丒专丂丑下万
	{
		 get { } //Length: 32
	}

	public PlaceableItemSettings 东丌丈丒丐丐下丛与
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	private bool 东专丘丆丑丅丆丅丗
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

	public void set_ItemSettings(PlaceableItemSettings 丞丟丙丅下万丒丙七) { }

	public void ShowClanDivisionPromo() { }

	public override void ShowParameters() { }

	public override void UpgrdeButtonPressed() { }

	private bool 一一丛丝丗万丁不丝() { }

	private void 丆丐专不丛丅万不丑(PlaceableItemSettings 丏丂丈丂三丑丁丛丆) { }

	protected override void 万丙丙世七丐丐上丙() { }

	internal override void 上不丈世丞三下且下() { }

	private int 丐东三丈丅丂丂丑业() { }

	internal override void 世丅专与且万丌丗七(PlaceableItemSettings 丏丂丈丂三丑丁丛丆, bool 下下万丝专丛下丕上 = false) { }

}
