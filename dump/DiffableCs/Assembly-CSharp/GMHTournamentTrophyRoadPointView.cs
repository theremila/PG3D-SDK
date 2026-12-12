//Type is in global namespace

internal sealed class GMHTournamentTrophyRoadPointView : EndlessScrollCellDynamic
{
	[CompilerGenerated]
	private static Action<GMHTournamentTrophyRoadPointView> 丂丗丝东丆丏丁丏七; //Field offset: 0x0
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
	private 丁上不丐一丆丆丆且 丅一世丈丌丝丛丏一; //Field offset: 0x128
	public Transform progressBarPointer; //Field offset: 0x130
	public List<GameObject> enableOnAnimation; //Field offset: 0x138
	private bool 与一丈专下三丏专下; //Field offset: 0x140
	private 万丒不丄七丌世丂丕 丂丐丙丛业七且七丄; //Field offset: 0x148

	internal static event Action<GMHTournamentTrophyRoadPointView> 丂丗丝东丆丏丁丏七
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

	public 万丒不丄七丌世丂丕 丘丗丏丕丐下丝且七
	{
		 get { } //Length: 8
	}

	public GMHTournamentTrophyRoadPointView() { }

	public void AnimateProgressTo(int 丑丆丈丑专丈与丝丒, float 丕丐丗且世丘不且三) { }

	public int get_AnimatedProgress() { }

	public bool get_BarAnimationInProgress() { }

	public 万丒不丄七丌世丂丕 get_PointData() { }

	public float GetDistanceToEndge() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void OnReachPoint(float 丞丟丙丅下万丒丙七) { }

	public virtual void OnSelectStateUpdate() { }

	public void PlayReachedAnimation() { }

	public void U_ShowPointInfo() { }

	private void 一且业丛七丘丞业东() { }

	private void 三三世丛上东一丙上() { }

	[CompilerGenerated]
	internal static void 丏上且世一丐丝丄七(Action<GMHTournamentTrophyRoadPointView> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal static void 丐丑丅丘世下与上上(Action<GMHTournamentTrophyRoadPointView> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	private void 丑丌丟丈与上丟丙丐() { }

	internal void 丒丁万丄与丕一专丆() { }

	internal void 世丅专与且万丌丗七(万丒不丄七丌世丂丕 丞丈且一与丌且丝业) { }

}
