namespace PGCompany;

internal sealed class RunEventResultsWindow : BannerWindowWithBack, 丞且世东丟世万丒东
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<七与专且一丄三丘丄> <>9__55_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 丟丆一丑丄且丂丈三(七与专且一丄三丘丄 progress) { }

	}

	[CompilerGenerated]
	private sealed class 万一专丆且丘不万丒
	{
		public int eventId; //Field offset: 0x10

		public 万一专丆且丘不万丒() { }

		internal bool 世丛丐与丑三丟东丞(三下丒丞丗丛丒下丘 templateEvent) { }

	}

	[CompilerGenerated]
	private sealed class 万丏与丑下东丑丁丈
	{
		public int eventId; //Field offset: 0x10
		public Action onFinished; //Field offset: 0x18
		public List<上丕丂业丈丐七丆上> rewards; //Field offset: 0x20
		public Action<String> onRefused; //Field offset: 0x28

		public 万丏与丑下东丑丁丈() { }

		internal void 丘东东丂世东业丄不(string refuseReason) { }

		internal void 丟丅丗丟且丄七丏下() { }

	}

	[CompilerGenerated]
	private sealed class 丌丐丟上东丈东且丒
	{
		public int eventId; //Field offset: 0x10
		public List<上丕丂业丈丐七丆上> rewards; //Field offset: 0x18

		public 丌丐丟上东丈东且丒() { }

		internal void 丄丐与一丘下下丝丅(string refuseReason) { }

		internal void 丘丙丛世丈丅东世万() { }

	}

	[CompilerGenerated]
	private sealed class 与东丆丙一丒丝与丟
	{
		public 上丕丂业丈丐七丆上 reward; //Field offset: 0x10

		public 与东丆丙一丒丝与丟() { }

		internal bool 丕且丒丄丄丗丈丌丑(上丕丂业丈丐七丆上 item) { }

	}

	private const string 一丙不三丕丘丞丌三; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<Int32> 丝世丑丝不丝且一丏; //Field offset: 0x0
	private const float 丙丑丁丑专丅丝上不; //Field offset: 0x0
	private const string 专一一三三丝世丌丌; //Field offset: 0x0
	private const string 丕万万下丅不三丏丟; //Field offset: 0x0
	private const string 万丄丙且丕丂丑与丅; //Field offset: 0x0
	private const string 丐丄丄丅丟一丐且专; //Field offset: 0x0
	private const string 万不业丄丛丅丞丆丁; //Field offset: 0x0
	private const string 业丂丘丘丁丞与一丒; //Field offset: 0x0
	private const string 且三丝丘三丛丐东丄; //Field offset: 0x0
	private const string 专丄下丈万万且丒丈; //Field offset: 0x0
	private const string 丒不丐七丑专丝丑世; //Field offset: 0x0
	private const float 丏专丈丁且不丐丆东; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<Int32, Int32> 丝与丈丞丏下丑丘七; //Field offset: 0x8
	private static readonly Dictionary<Int32, Single> 万丂东不业丅与世丝; //Field offset: 0x10
	[SerializeField]
	private UILabel titleLabel; //Field offset: 0x1A8
	[SerializeField]
	private UILabel scoreLabel; //Field offset: 0x1B0
	[SerializeField]
	private GameObject perfectBonus; //Field offset: 0x1B8
	[SerializeField]
	private UILabel perfectBonusLabel; //Field offset: 0x1C0
	[SerializeField]
	private UILabel perfectBonusAmountLabel; //Field offset: 0x1C8
	[SerializeField]
	private UIGrid rewardsGrid; //Field offset: 0x1D0
	[SerializeField]
	private GameObject rewardTemplate; //Field offset: 0x1D8
	[SerializeField]
	private UILabel continueLabel; //Field offset: 0x1E0
	[SerializeField]
	private UITable contentTable; //Field offset: 0x1E8
	[SerializeField]
	private GameObject bestWeapon; //Field offset: 0x1F0
	[SerializeField]
	private UILabel bestWeaponLabel; //Field offset: 0x1F8
	[SerializeField]
	private UILabel bestWeaponKillsLabel; //Field offset: 0x200
	[SerializeField]
	private UITexture bestWeaponTexture; //Field offset: 0x208
	private readonly List<GameObject> 丄东丙丁丄丒丞丂丑; //Field offset: 0x210
	private List<上丕丂业丈丐七丆上> 上丝丙且七丙丘丅丑; //Field offset: 0x218
	private int 丝丂万丏丛业丛与丙; //Field offset: 0x220
	private Vector3 丒丘丑丑丏与世七三; //Field offset: 0x224
	private bool 且业丄一七丝三丗丑; //Field offset: 0x230
	private bool 丈丈世业丅不丕丕丐; //Field offset: 0x231

	internal static event Action<Int32, Int32> 丝与丈丞丏下丑丘七
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	internal static event Action<Int32> 丝世丑丝不丝且一丏
	{
		[CompilerGenerated]
		internal add { } //Length: 257
		[CompilerGenerated]
		internal remove { } //Length: 257
	}

	private static RunEventResultsWindow() { }

	public RunEventResultsWindow() { }

	public virtual void Back() { }

	public override float GetDelayTurnOff() { }

	public override bool IsEnabledLobbyCamera() { }

	public override bool IsVisibleLobbyMenu() { }

	public virtual void Show() { }

	public override void TurnOff() { }

	public override void TurnOn() { }

	public void U_Continue() { }

	internal static List<上丕丂业丈丐七丆上> 一丄丆万万万丄三丑(List<上丕丂业丈丐七丆上> 丗丂下丐东下一三丅) { }

	private void 丁丈且三东丑丟不丟(三下丒丞丗丛丒下丘 业丞丐东丝丌七七丆, 七丒丒不与不丄丐丘 丗丟丗下丛下专丈丐) { }

	internal static void 丂三丁丗丘丛与下丁(int 丙丝不一且一七下丈, List<上丕丂业丈丐七丆上> 丗丂下丐东下一三丅 = null) { }

	internal static void 丄丌丙丝丈不丛丌上(int 丙丝不一且一七下丈) { }

	private void 丅丏专东东丅丙东丑() { }

	internal static void 丆丅下丑丝丕丟丗丕(int 丙丝不一且一七下丈, 丙业一丏丏丞丆万业 丁丗丄丂一丗万三一, 上上不上不丈不丒一 丟一且丗丂丙丝东丂 = 616, Action 上丕丞与且东丘丂专 = null, Action<String> 丞上丐不东丂丑不丐 = null) { }

	[CompilerGenerated]
	internal static void 丆下世丐不丅丒丘丗(Action<Int32> 丞丟丙丅下万丒丙七) { }

	internal static bool 三丐丗丘东一丕丝且(int 丙丝不一且一七下丈) { }

	private static bool 上七丞七且丄丌且丈(int 丙丝不一且一七下丈) { }

	private void 丏丛与丑丟丛七三丆() { }

	private void 丐丂业丄丌丘丒东丌() { }

	private static 三下丒丞丗丛丒下丘 专一七丈丛上世丗世(int 丙丝不一且一七下丈) { }

	internal static List<上丕丂业丈丐七丆上> 丗丝丏与丂丂丐丂丂(三下丒丞丗丛丒下丘 业丞丐东丝丌七七丆, int 且丕不丂上世下不万) { }

	private static bool 且丕丈丝丛三专丄丈(三下丒丞丗丛丒下丘 业丞丐东丝丌七七丆, int 不丈且丟丐万丆丒丁) { }

	private static List<上丕丂业丈丐七丆上> 丕丈丅丅不丟丟上丄(int 丙丝不一且一七下丈) { }

	internal static List<上丕丂业丈丐七丆上> 丕丈丅丅不丟丟上丄(三下丒丞丗丛丒下丘 业丞丐东丝丌七七丆, int 不丈且丟丐万丆丒丁) { }

	private void 丘七专丙不丕且上丁() { }

	[CompilerGenerated]
	internal static void 丘业丈丆丐丐与丂上(Action<Int32> 丞丟丙丅下万丒丙七) { }

	private static void 丙丑丛世丝不丟一上(int 丙丝不一且一七下丈) { }

	[CompilerGenerated]
	internal static void 业业上丑丟东丕丄丆(Action<Int32, Int32> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal static void 东业丒丈丏下且丕丂(Action<Int32, Int32> 丞丟丙丅下万丒丙七) { }

	internal static void 丝且丄丆且丕上与丞(int 丙丝不一且一七下丈) { }

	private static 上丕丂业丈丐七丆上 丟丝业丆下丅下丛丄(丑丌万丗丘专丌丄丒 丗丞丏与万业丘专业) { }

}
