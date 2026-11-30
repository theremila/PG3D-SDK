namespace PGCompany.GameModeHub;

internal sealed class GMHMainView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<上一七丟且丗丟世丗, Boolean> <>9__87_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 东丒丂丙丈丝丝七丙(上一七丟且丗丟世丗 x) { }

	}

	public struct 丄丑丄丂丞下丄丅不
	{
		internal string 专丄一丗万上丒业丈; //Field offset: 0x0
		internal string 丐丅东东丝丆丁丟一; //Field offset: 0x8
		internal string 上丂丆丛与丏与与万; //Field offset: 0x10
		internal bool 丁丌东丐与一三下丞; //Field offset: 0x18
		internal string 三丞丈一丆丙丐丒下; //Field offset: 0x20

		internal bool 世七世与丁丛且与丁() { }

	}

	internal static GMHMainView 下万丝丛业丁一丕丁; //Field offset: 0x0
	[CompilerGenerated]
	private static bool <丙丅东丒业不丛三丌>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static Action<上一七丟且丗丟世丗> 丏丁万与丁三丆丘丒; //Field offset: 0x10
	[CompilerGenerated]
	private static Action<且丟不丝丐业东丘不> 丏丏丞不七七丝一七; //Field offset: 0x18
	[CompilerGenerated]
	private static Action<上一七丟且丗丟世丗, 且丟不丝丐业东丘不, 不丕丏丞世七东丁丘> 三丏丘丄一丑丒下丑; //Field offset: 0x20
	private static 丄丑丄丂丞下丄丅不 且丈且与丈业丅丈丅; //Field offset: 0x28
	[SerializeField]
	private GMHCustomViewLoader customViewLoader; //Field offset: 0x50
	[SerializeField]
	private GMHCategorySelector categorySelector; //Field offset: 0x58
	[SerializeField]
	private GMHModeMapSelector modeMapSelector; //Field offset: 0x60
	[SerializeField]
	private UILabel backButtonLabel; //Field offset: 0x68
	[SerializeField]
	private GameObject bottomButtonsHolder; //Field offset: 0x70
	[SerializeField]
	private GameObject buttonBattle; //Field offset: 0x78
	[SerializeField]
	private GameObject buttonSolo; //Field offset: 0x80
	[SerializeField]
	private GameObject buttonTeam; //Field offset: 0x88
	[SerializeField]
	private GameObject buttonDetails; //Field offset: 0x90
	[SerializeField]
	private GameObject buttonParty; //Field offset: 0x98
	[SerializeField]
	private GameObject buttonPrivate; //Field offset: 0xA0
	[SerializeField]
	private lockedOnProgressUI lockedOnProgressUIParty; //Field offset: 0xA8
	[SerializeField]
	private lockedOnProgressUI lockedOnProgressUIPrivate; //Field offset: 0xB0
	[SerializeField]
	private List<GameObject> lockedByBundle; //Field offset: 0xB8
	[SerializeField]
	private ConnectScenePanelEventHint connectScenePanelEventHint; //Field offset: 0xC0
	[SerializeField]
	private ConnectScenePanelModeInfo connectScenePanelModeInfo; //Field offset: 0xC8
	[SerializeField]
	private GameObject gameObjectHolder; //Field offset: 0xD0
	[SerializeField]
	private BoxCollider panelBoxCollider; //Field offset: 0xD8
	[SerializeField]
	private GMHModeRewardsView gmhModeRewardsView; //Field offset: 0xE0
	[SerializeField]
	private Transform startMiniGameScreenParent; //Field offset: 0xE8
	[SerializeField]
	private List<UIRect> rectsToUpdate; //Field offset: 0xF0
	[SerializeField]
	private GMHSetupOnXpChange setupOnXpChange; //Field offset: 0xF8
	[SerializeField]
	private float messageTime; //Field offset: 0x100
	private StartMiniGameGuiController 丁上丝不丌丏丕下一; //Field offset: 0x108
	internal bool 丌上丂世丅丄丌下七; //Field offset: 0x110
	internal bool 世丘丛丕丕丈丞业专; //Field offset: 0x111
	internal ConnectionControl 丑三丄三丘与丗世业; //Field offset: 0x118
	private List<上一七丟且丗丟世丗> 业丈丅丌丟丄专丐丁; //Field offset: 0x120
	private 上一七丟且丗丟世丗 丂且丕丟万丕业丟业; //Field offset: 0x128
	private 且丟不丝丐业东丘不 与不丝丌东三丞丞丅; //Field offset: 0x130
	private 不丕丏丞世七东丁丘 业东丛丏丐丞丈万丙; //Field offset: 0x138
	private IDisposable 丁丌业丌万丌丗丗丑; //Field offset: 0x140
	public Transform dungeonWindowParent; //Field offset: 0x148
	public Transform dungeonNoModulesWindowParent; //Field offset: 0x150
	internal DungeonWindowUI 丗丛上丕丆下下丌丕; //Field offset: 0x158
	internal DungeonNoModulesWindowUI 丂世世与一丐上丏丁; //Field offset: 0x160
	private IDisposable 东丈丏七丅丄且丙三; //Field offset: 0x168
	private Nullable<Int32> 丟丌业丘丕丌东专丝; //Field offset: 0x170

	internal static event Action<上一七丟且丗丟世丗, 且丟不丝丐业东丘不, 不丕丏丞世七东丁丘> 三丏丘丄一丑丒下丑
	{
		[CompilerGenerated]
		internal add { } //Length: 223
		[CompilerGenerated]
		internal remove { } //Length: 223
	}

	internal static event Action<上一七丟且丗丟世丗> 丏丁万与丁三丆丘丒
	{
		[CompilerGenerated]
		internal add { } //Length: 223
		[CompilerGenerated]
		internal remove { } //Length: 223
	}

	internal static event Action<且丟不丝丐业东丘不> 丏丏丞不七七丝一七
	{
		[CompilerGenerated]
		internal add { } //Length: 223
		[CompilerGenerated]
		internal remove { } //Length: 223
	}

	private static bool 七与丂丄丞丟丘一丑
	{
		private get { } //Length: 91
	}

	internal 且丟不丝丐业东丘不 丆业丐丗丗七丒丝万
	{
		internal get { } //Length: 8
	}

	internal 不丕丏丞世七东丁丘 丈丑且丘丐万丂丛下
	{
		internal get { } //Length: 8
	}

	internal GameObject 三不东丄丞与东世七
	{
		internal get { } //Length: 8
	}

	internal GameObject 丒丌丏业专丄丈不丗
	{
		internal get { } //Length: 8
	}

	internal MiniPoolGroup 专七丝丂下下丒上三
	{
		internal get { } //Length: 27
	}

	internal static bool 丕丆上且上三丈丌丈
	{
		[CompilerGenerated]
		internal get { } //Length: 55
		[CompilerGenerated]
		private set { } //Length: 60
	}

	internal GameObject 世丐丛与三万丆丂世
	{
		internal get { } //Length: 5
	}

	internal 上一七丟且丗丟世丗 业一不丏丁一丕丁丏
	{
		internal get { } //Length: 8
	}

	internal StartMiniGameGuiController 丛世丆且丝丌上下丁
	{
		internal get { } //Length: 8
	}

	internal GMHCustomViewLoader 丛世不丆丘丅丅一东
	{
		internal get { } //Length: 5
	}

	public GMHMainView() { }

	private void Awake() { }

	public void GoCompetitionRequest() { }

	public void ModeChallengesRequest() { }

	public void ModeInfoRequest() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void ShowMessage(string 七丗不下丒七七业丐) { }

	public void U_BackRequest() { }

	public void U_BattleRequest() { }

	public void U_DetailsRequest() { }

	public void U_GoToArmory() { }

	public void U_PartyRequest() { }

	public void U_PrivateRequest() { }

	public void U_SoloRequest() { }

	public void U_TeamRequest() { }

	private void 丁丒丕下丛丂且丈丕() { }

	internal GameObject 丂不丘丞丗丅丕上与() { }

	[CompilerGenerated]
	private static void 丂世丞七一丞丘世丈(bool 丞丟丟上七丗不下丐) { }

	private void 丂丘丟东丟七丘丂七(丝丈丑丑丈三丗上三 丁七丝丌丞三丕七丏) { }

	internal void 丂丟丒丆丂与一丘丁() { }

	internal static void 七丁丁丐丟丏丏丏丟(丄丑丄丂丞下丄丅不 丑丆专丗丝丙一丝业) { }

	internal void 七业东丝业与丐丛专(丟上丟丞丈丌丅丗且 丁丟万下上丗丌丈丘) { }

	internal bool 丄丂丝下不丆丘丈丝() { }

	private void 丅丕丑三丕丒丆丐且(bool 丗丁丈丒丕三丗东丅) { }

	internal void 丆丆丐业丂丛业丆与(FilterMaps 丛丘丑丈丅丞丈下丘, 丆丛丅业丕丆丛一丁 不三丑下七与丌一与, CategoryNames 丞丑丆丐三丑万三丟, bool 专不丌万七丈丗丗不 = false) { }

	private void 万丁七且万丙下丆丐() { }

	internal 且丟不丝丐业东丘不 丈丄丞上丑丑丕丒丛() { }

	private void 三丄丕丟丕三业丞丝() { }

	private bool 三丒且丕丙丒丑丌丄() { }

	private static Tuple<上一七丟且丗丟世丗, 且丟不丝丐业东丘不, 不丕丏丞世七东丁丘> 三丙东丕三丏丗不下(丄丑丄丂丞下丄丅不 丝丏七一丅上与丙丂) { }

	[CompilerGenerated]
	internal static void 上世丄丐丆且一不东(Action<上一七丟且丗丟世丗> 丞丟丟上七丗不下丐) { }

	internal void 下丂三下下东下丝万() { }

	internal GameObject 下丏丆丙一下东一三() { }

	[CompilerGenerated]
	internal static void 下丏与丏世丕丘丐丘(Action<上一七丟且丗丟世丗, 且丟不丝丐业东丘不, 不丕丏丞世七东丁丘> 丞丟丟上七丗不下丐) { }

	private void 下丗丆专与丏丏丘上(专丟丝且丅东丈一丂 丝丆丒丝丁丕七三专) { }

	[CompilerGenerated]
	internal static void 丌丞丂下业丗丏丐七(Action<且丟不丝丐业东丘不> 丞丟丟上七丗不下丐) { }

	private void 不且丆丞世与世世三(丂丐丒专丗不丛不不 丟丙丗三丝业上丕丏) { }

	internal void 不且丏丆不丆丄丄东(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	internal GMHCustomViewLoader 不丛丈丏丌不丕丗上() { }

	private void 与丐丅丝业丒丕丐丛() { }

	internal void 丐丗丅丞丗世丂丝丏(业与东丞七丛万且丝 与丗不丐专丁丏丏丝) { }

	private void 丒丁且丈下丙七不丐() { }

	internal void 丒不三丞七且丛丑丒() { }

	internal void 且丂丗丗丛七一专丆() { }

	internal 上一七丟且丗丟世丗 且丅上丛一丁万不丌() { }

	private void 且丈丄丂三一一世丟() { }

	internal void 且丞上丞丅上丅丂丘() { }

	private static bool 丕丙业万丒世丌上丗() { }

	internal void 丕丟万业下丗丁丟不() { }

	internal GameObject 世丌上丒一丘七丐丂() { }

	private void 丘与世专专万万丒丁(丝丈丑丑丈三丗上三 且丄丐丄丒丌东丙万) { }

	internal void 丙一丈丞上万丑业丝(丄丑丄丂丞下丄丅不 丝丏七一丅上与丙丂, bool 丄丝丝丄丈丂丂丏上 = false) { }

	private void 丙丙丝且丘不丒丗三() { }

	internal void 丙丙丝且丘不丒丗三(int 且丌丝丄万且丂万且) { }

	internal void 丙丛丝七丗丁东下丗(不丕丏丞世七东丁丘 东丂三丑不东一丛丙) { }

	internal MiniPoolGroup 业丈丒丄丌丈且业世() { }

	internal void 业丐丑丛丈丙丆丁且(丗丂与东丘丌丑丞丆 丕丂丗丐东丘不上丕) { }

	[CompilerGenerated]
	internal static void 业丕且丟东东世不丈(Action<上一七丟且丗丟世丗> 丞丟丟上七丗不下丐) { }

	private bool 丛与世丞丗丁丈丞万() { }

	private void 丛丙丆丅三业一丈丕() { }

	[CompilerGenerated]
	internal static void 东丌世七丙丄丛丛丏(Action<上一七丟且丗丟世丗, 且丟不丝丐业东丘不, 不丕丏丞世七东丁丘> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal static void 东丏丛丏丟不一下丐(Action<且丟不丝丐业东丘不> 丞丟丟上七丗不下丐) { }

	private void 丝丅丌丅世世东丒丛() { }

	internal StartMiniGameGuiController 丝东丘丟七专丅丈丝() { }

	internal 不丕丏丞世七东丁丘 丞丆丙上丐下丏丙丙() { }

	internal void 丞万丑丁丗丏且丞丞(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	[CompilerGenerated]
	internal static bool 丞三丌丆世丘且丆丗() { }

	private void 丞丌丗丐上不丙专丁() { }

	private void 丟世丌丈专上丂丟丅() { }

}
