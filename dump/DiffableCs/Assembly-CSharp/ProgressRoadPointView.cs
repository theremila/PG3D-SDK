//Type is in global namespace

internal sealed class ProgressRoadPointView : EndlessScrollCellDynamic
{
	[CompilerGenerated]
	private static Action<ProgressRoadPointView> 丂丗丝东丆丏丁丏七; //Field offset: 0x0
	[SerializeField]
	internal GameObject holder; //Field offset: 0x48
	[SerializeField]
	private GameObject mainUI_Holder; //Field offset: 0x50
	[SerializeField]
	private GameObject brogressBarUI_Holder; //Field offset: 0x58
	[SerializeField]
	private int normalWidth; //Field offset: 0x60
	[SerializeField]
	private int noBarAdditionalWidth; //Field offset: 0x64
	[SerializeField]
	private int normalEdgePos; //Field offset: 0x68
	[SerializeField]
	private int veteranEdgePos; //Field offset: 0x6C
	[SerializeField]
	private ProgressRoadPointLevelView levelView; //Field offset: 0x70
	[SerializeField]
	private GameObject newLevelView; //Field offset: 0x78
	[SerializeField]
	private ProgressRoadPointNewContentView contentView; //Field offset: 0x80
	[SerializeField]
	private ProgressRoadPointNewItemsView itemsView; //Field offset: 0x88
	[SerializeField]
	private ProgressRoadPointRewardsView rewardsView; //Field offset: 0x90
	[SerializeField]
	private GameObject veteranChestPoint; //Field offset: 0x98
	[SerializeField]
	private InventoryItemView veteranLootBoxView; //Field offset: 0xA0
	[SerializeField]
	private List<GameObject> enableIfContainNewItems; //Field offset: 0xA8
	[SerializeField]
	private List<GameObject> enableIfContainRewards; //Field offset: 0xB0
	[SerializeField]
	private WidgetLayout contentViewsLayout; //Field offset: 0xB8
	[SerializeField]
	private ProgressRoadView roadView; //Field offset: 0xC0
	[SerializeField]
	private UILabel summXpLabel; //Field offset: 0xC8
	[SerializeField]
	private SimpleProgressBarWithAnimation brogressBar; //Field offset: 0xD0
	[SerializeField]
	private BarFillPoint barFillPoint; //Field offset: 0xD8
	[SerializeField]
	private UILabel addedProgressLabel; //Field offset: 0xE0
	[SerializeField]
	private SimpleTweenePlayer chekmarkAnimation; //Field offset: 0xE8
	[SerializeField]
	private SimpleTweenePlayer reachedAnimation; //Field offset: 0xF0
	[SerializeField]
	internal Transform edgePoint; //Field offset: 0xF8
	[SerializeField]
	internal Transform centerPoint; //Field offset: 0x100
	[SerializeField]
	private PGPlaySound reachedSound; //Field offset: 0x108
	[SerializeField]
	private PGPlaySound reachedLevelSound; //Field offset: 0x110
	public Transform progressBarPointer; //Field offset: 0x118
	public List<GameObject> enableOnAnimation; //Field offset: 0x120
	private bool 与一丈专下三丏专下; //Field offset: 0x128
	private 丕七世丏万丙丅与丐 丂丐丙丛业七且七丄; //Field offset: 0x130

	internal static event Action<ProgressRoadPointView> 丂丗丝东丆丏丁丏七
	{
		[CompilerGenerated]
		internal add { } //Length: 215
		[CompilerGenerated]
		internal remove { } //Length: 215
	}

	public bool 三与东丄丄专三丛业
	{
		 get { } //Length: 8
	}

	public int 下业丑丈丁丌丂且丝
	{
		 get { } //Length: 166
	}

	public 丕七世丏万丙丅与丐 丘丗丏丕丐下丝且七
	{
		 get { } //Length: 8
	}

	public ProgressRoadPointView() { }

	public void AnimateProgressTo(int 丑丆丈丑专丈与丝丒, float 丕丐丗且世丘不且三) { }

	public int get_AnimatedProgress() { }

	public bool get_BarAnimationInProgress() { }

	public 丕七世丏万丙丅与丐 get_PointData() { }

	public float GetDistanceToEndge() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void OnReachPoint() { }

	public virtual void OnSelectStateUpdate() { }

	public void PlayReachedAnimation() { }

	public void U_ShowPointInfo() { }

	public void U_ShowVeteranHintPanel() { }

	private void 三三世丛上东一丙上() { }

	[CompilerGenerated]
	internal static void 丏上且世一丐丝丄七(Action<ProgressRoadPointView> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal static void 丐丑丅丘世下与上上(Action<ProgressRoadPointView> 丞丟丙丅下万丒丙七) { }

	internal void 丒丁万丄与丕一专丆() { }

	internal void 世丅专与且万丌丗七(丕七世丏万丙丅与丐 丞丈且一与丌且丝业) { }

}
