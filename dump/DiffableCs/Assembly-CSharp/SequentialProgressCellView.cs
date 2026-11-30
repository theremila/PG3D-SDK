//Type is in global namespace

internal sealed class SequentialProgressCellView : BaseProgressCellView
{
	private const int 丅丌丘与丟世丈丛丆; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<SequentialProgressCellView> 丌丄丐世丝丞东丘丛; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<SequentialProgressCellView> 丘丏一丄世业丟丘丗; //Field offset: 0x8
	[SerializeField]
	private List<InventoryItemView> itemViews; //Field offset: 0x88
	[SerializeField]
	private List<InventoryItemView> priceView; //Field offset: 0x90
	[SerializeField]
	private List<ShowItemInfoScreenOnClick> itemInfoShower; //Field offset: 0x98
	[SerializeField]
	private List<GameObject> enableIfLast; //Field offset: 0xA0
	[SerializeField]
	private List<GameObject> disableIfLast; //Field offset: 0xA8
	[SerializeField]
	private UILabel rarityLabel; //Field offset: 0xB0
	[SerializeField]
	private UILabel indexLabel; //Field offset: 0xB8
	[SerializeField]
	private GameObject glowAnim; //Field offset: 0xC0
	[SerializeField]
	private GameObject arrowGray; //Field offset: 0xC8
	[SerializeField]
	private GameObject arrowYellow; //Field offset: 0xD0
	[SerializeField]
	private GameObject infiniteMark; //Field offset: 0xD8
	[SerializeField]
	private GameObject cellNumberMarkGameobject; //Field offset: 0xE0
	[SerializeField]
	private UILabel cellNumberMark; //Field offset: 0xE8
	[SerializeField]
	private List<GameObject> state_Locked; //Field offset: 0xF0
	[SerializeField]
	private List<GameObject> state_CanBuy; //Field offset: 0xF8
	[SerializeField]
	private List<GameObject> state_Obtained; //Field offset: 0x100
	[SerializeField]
	private List<GameObject> enableIfDefault; //Field offset: 0x108
	[SerializeField]
	private List<GameObject> enableIfCool; //Field offset: 0x110
	[SerializeField]
	private List<GameObject> enableIfLockedByPreviousCell; //Field offset: 0x118
	[SerializeField]
	private UIWidget sizeWidget; //Field offset: 0x120
	[SerializeField]
	private List<UIRect> rectsToUpdate; //Field offset: 0x128
	[SerializeField]
	private float priceToSizeRatio; //Field offset: 0x130
	private SequentialProgressView 丛下下丟丈丕丄专丒; //Field offset: 0x138
	private 业丂一万丆丆丞丁丙 丅业七丅丈丑丟丙七; //Field offset: 0x140

	internal static event Action<SequentialProgressCellView> 丌丄丐世丝丞东丘丛
	{
		[CompilerGenerated]
		internal add { } //Length: 215
		[CompilerGenerated]
		internal remove { } //Length: 215
	}

	internal static event Action<SequentialProgressCellView> 丘丏一丄世业丟丘丗
	{
		[CompilerGenerated]
		internal add { } //Length: 223
		[CompilerGenerated]
		internal remove { } //Length: 223
	}

	internal 业丂一万丆丆丞丁丙 一业丄丕丘下丅万东
	{
		internal get { } //Length: 8
	}

	internal SequentialProgressView 丟上丈与丐上丙丛一
	{
		internal get { } //Length: 8
	}

	public SequentialProgressCellView() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_Buy() { }

	internal 业丂一万丆丆丞丁丙 七丑丄丘万一业丏一() { }

	internal virtual void 三丄丕丟丕三业丞丝() { }

	internal void 上丌下丈东丟一丟丞() { }

	[CompilerGenerated]
	internal static void 上且丂丟不丈丈丄一(Action<SequentialProgressCellView> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal static void 丒丙丛丂丝下丄一一(Action<SequentialProgressCellView> 丞丟丟上七丗不下丐) { }

	internal SequentialProgressView 世丏丅世丞丘丙专丞() { }

	[CompilerGenerated]
	private void 世业与三不业万丗丞(InventoryItemView 丈丞丗丞丞丂世丆丒) { }

	internal virtual void 丙一丈丞上万丑业丝(七世丒丂不万上丅东 丐下丝丁丁丏丆万丁, BaseProgressView 且丘专下丄丝丌丒丝) { }

	[CompilerGenerated]
	internal static void 东一丄一丏丝丛丅丈(Action<SequentialProgressCellView> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal static void 丞七丟丁丛丏业丐不(Action<SequentialProgressCellView> 丞丟丟上七丗不下丐) { }

}
