//Type is in global namespace

internal sealed class ClanWarV2TaskListView : SelectableButtonController
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<丆丙丑上丌丛丕丅下, Boolean> <>9__43_0; //Field offset: 0x8
		public static Func<丆丙丑上丌丛丕丅下, Boolean> <>9__43_1; //Field offset: 0x10
		public static Func<丆丙丑上丌丛丕丅下, Boolean> <>9__43_2; //Field offset: 0x18
		public static Func<丆丙丑上丌丛丕丅下, Boolean> <>9__43_3; //Field offset: 0x20
		public static Func<丆丙丑上丌丛丕丅下, Boolean> <>9__48_0; //Field offset: 0x28
		public static Func<ClanWarV2TaskView, Boolean> <>9__50_0; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal bool 与三丄东世一丟丒丗(ClanWarV2TaskView x) { }

		internal bool 丏一业丄下丑丗丁丏(丆丙丑上丌丛丕丅下 x) { }

		internal bool 专丌丟一丘丞七丛万(丆丙丑上丌丛丕丅下 x) { }

		internal bool 丕万丏丅丐业丞丌三(丆丙丑上丌丛丕丅下 x) { }

		internal bool 世七上专丑丕不下丑(丆丙丑上丌丛丕丅下 x) { }

		internal bool 丘丝东下业丌丑丐且(丆丙丑上丌丛丕丅下 x) { }

	}

	[CompilerGenerated]
	private sealed class 一上一丏丒丗丏丈丘
	{
		public 丆丙丑上丌丛丕丅下 taskToSelect; //Field offset: 0x10

		public 一上一丏丒丗丏丈丘() { }

		internal bool 不且丄丕丏丕丘丗丘(ClanWarV2TaskView x) { }

	}

	[CompilerGenerated]
	private sealed class 丌丐丟上东丈东且丒
	{
		public int selectedTaskIndex; //Field offset: 0x10

		public 丌丐丟上东丈东且丒() { }

		internal bool 不丆业七丒七东丏三(丆丙丑上丌丛丕丅下 x) { }

	}

	[CompilerGenerated]
	private sealed class 且丞丞丁丕一丕下丟
	{
		public SelectableButton button; //Field offset: 0x10

		public 且丞丞丁丕一丕下丟() { }

		internal bool 专丘丗下丟丗上丗丅(ClanWarV2TaskView x) { }

	}

	[CompilerGenerated]
	private static Action<ClanWarV2TaskView> 丟丁丗丗丆下丕业丛; //Field offset: 0x0
	internal static bool 丅丅丁丂世丒上丛且; //Field offset: 0x8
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
	private List<ClanWarV2TaskView> 丐业上丈丘三丟丗不; //Field offset: 0x120
	private List<ClanWarV2TaskView> 一且丏业世丛丛丌下; //Field offset: 0x128
	private List<ClanWarV2TaskView> 下不丆丂不丌不丆丐; //Field offset: 0x130
	private int 丕丗丙丛东丌丌专丌; //Field offset: 0x138

	internal static event Action<ClanWarV2TaskView> 丟丁丗丗丆下丕业丛
	{
		[CompilerGenerated]
		internal add { } //Length: 257
		[CompilerGenerated]
		internal remove { } //Length: 257
	}

	private ClanWarV2TaskView 丌丝三下丙丙丕世与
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

	public virtual bool SelectButton(SelectableButton 与不丏且丈丛丕下丗) { }

	public void U_Solo() { }

	public void U_Squad() { }

	private ClanWarV2TaskView 七丅万丟不丛丝世丆(SelectableButton 丑丑东且上不丅丛丙) { }

	private void 丅三丐丝三丑世丆丟() { }

	private void 丆丁丙下万丛且丟一() { }

	private void 丆丁业业丗丏丌丏丑() { }

	private void 丆万丌丆丙丛丒下丙() { }

	private void 丆万丌丆丙丛丒下丙(丆丙丑上丌丛丕丅下 丒丘丙丘丏丒丕丒丐) { }

	[CompilerGenerated]
	internal static void 不七丑丁三一业世与(Action<ClanWarV2TaskView> 丞丟丙丅下万丒丙七) { }

	private void 丏丐丟丐不丐丟专丘() { }

	private void 丐且世万丏世丘一丌() { }

	internal void 丑东业丗下世丘与专(丆丙丑上丌丛丕丅下 丙丆上下丙丘丏丘三) { }

	private void 丑东业丗下世丘与专(ClanWarV2TaskView 丘丆丛丘三丐丏丙与 = null) { }

	private void 丒丁万丄与丕一专丆() { }

	private void 专丞丁东与专不丄丏() { }

	private void 且丄专丌丛万丑与世() { }

	private void 丕丅丆一丞与丘丝世(丆丙丑上丌丛丕丅下 丒丘丙丘丏丒丕丒丐) { }

	internal void 世丅专与且万丌丗七(丆丙丑上丌丛丕丅下 丙丆上下丙丘丏丘三) { }

	private void 丛丒丛丟丆万丆丄七() { }

	[CompilerGenerated]
	internal static void 丝万世且丘丏丞丅丟(Action<ClanWarV2TaskView> 丞丟丙丅下万丒丙七) { }

	private void 丞丁与丂丗丂下丕丂() { }

	private ClanWarV2TaskView 丟专下专丈丈三世丙() { }

}
