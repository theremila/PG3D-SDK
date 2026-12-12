//Type is in global namespace

internal sealed class MapProgressCellView : BaseProgressCellView
{
	[CompilerGenerated]
	private static Action<MapProgressCellView> 丈丈丁丕一与丐丞丁; //Field offset: 0x0
	[SerializeField]
	internal Transform pointerPoint; //Field offset: 0x88
	[SerializeField]
	private List<GameObject> enaleIfFirst; //Field offset: 0x90
	[SerializeField]
	private List<GameObject> enaleIfLast; //Field offset: 0x98
	[SerializeField]
	private List<GameObject> enaleIfCool; //Field offset: 0xA0
	[SerializeField]
	private List<GameObject> enableIfPremium; //Field offset: 0xA8
	[SerializeField]
	private List<GameObject> enableIfPremiumBought; //Field offset: 0xB0
	[SerializeField]
	private List<GameObject> disableIfPremiumBought; //Field offset: 0xB8
	[SerializeField]
	private List<InventoryItemView> priceView; //Field offset: 0xC0
	[SerializeField]
	private List<GameObject> bubbleView; //Field offset: 0xC8
	[SerializeField]
	private UILabel bubbleLabel; //Field offset: 0xD0
	[SerializeField]
	private GameObject bubblePremiumButtonView; //Field offset: 0xD8
	[SerializeField]
	private List<GameObject> state_OnMap_LockedByMap; //Field offset: 0xE0
	[SerializeField]
	private List<GameObject> state_OnMap_CanUnlock; //Field offset: 0xE8
	[SerializeField]
	private List<GameObject> state_Reward_LockedByPremium; //Field offset: 0xF0
	[SerializeField]
	private List<GameObject> state_Reward_CanCollect; //Field offset: 0xF8
	[SerializeField]
	private List<GameObject> state_Completed; //Field offset: 0x100
	private 丟丗丞丅且丆丝丟丕 七丐世万丝东与丈丑; //Field offset: 0x108

	internal static event Action<MapProgressCellView> 丈丈丁丕一与丐丞丁
	{
		[CompilerGenerated]
		internal add { } //Length: 215
		[CompilerGenerated]
		internal remove { } //Length: 215
	}

	internal 丟丗丞丅且丆丝丟丕 丄丛丄下丗世与业丕
	{
		internal get { } //Length: 8
	}

	public MapProgressCellView() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public virtual void U_Collect() { }

	public void U_Unlock() { }

	private void 七丆丕丈丈丈丒丑丝(与丙丐丄丟万丏专东 丗丞丏与万业丘专业, 丗丅丗丆丁专上丁丅 东东丒丟丄丗丁丁丑) { }

	private void 丌与与万万丕丕丗专(与丙丐丄丟万丏专东 丗丞丏与万业丘专业) { }

	[CompilerGenerated]
	internal static void 丐与丆丅丕丁丙一且(Action<MapProgressCellView> 丞丟丙丅下万丒丙七) { }

	internal 丟丗丞丅且丆丝丟丕 丐丕丂上丂业丏丆万() { }

	[CompilerGenerated]
	internal static void 丑丆丒丑且丗丑一丛(Action<MapProgressCellView> 丞丟丙丅下万丒丙七) { }

	internal virtual void 丒丁万丄与丕一专丆() { }

	internal virtual void 世丅专与且万丌丗七(与丙丐丄丟万丏专东 丗丞丏与万业丘专业, BaseProgressView 丟丏业三专丆七业丌) { }

}
