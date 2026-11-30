//Type is in global namespace

internal sealed class ProgressRoadPointView : EndlessScrollCellDynamic
{
	[CompilerGenerated]
	private static Action<ProgressRoadPointView> 丙丈丒一丅丟丈丈一; //Field offset: 0x0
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
	private bool 丏丗下丒丄丟丗丐下; //Field offset: 0x128
	private 下丕丄丒丄上一丑丒 丒丘丅丑丂丝不丏丐; //Field offset: 0x130

	internal static event Action<ProgressRoadPointView> 丙丈丒一丅丟丈丈一
	{
		[CompilerGenerated]
		internal add { } //Length: 215
		[CompilerGenerated]
		internal remove { } //Length: 215
	}

	public int 丅丘丘下丌丙丞上丘
	{
		 get { } //Length: 166
	}

	public bool 下丅东丛与丄专丌丅
	{
		 get { } //Length: 8
	}

	public 下丕丄丒丄上一丑丒 丗七且丆世丙且丏丞
	{
		 get { } //Length: 8
	}

	public ProgressRoadPointView() { }

	public void AnimateProgressTo(int 丛丙专丆丅下丕与丗, float 七下丂业丈万一业丂) { }

	public int get_AnimatedProgress() { }

	public bool get_BarAnimationInProgress() { }

	public 下丕丄丒丄上一丑丒 get_PointData() { }

	public float GetDistanceToEndge() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void OnReachPoint() { }

	public virtual void OnSelectStateUpdate() { }

	public void PlayReachedAnimation() { }

	public void U_ShowPointInfo() { }

	public void U_ShowVeteranHintPanel() { }

	internal void 三丄丕丟丕三业丞丝() { }

	private void 不丅丄不丟丅三丘丑() { }

	[CompilerGenerated]
	internal static void 世丑丗且丄丟业三上(Action<ProgressRoadPointView> 丞丟丟上七丗不下丐) { }

	internal void 丙一丈丞上万丑业丝(下丕丄丒丄上一丑丒 丐下业丞丞丏且东万) { }

	[CompilerGenerated]
	internal static void 丞世丈业东下与丙丗(Action<ProgressRoadPointView> 丞丟丟上七丗不下丐) { }

}
