namespace PGCompany.GameModeHub;

internal sealed class GMHMainView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<下丕丈与丅且东丄丟, Boolean> <>9__87_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 丝三且七丞丆丟万丄(下丕丈与丅且东丄丟 x) { }

	}

	public struct 丐下丐丒专丘丄丁丒
	{
		internal string 丄上东丙七丏与七丅; //Field offset: 0x0
		internal string 丏丏丞丐丑东丅三与; //Field offset: 0x8
		internal string 丛丁且丂世丑丌上与; //Field offset: 0x10
		internal bool 丅世上与且丒世丏丝; //Field offset: 0x18
		internal string 七丗七丝万世下丗丛; //Field offset: 0x20

		internal bool 万丅不丟丄业七东丄() { }

	}

	internal static GMHMainView 上业三三专丝世业世; //Field offset: 0x0
	[CompilerGenerated]
	private static bool <丁丆世丟七丐三丌丄>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static Action<下丕丈与丅且东丄丟> 万丏丝丐丕丐丈丅丁; //Field offset: 0x10
	[CompilerGenerated]
	private static Action<三丅丈业丁专丟丟丄> 丛世丑丄不丌一万不; //Field offset: 0x18
	[CompilerGenerated]
	private static Action<下丕丈与丅且东丄丟, 三丅丈业丁专丟丟丄, 丒下一世丗丕与丅万> 专丅世丟一丟丅丝丈; //Field offset: 0x20
	private static 丐下丐丒专丘丄丁丒 世丆一丒丈丌丑丐上; //Field offset: 0x28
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
	private StartMiniGameGuiController 丌丕丈一与丌丘丘丙; //Field offset: 0x108
	internal bool 丗不丐丙丗丂丈丌丒; //Field offset: 0x110
	internal bool 丟丞丈丕丅丘丘丄丈; //Field offset: 0x111
	internal ConnectionControl 世东丒丟万丅丑丆丆; //Field offset: 0x118
	private List<下丕丈与丅且东丄丟> 丘丟与丛七丒丗七东; //Field offset: 0x120
	private 下丕丈与丅且东丄丟 且丐丅一丞丟丞丕丆; //Field offset: 0x128
	private 三丅丈业丁专丟丟丄 一业丟世三三丏丟丄; //Field offset: 0x130
	private 丒下一世丗丕与丅万 丂专七丒丅丅丏上丟; //Field offset: 0x138
	private IDisposable 丆丆丙丆东丏丑上丗; //Field offset: 0x140
	public Transform dungeonWindowParent; //Field offset: 0x148
	public Transform dungeonNoModulesWindowParent; //Field offset: 0x150
	internal DungeonWindowUI 与专丟丁丄万世世丝; //Field offset: 0x158
	internal DungeonNoModulesWindowUI 下与不下世丈东丕丘; //Field offset: 0x160
	private IDisposable 丙业一世丛丟且丑东; //Field offset: 0x168
	private Nullable<Int32> 丒专下东与丛丝丂东; //Field offset: 0x170

	internal static event Action<下丕丈与丅且东丄丟> 万丏丝丐丕丐丈丅丁
	{
		[CompilerGenerated]
		internal add { } //Length: 223
		[CompilerGenerated]
		internal remove { } //Length: 223
	}

	internal static event Action<下丕丈与丅且东丄丟, 三丅丈业丁专丟丟丄, 丒下一世丗丕与丅万> 专丅世丟一丟丅丝丈
	{
		[CompilerGenerated]
		internal add { } //Length: 223
		[CompilerGenerated]
		internal remove { } //Length: 223
	}

	internal static event Action<三丅丈业丁专丟丟丄> 丛世丑丄不丌一万不
	{
		[CompilerGenerated]
		internal add { } //Length: 223
		[CompilerGenerated]
		internal remove { } //Length: 223
	}

	internal GameObject 一丗世丏且丂世丑且
	{
		internal get { } //Length: 8
	}

	internal GMHCustomViewLoader 丂丐丆丘专丆且丁万
	{
		internal get { } //Length: 5
	}

	internal static bool 丂世丅丂丈丕丝丐七
	{
		[CompilerGenerated]
		internal get { } //Length: 55
		[CompilerGenerated]
		private set { } //Length: 60
	}

	internal StartMiniGameGuiController 丈丘丟丆丙不丛上万
	{
		internal get { } //Length: 8
	}

	internal GameObject 三丅东丅不丘丘丗丛
	{
		internal get { } //Length: 8
	}

	internal MiniPoolGroup 上丕世丞七丞丈万丁
	{
		internal get { } //Length: 27
	}

	internal GameObject 与七下丅丟万丏丄丁
	{
		internal get { } //Length: 5
	}

	private static bool 丑丂丗世丂世世丗万
	{
		private get { } //Length: 91
	}

	internal 丒下一世丗丕与丅万 且丙与丛下专万丒丘
	{
		internal get { } //Length: 8
	}

	internal 三丅丈业丁专丟丟丄 丕丝丕东世丆丛丐丙
	{
		internal get { } //Length: 8
	}

	internal 下丕丈与丅且东丄丟 业丐与丝三与且业专
	{
		internal get { } //Length: 8
	}

	public GMHMainView() { }

	private void Awake() { }

	public void GoCompetitionRequest() { }

	public void ModeChallengesRequest() { }

	public void ModeInfoRequest() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void ShowMessage(string 丟东东丟丗丛丝世丐) { }

	public void U_BackRequest() { }

	public void U_BattleRequest() { }

	public void U_DetailsRequest() { }

	public void U_GoToArmory() { }

	public void U_PartyRequest() { }

	public void U_PrivateRequest() { }

	public void U_SoloRequest() { }

	public void U_TeamRequest() { }

	private void 一东丌丆丁丈业万业(万丌丘丂三与丒不丂 丕世上丌丆丌丑丆且) { }

	private void 一丞丑丘丕丞下丙丞() { }

	private void 丁业上一丅丟业上丂(世不上丒丈丅三丄丛 丝下丕丕上丌上七七) { }

	private void 丂三且丛丆丅丞丗一() { }

	private void 丂下丈上世业丝丟丕(bool 丒丕三丗七且丑丄且) { }

	internal void 七丄丙丄丌丑丐丙不() { }

	[CompilerGenerated]
	internal static void 丄丞东一丟专世下丁(Action<三丅丈业丁专丟丟丄> 丞丟丙丅下万丒丙七) { }

	private void 丅丐丌丐丕丆上丙专(丝丁丐世上丟下丁丙 丅丒丅丆上不丄与万) { }

	[CompilerGenerated]
	private static void 丅丒丌与丏丑上丘一(bool 丞丟丙丅下万丒丙七) { }

	private bool 丆丈丌丟丄丗丗丄丗() { }

	private void 丆丈丏丗丛丙不万丂() { }

	internal void 丆丈丏丗丛丙不万丂(int 丗业丙三专三丘丐丁) { }

	private void 丆丗世东丌丞丗丅下() { }

	private void 丆且丟不丘万专下丌() { }

	internal StartMiniGameGuiController 丆丟丌丞丁丆丂丌丒() { }

	private void 万丏下一下丛不丏专() { }

	internal void 丈丁丗万丝丘丝丟丘(与丁东一丛丕不丄丞 丕丙丞丑丌丑丁且丐) { }

	internal static void 上丆丅丅丕一上丗丗(丐下丐丒专丘丄丁丒 万丈且不世业不丌丕) { }

	[CompilerGenerated]
	internal static void 上丒丗丗专丈上丅上(Action<下丕丈与丅且东丄丟> 丞丟丙丅下万丒丙七) { }

	internal GameObject 上丛东丁东丆丏且一() { }

	private void 丌丗业业丗丘上丒丘() { }

	private static bool 不万丕丘世丙丏丗丘() { }

	internal void 与上东世丘万丈丄不() { }

	internal void 与业丟丌与丈丁业丝(FilterMaps 且丒专万丄丕丙世丈, 丄万丈世丄业丂丅与 下丌丝丙三丝业且丙, CategoryNames 丒丟丝一丛丂丄丝丘, bool 丙一丝丈丘东业丂万 = false) { }

	internal GameObject 丏丅东丆东丗专丐丅() { }

	internal void 丏世三东丄丙七丁万() { }

	internal void 丏丝丙丘丞丆上丁丙(丒下一世丗丕与丅万 丐且丈丑丏丌专丂不) { }

	internal void 丐万丑不丂丈丈丄丏(丝丄丑一且丘丞丕丄 丕业与丁丑丅丛不丘) { }

	internal 丒下一世丗丕与丅万 丑丆东上丏丑与丅专() { }

	internal GameObject 丑丏上不世丘与且三() { }

	private void 丒丁万丄与丕一专丆() { }

	internal void 丒丌丄上丐万东丟丌() { }

	internal void 专丄三一不专丒不不() { }

	internal 下丕丈与丅且东丄丟 专丑专丂不丟丑且丒() { }

	internal void 丗上丒丝不丄东东丕() { }

	internal GMHCustomViewLoader 且丑下业丞丒丄丘丕() { }

	internal void 且丞丁世丐丄东专下(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	private void 丕丒专丈丁丟业万万() { }

	[CompilerGenerated]
	internal static void 丕丞七丝丅丆丏丛且(Action<下丕丈与丅且东丄丟, 三丅丈业丁专丟丟丄, 丒下一世丗丕与丅万> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal static bool 丕丟与一丗下丅丐丂() { }

	internal void 世丅专与且万丌丗七(丐下丐丒专丘丄丁丒 万一丒三东业丕丑丒, bool 世丆一丈丅丘丙丆丞 = false) { }

	private void 丘且丏三丙三丒丗业() { }

	internal 三丅丈业丁专丟丟丄 丘业上丞专且丌不丟() { }

	internal bool 丘业东上丙且丞丑丈() { }

	private static Tuple<下丕丈与丅且东丄丟, 三丅丈业丁专丟丟丄, 丒下一世丗丕与丅万> 丘丟不万丑丌丟丗丁(丐下丐丒专丘丄丁丒 万一丒三东业丕丑丒) { }

	[CompilerGenerated]
	internal static void 丙东丑丒丏专七丛业(Action<下丕丈与丅且东丄丟, 三丅丈业丁专丟丟丄, 丒下一世丗丕与丅万> 丞丟丙丅下万丒丙七) { }

	internal MiniPoolGroup 业不丒丛丅丞丘丒世() { }

	private void 业世丗一丆上业业丗(万丌丘丂三与丒不丂 丂丑三下万三世丟世) { }

	[CompilerGenerated]
	internal static void 丛丘丗丟丙丁丛丑上(Action<三丅丈业丁专丟丟丄> 丞丟丙丅下万丒丙七) { }

	internal void 东万三丄丐丘丈丂丗(不丒丌专七丄丄下丗 下丅丕丑三丒丞万丑) { }

	private bool 丝世丅丙七丒丏丘丆() { }

	[CompilerGenerated]
	internal static void 丞丅丂丐丅丞三丆专(Action<下丕丈与丅且东丄丟> 丞丟丙丅下万丒丙七) { }

	internal void 丞不且丐丈世丁一世(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	private void 丞与且丙丛丗丁丏丑() { }

}
