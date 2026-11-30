//Type is in global namespace

internal sealed class ClanWarV2TaskListView : SelectableButtonController
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<上专丟下世丞丞七三, Boolean> <>9__43_0; //Field offset: 0x8
		public static Func<上专丟下世丞丞七三, Boolean> <>9__43_1; //Field offset: 0x10
		public static Func<上专丟下世丞丞七三, Boolean> <>9__43_2; //Field offset: 0x18
		public static Func<上专丟下世丞丞七三, Boolean> <>9__43_3; //Field offset: 0x20
		public static Func<上专丟下世丞丞七三, Boolean> <>9__48_0; //Field offset: 0x28
		public static Func<ClanWarV2TaskView, Boolean> <>9__50_0; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal bool 丂丕丒丗丈丑丘丗丅(上专丟下世丞丞七三 x) { }

		internal bool 专丒丁东丟丘丕与丝(上专丟下世丞丞七三 x) { }

		internal bool 且丅丝丐丟七丆不丘(上专丟下世丞丞七三 x) { }

		internal bool 世上丗丁丁丛丈不丄(ClanWarV2TaskView x) { }

		internal bool 东下专丗丄丐丗丈下(上专丟下世丞丞七三 x) { }

		internal bool 丟东丞丐不丂丏丝丈(上专丟下世丞丞七三 x) { }

	}

	[CompilerGenerated]
	private sealed class 丂且丐世下丗丏一丏
	{
		public int selectedTaskIndex; //Field offset: 0x10

		public 丂且丐世下丗丏一丏() { }

		internal bool 丗丒丆下丂丄丁丅丟(上专丟下世丞丞七三 x) { }

	}

	[CompilerGenerated]
	private sealed class 万丞且丙东丏丕丛丛
	{
		public SelectableButton button; //Field offset: 0x10

		public 万丞且丙东丏丕丛丛() { }

		internal bool 不丈丐与一丌一专下(ClanWarV2TaskView x) { }

	}

	[CompilerGenerated]
	private sealed class 丏丐丅业上丛上丅丝
	{
		public 上专丟下世丞丞七三 taskToSelect; //Field offset: 0x10

		public 丏丐丅业上丛上丅丝() { }

		internal bool 业业专丗专三丕世丞(ClanWarV2TaskView x) { }

	}

	[CompilerGenerated]
	private static Action<ClanWarV2TaskView> 丒丏丟丗丝丝丛上丏; //Field offset: 0x0
	internal static bool 不丏丄丑丌东丅丛丈; //Field offset: 0x8
	[SerializeField]
	private MiniPoolMonoBehaviour personalTaskPool; //Field offset: 0x68
	[SerializeField]
	private MiniPoolMonoBehaviour clanTaskPool; //Field offset: 0x70
	[SerializeField]
	private ScrollViewHelper scrollHelper; //Field offset: 0x78
	[SerializeField]
	private UIWidget divider; //Field offset: 0x80
	[SerializeField]
	private UISprite newHexBar; //Field offset: 0x88
	[SerializeField]
	private UILabel newHexBarLabel; //Field offset: 0x90
	[SerializeField]
	private TimerUI updateTasksTimer; //Field offset: 0x98
	[SerializeField]
	private GameObject collectRewardAnima; //Field offset: 0xA0
	[SerializeField]
	private SimpleTweenePlayer collectRewardAnimaValor; //Field offset: 0xA8
	[SerializeField]
	private SimpleTweenePlayer collectRewardAnimaSilver; //Field offset: 0xB0
	[SerializeField]
	private GameObject buttonsHolder; //Field offset: 0xB8
	[SerializeField]
	private UIToggle randomMapToggle; //Field offset: 0xC0
	[SerializeField]
	private GameObject checkBoxGO; //Field offset: 0xC8
	[SerializeField]
	private GameObject buttonSolo; //Field offset: 0xD0
	[SerializeField]
	private GameObject buttonSquad; //Field offset: 0xD8
	[SerializeField]
	private GameObject noTasksHolder; //Field offset: 0xE0
	[SerializeField]
	private TimerUI noTasksTimer; //Field offset: 0xE8
	[SerializeField]
	private GameObject squadOnlyHolder; //Field offset: 0xF0
	[SerializeField]
	private GameObject battleOnlyHolder; //Field offset: 0xF8
	[SerializeField]
	private GameObject noServerTimeHolder; //Field offset: 0x100
	[SerializeField]
	private RewardParticlesSource particlesSource; //Field offset: 0x108
	[SerializeField]
	private RewardParticlesReceiver particlesReceiver; //Field offset: 0x110
	[SerializeField]
	private Settings particlesSettings; //Field offset: 0x118
	private List<ClanWarV2TaskView> 东东丟丁万七与丁丙; //Field offset: 0x120
	private List<ClanWarV2TaskView> 丝丙丒且丅丏丐丑丂; //Field offset: 0x128
	private List<ClanWarV2TaskView> 丟丆丄七与丒且一丌; //Field offset: 0x130
	private int 丅丝丗丑丒七丘与业; //Field offset: 0x138

	internal static event Action<ClanWarV2TaskView> 丒丏丟丗丝丝丛上丏
	{
		[CompilerGenerated]
		internal add { } //Length: 257
		[CompilerGenerated]
		internal remove { } //Length: 257
	}

	private ClanWarV2TaskView 丏丆丝丝丒丝与一丏
	{
		private get { } //Length: 296
	}

	private static ClanWarV2TaskListView() { }

	public ClanWarV2TaskListView() { }

	public void BackFromGameModeHub() { }

	public void BackFromSquad() { }

	public void GoToSquad() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public virtual bool SelectButton(SelectableButton 丞丌丑丕业丕丑丁三) { }

	public void U_Solo() { }

	public void U_Squad() { }

	[CompilerGenerated]
	internal static void 丁丁丐下与丈丑三与(Action<ClanWarV2TaskView> 丞丟丟上七丗不下丐) { }

	private ClanWarV2TaskView 七专丐世丆丝丁丞丆(SelectableButton 不丌丕三丛丘万丙丐) { }

	private void 丄业丂丞丕万丐丅丑() { }

	private void 三丄丕丟丕三业丞丝() { }

	[CompilerGenerated]
	internal static void 丌丞丐三丗丞丒丗丄(Action<ClanWarV2TaskView> 丞丟丟上七丗不下丐) { }

	private void 丏丐丕丕丂丒丘丑丁() { }

	private void 丐东东丂业丝且东丅(上专丟下世丞丞七三 一专丂丏丝丞与不丐) { }

	private void 专丛与丝七东丛不一() { }

	private void 且与三不一七下丈丛() { }

	internal void 丕东一与万业丟三万(上专丟下世丞丞七三 不丟且丙不丅丌丞丄) { }

	private void 丕东一与万业丟三万(ClanWarV2TaskView 一七丝丐丝上上丛上 = null) { }

	private void 世丆三丕丘上丙丂东() { }

	internal void 丙一丈丞上万丑业丝(上专丟下世丞丞七三 不丟且丙不丅丌丞丄) { }

	private void 业丁丞上丅丕专三丄() { }

	private void 业丕丗世与世专与丞() { }

	private void 丛丝与万专丆丏丁丅() { }

	private void 东七丆丕丆业丟丆丗() { }

	private void 东七丆丕丆业丟丆丗(上专丟下世丞丞七三 一专丂丏丝丞与不丐) { }

	private ClanWarV2TaskView 东丕丕丒丂丌丗丐丌() { }

	private void 丞专丏丄万且丙丞丞() { }

}
