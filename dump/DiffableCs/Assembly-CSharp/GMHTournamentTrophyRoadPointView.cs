//Type is in global namespace

internal sealed class GMHTournamentTrophyRoadPointView : EndlessScrollCellDynamic
{
	[CompilerGenerated]
	private static Action<GMHTournamentTrophyRoadPointView> 丙丈丒一丅丟丈丈一; //Field offset: 0x0
	[SerializeField]
	internal GameObject holder; //Field offset: 0x48
	[SerializeField]
	private GameObject brogressBarUI_Holder; //Field offset: 0x50
	[SerializeField]
	private Transform itemViewerParent; //Field offset: 0x58
	[SerializeField]
	private int minWidth; //Field offset: 0x60
	[SerializeField]
	private int noBarWidth; //Field offset: 0x64
	[SerializeField]
	private float onePointWidth; //Field offset: 0x68
	[SerializeField]
	private int noBarEdgePos; //Field offset: 0x6C
	[SerializeField]
	private int normalEdgePos; //Field offset: 0x70
	[SerializeField]
	private GMHTournamentTrophyRoadView roadView; //Field offset: 0x78
	[SerializeField]
	private SimpleProgressBarWithAnimation progressBar; //Field offset: 0x80
	[SerializeField]
	private BarFillPoint barFillPoint; //Field offset: 0x88
	[SerializeField]
	private UILabel addedProgressLabel; //Field offset: 0x90
	[SerializeField]
	private List<UILabel> progressLabels; //Field offset: 0x98
	[SerializeField]
	private List<ItemListUI> reawrdLists; //Field offset: 0xA0
	[SerializeField]
	private List<GameObject> enableIfRewarded; //Field offset: 0xA8
	[SerializeField]
	private List<UILabel> levelLabels; //Field offset: 0xB0
	[SerializeField]
	private List<UISprite> levelSprites; //Field offset: 0xB8
	[SerializeField]
	private List<SimpleTweenePlayer> chekmarkAnimations; //Field offset: 0xC0
	[SerializeField]
	private List<SimpleTweenePlayer> reachedAnimations; //Field offset: 0xC8
	[SerializeField]
	private GameObject leagueReachedAnimation; //Field offset: 0xD0
	[SerializeField]
	private float leagueReachedAnimationTime; //Field offset: 0xD8
	[SerializeField]
	private List<GameObject> type_NoCell; //Field offset: 0xE0
	[SerializeField]
	private List<GameObject> type_BigCell; //Field offset: 0xE8
	[SerializeField]
	private List<GameObject> type_SmallCell; //Field offset: 0xF0
	[SerializeField]
	private List<GameObject> enableIfLastCell; //Field offset: 0xF8
	[SerializeField]
	private List<GameObject> disableIfLastCell; //Field offset: 0x100
	[SerializeField]
	private GMHTournamentTrophyRoadBonusRewardView bonusRewardView; //Field offset: 0x108
	[SerializeField]
	internal Transform edgePoint; //Field offset: 0x110
	[SerializeField]
	internal Transform centerPoint; //Field offset: 0x118
	[SerializeField]
	private PGPlaySound reachedSound; //Field offset: 0x120
	private 丞丆丝丄且与丘上丑 丏丑丞业丑业丕上丝; //Field offset: 0x128
	public Transform progressBarPointer; //Field offset: 0x130
	public List<GameObject> enableOnAnimation; //Field offset: 0x138
	private bool 丏丗下丒丄丟丗丐下; //Field offset: 0x140
	private 丕专万丛且万丘且丐 丒丘丅丑丂丝不丏丐; //Field offset: 0x148

	internal static event Action<GMHTournamentTrophyRoadPointView> 丙丈丒一丅丟丈丈一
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

	public 丕专万丛且万丘且丐 丗七且丆世丙且丏丞
	{
		 get { } //Length: 8
	}

	public GMHTournamentTrophyRoadPointView() { }

	public void AnimateProgressTo(int 丛丙专丆丅下丕与丗, float 七下丂业丈万一业丂) { }

	public int get_AnimatedProgress() { }

	public bool get_BarAnimationInProgress() { }

	public 丕专万丛且万丘且丐 get_PointData() { }

	public float GetDistanceToEndge() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void OnReachPoint(float 丞丟丟上七丗不下丐) { }

	public virtual void OnSelectStateUpdate() { }

	public void PlayReachedAnimation() { }

	public void U_ShowPointInfo() { }

	[CompilerGenerated]
	private void 万下丕丅与三丁丙一() { }

	internal void 三丄丕丟丕三业丞丝() { }

	private void 不丅丄不丟丅三丘丑() { }

	[CompilerGenerated]
	internal static void 世丑丗且丄丟业三上(Action<GMHTournamentTrophyRoadPointView> 丞丟丟上七丗不下丐) { }

	private void 世世业丏丗丘且万不() { }

	internal void 丙一丈丞上万丑业丝(丕专万丛且万丘且丐 丐下业丞丞丏且东万) { }

	[CompilerGenerated]
	internal static void 丞世丈业东下与丙丗(Action<GMHTournamentTrophyRoadPointView> 丞丟丟上七丗不下丐) { }

}
