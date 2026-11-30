namespace PGCompany;

internal sealed class RunEventResultsWindow : BannerWindowWithBack, 三一丈七东丆丙丟丞
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<丂丈丌一丌丑万世丂> <>9__55_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 且丈丟专丛业丌万东(丂丈丌一丌丑万世丂 progress) { }

	}

	[CompilerGenerated]
	private sealed class 一丝丛万丞丟丌万专
	{
		public 丂七丙丟丛东丄丑丑 reward; //Field offset: 0x10

		public 一丝丛万丞丟丌万专() { }

		internal bool 丝一丄丕上丟与丁丞(丂七丙丟丛东丄丑丑 item) { }

	}

	[CompilerGenerated]
	private sealed class 丂且丐世下丗丏一丏
	{
		public int eventId; //Field offset: 0x10
		public List<丂七丙丟丛东丄丑丑> rewards; //Field offset: 0x18

		public 丂且丐世下丗丏一丏() { }

		internal void 丑万丄丌下世专丕丒() { }

		internal void 丛三东业丑专丌与丆(string refuseReason) { }

	}

	[CompilerGenerated]
	private sealed class 下丑丝世且丑下一丒
	{
		public int eventId; //Field offset: 0x10

		public 下丑丝世且丑下一丒() { }

		internal bool 世万丞丟丌丞丌一丐(丛万丏东丑丒丏专丘 templateEvent) { }

	}

	[CompilerGenerated]
	private sealed class 东专丐丗万丗丂上丛
	{
		public int eventId; //Field offset: 0x10
		public Action onFinished; //Field offset: 0x18
		public List<丂七丙丟丛东丄丑丑> rewards; //Field offset: 0x20
		public Action<String> onRefused; //Field offset: 0x28

		public 东专丐丗万丗丂上丛() { }

		internal void 丐丌丄万业丞下丁上(string refuseReason) { }

		internal void 丕丐丅七丏丏丂丈三() { }

	}

	private const string 上丛丂世丘万丄丁丙; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<Int32> 专业专上万世丏丂丘; //Field offset: 0x0
	private const float 丈丏丟丐万与丁丑丒; //Field offset: 0x0
	private const string 丏丞专丟丗丛下不专; //Field offset: 0x0
	private const string 世丐丛丌丛丛一丛东; //Field offset: 0x0
	private const string 一七丂下丅丈一丟上; //Field offset: 0x0
	private const string 东丆丘丅且东丈万丗; //Field offset: 0x0
	private const string 丈丆上一丆丌与丑不; //Field offset: 0x0
	private const string 东丂丂丘丟三丑丆三; //Field offset: 0x0
	private const string 丏丑丝上丙丂万丁不; //Field offset: 0x0
	private const string 丑世丞七且丐丙且与; //Field offset: 0x0
	private const string 丂七丏丆七丘丘丞与; //Field offset: 0x0
	private const float 丛丘丑丅丞业下丈丑; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<Int32, Int32> 世丘丈丑丞丒丘丆丟; //Field offset: 0x8
	private static readonly Dictionary<Int32, Single> 丅丗丞丘丛万丈丙丛; //Field offset: 0x10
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
	private readonly List<GameObject> 丌丄丄丂不不世东丒; //Field offset: 0x210
	private List<丂七丙丟丛东丄丑丑> 世丆丌丝丝丂万丆与; //Field offset: 0x218
	private int 万下丐下丞七丝丅丗; //Field offset: 0x220
	private Vector3 丁丅丛与业丛下丂丒; //Field offset: 0x224
	private bool 丆丞专不丗丛万上丞; //Field offset: 0x230
	private bool 专万七丒丗丙且世丐; //Field offset: 0x231

	internal static event Action<Int32> 专业专上万世丏丂丘
	{
		[CompilerGenerated]
		internal add { } //Length: 257
		[CompilerGenerated]
		internal remove { } //Length: 257
	}

	internal static event Action<Int32, Int32> 世丘丈丑丞丒丘丆丟
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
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

	[CompilerGenerated]
	internal static void 丁丑上不丟丆丌业丅(Action<Int32, Int32> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal static void 丂丝丟七丄丅丂丐丙(Action<Int32> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal static void 丆丂丙丌七丆丙丟丄(Action<Int32> 丞丟丟上七丗不下丐) { }

	private void 丈且丞丈丌万丈丁丑(丛万丏东丑丒丏专丘 丑专一丁上不丑丛三, 丒丛丞丟世业丙万万 丂七丛丙丒丕丘丌丟) { }

	internal static void 三丛东下七丝业丅丕(int 上三丗业丟上丆三丌) { }

	[CompilerGenerated]
	internal static void 上且世丙且上丑丒东(Action<Int32, Int32> 丞丟丟上七丗不下丐) { }

	internal static void 上业万丘丆业丑丝丝(int 上三丗业丟上丆三丌, List<丂七丙丟丛东丄丑丑> 下专万丞丌丘不不丂 = null) { }

	internal static bool 不七丞丌丈丗且丌一(int 上三丗业丟上丆三丌) { }

	internal static void 不丌下丝丟丒丒丐丙(int 上三丗业丟上丆三丌) { }

	private static void 不丗业丁与丈丌丒万(int 上三丗业丟上丆三丌) { }

	internal static List<丂七丙丟丛东丄丑丑> 不丙丑丂丑丙丂丐丕(丛万丏东丑丒丏专丘 丑专一丁上不丑丛三, int 上且丈下不丏丈丅丞) { }

	private static 丂七丙丟丛东丄丑丑 不丞丈丅下丌且且上(丙丐丘丂不丁三且不 丐下丝丁丁丏丆万丁) { }

	private static 丛万丏东丑丒丏专丘 不丟丈专世丗丌不丄(int 上三丗业丟上丆三丌) { }

	private void 丏丅一且丘七丞丞丛() { }

	internal static void 专世丘丁丁丟且丛丞(int 上三丗业丟上丆三丌, 三三丗与专上丘且丟 且与丆丐业丗丒丟丝, 万丙丆丐丂丏业专与 下丕丕下丕丌丑丂丝 = 616, Action 丐丁业丏业万丘不丘 = null, Action<String> 丄丗丛丛丞丌丌上丟 = null) { }

	private static bool 且不丘丄下世世丗丄(int 上三丗业丟上丆三丌) { }

	private void 丘丌一丝七丑丒丅与() { }

	private void 丘丕万丄七世丂丞一() { }

	internal static List<丂七丙丟丛东丄丑丑> 业丆丕丞丑七丏丒丝(List<丂七丙丟丛东丄丑丑> 下专万丞丌丘不不丂) { }

	internal static List<丂七丙丟丛东丄丑丑> 业丛丞与丛丝与丙丟(丛万丏东丑丒丏专丘 丑专一丁上不丑丛三, int 业丙丅丑专下下丕世) { }

	private static List<丂七丙丟丛东丄丑丑> 业丛丞与丛丝与丙丟(int 上三丗业丟上丆三丌) { }

	private void 丝丟丂丘丆世丙丗丄() { }

	private static bool 丞东下丌丛丂丌丏丂(丛万丏东丑丒丏专丘 丑专一丁上不丑丛三, int 业丙丅丑专下下丕世) { }

}
