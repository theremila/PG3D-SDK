//Type is in global namespace

public class MapEventWindowUI : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<MapEventRewardItem, Boolean> <>9__78_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 丐丂丈业丄丕与东且(MapEventRewardItem x) { }

	}

	public static bool EnableState; //Field offset: 0x0
	[Header("Parametrs")]
	[SerializeField]
	internal bool IsRatingWindow; //Field offset: 0x50
	[SerializeField]
	internal ButtonHandler ButtonHandlerExitWindow; //Field offset: 0x58
	[SerializeField]
	internal ButtonHandler ButtonHandlerExitWindowAlt; //Field offset: 0x60
	[SerializeField]
	internal UIButton UIButtonToBattle; //Field offset: 0x68
	[SerializeField]
	private UIButton UIButtonSearch; //Field offset: 0x70
	[Header("Maybe null")]
	[SerializeField]
	internal UILabel TrophiesMultiper; //Field offset: 0x78
	public UILabel[] eventNameLabel; //Field offset: 0x80
	public UILabel eventEndLabel; //Field offset: 0x88
	public UILabel eventDescriptionLabel; //Field offset: 0x90
	public UILabel[] modeNameLabel; //Field offset: 0x98
	[SerializeField]
	internal GameObject GetRewardLabel; //Field offset: 0xA0
	public UITable rewardTable; //Field offset: 0xA8
	public UIGrid modifiersGrid; //Field offset: 0xB0
	public MapEventModifItem[] modifItems; //Field offset: 0xB8
	public MapEventRewardItem[] rewardItems; //Field offset: 0xC0
	public GameObject rewardItemsHolder; //Field offset: 0xC8
	public GameObject rewardBGTriple; //Field offset: 0xD0
	public GameObject rewardBGDouble; //Field offset: 0xD8
	public UITexture eventPicture; //Field offset: 0xE0
	public UILabel[] mapNameLabels; //Field offset: 0xE8
	public GameObject specialReward; //Field offset: 0xF0
	public UILabel attemptsLeftLabel; //Field offset: 0xF8
	public UILabel specalRewardDescription; //Field offset: 0x100
	public UILabel specalRewardTimer; //Field offset: 0x108
	public UIBasicSprite specialRewardIcon; //Field offset: 0x110
	public GameObject specialRewardBoosterHolder; //Field offset: 0x118
	public UILabel specialRewardBoosterLabel; //Field offset: 0x120
	public GameObject noPenalty; //Field offset: 0x128
	public UILabel specialRewardCount; //Field offset: 0x130
	public GameObject specialRewardCountContainer; //Field offset: 0x138
	public GameObject specialRewardGem; //Field offset: 0x140
	public GameObject specialRewardTemplateEventCurrency; //Field offset: 0x148
	public UITable specialRewardTable; //Field offset: 0x150
	public UISprite specialRewardGear; //Field offset: 0x158
	public GameObject specialRewardCheckmark; //Field offset: 0x160
	public UISprite specialProgress; //Field offset: 0x168
	public ButtonHandler specialItemBtn; //Field offset: 0x170
	public GameObject rateButton; //Field offset: 0x178
	public MapEventSettingPanel settingPanel; //Field offset: 0x180
	public GameObject modifiersContainer; //Field offset: 0x188
	public MapEventWindowRate rateWindow; //Field offset: 0x190
	public ButtonHandler rateCloseBtn; //Field offset: 0x198
	public GameObject noRateIcon; //Field offset: 0x1A0
	public GameObject dislikeRateIcon; //Field offset: 0x1A8
	public GameObject likeRateIcon; //Field offset: 0x1B0
	public GameObject progressSeparator; //Field offset: 0x1B8
	public GameObject progressSeparatorContainer; //Field offset: 0x1C0
	private List<GameObject> 丗世七丟丝丘丝丝丞; //Field offset: 0x1C8
	private 世不上丒丈丅三丄丛 丝下丕丕上丌上七七; //Field offset: 0x1D0
	private OfferItem 丝东丕东丅东三世上; //Field offset: 0x1D8
	private bool 丆业丂丂丝专一丁丑; //Field offset: 0x1E0
	private bool 丟丈丒专一丙丙且丗; //Field offset: 0x1E1
	[SerializeField]
	private GameObject _brawlSettings; //Field offset: 0x1E8
	[SerializeField]
	private UISprite _brawlIcon; //Field offset: 0x1F0
	[SerializeField]
	private UILabel _brawlLable; //Field offset: 0x1F8
	[SerializeField]
	private GameObject iconTeamDuel; //Field offset: 0x200
	[SerializeField]
	private GameObject iconDuel; //Field offset: 0x208
	[SerializeField]
	private GameObject iconTeamFight; //Field offset: 0x210
	[SerializeField]
	private GameObject iconDeathmatch; //Field offset: 0x218
	[SerializeField]
	private GameObject iconFlagCapture; //Field offset: 0x220
	[SerializeField]
	private GameObject iconCapturePoints; //Field offset: 0x228
	private GameEventExtendedEventInfoView 丑不丏专丒专丛万不; //Field offset: 0x230
	[SerializeField]
	private UILabel SizeMapLabel; //Field offset: 0x238
	[SerializeField]
	private UILabel NeedReequipLabel; //Field offset: 0x240
	[SerializeField]
	private UILabel EquipmentLabel; //Field offset: 0x248
	[SerializeField]
	private GameObject TouchToCloseLabel; //Field offset: 0x250
	[SerializeField]
	private UILabel NoSpecialConditions; //Field offset: 0x258
	private List<三丞丙丒丐丐丛世一> 丟下丕丆丅丕丟世丕; //Field offset: 0x260
	private bool 七上万一业业丐一世; //Field offset: 0x268
	private bool 东七丗丌东丆丌世丁; //Field offset: 0x269
	private IDisposable 业丆丒一丕丝专丒七; //Field offset: 0x270
	private IDisposable 丞三丝三丕不世丐世; //Field offset: 0x278

	private GameEventExtendedEventInfoView 万丐三七一业丌一上
	{
		private get { } //Length: 375
	}

	public MapEventWindowUI() { }

	private void Awake() { }

	public void GoBattleBtnPressed() { }

	public void HandleRateButtonClick() { }

	public void HideModificatorsInfo() { }

	private void LateUpdate() { }

	private void OnDisable() { }

	public void OpenModificatorsInfo() { }

	private void Update() { }

	public void UpdateEquipLabelStatus() { }

	private void 丁专丗丞丟丐丘专东() { }

	private void 丁丘丆丁业且丅丟业(int 东三丑丗丟丟丑丘与, 三丞丙丒丐丐丛世一 丁且上与东七丐丒丄, KeyValuePair<CategoryNames, Single> 丘专丅三丝丞世丒丄) { }

	private void 丄丁丝丕丗丝上万丗() { }

	private void 丈万一丆丄丂丐一丆() { }

	internal void 丈丘丗业业丘丕丘丝(Nullable<且且三丂东且不丘七> 且一与丗丕丌丒丘丌) { }

	private void 上丘万丄专丙且下丗(丕丈丁丌丌丂东丆世 三丕丝丈丞丟丞丂与) { }

	private void 上业丗丗丘三丁丞丟(int 东三丑丗丟丟丑丘与, 丕丈丁丌丌丂东丆世 与丟丒下上世丒丗上) { }

	[CompilerGenerated]
	private void 丏丄丒丒丑丞业丕万(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	private void 丏丅七万丛丏丘世丄() { }

	internal void 丐且世万丏世丘一丌(世不上丒丈丅三丄丛 丝下丕丕上丌上七七, bool 一丅丘丛丆丛丐与丕) { }

	private void 丒丈七丞丈上与丟丁(bool 丗与七丏丝丄丙上丅) { }

	private void 专丏东上丗业万丏丗() { }

	private GameEventExtendedEventInfoView 专丟丘不业专丁万丅() { }

	[CompilerGenerated]
	private void 且丐东东丌丈下丘七(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	private void 丕丞七世丑丝丗丌丄() { }

	private void 丙业且丗与丛专丕丕() { }

	private void 业丘与丅业丐丟丄与() { }

	internal void 丛丁丈丂丝丛上丙丒() { }

	private void 丛丙丝丟丏东丘丄三(丙丁丁丗丌丗丁丘丝 丑且丁世丙下七丏丝) { }

	private void 丝丁丒丅上东东丐东(int 东三丑丗丟丟丑丘与, 三丞丙丒丐丐丛世一 丁且上与东七丐丒丄) { }

	private void 丝与丟下丕七且丒丛() { }

	private void 丝专丄七丄丗业丈不() { }

}
