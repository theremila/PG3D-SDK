namespace Rilisoft;

public class RollbackEggsAndTournamentBannerWindow : BannerWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action <>9__15_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 万丏丁丅上丁丕丒丒() { }

	}

	internal enum 丕不丛与与丙与专东 : int
	{
		Unknown = 0,
		BeforeNursery = 10,
		Nursery = 20,
		Other = 30,
	}

	[CompilerGenerated]
	private sealed class 丕与丗世丌丄丒丅丂 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public 丕与丗世丌丄丒丅丂(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private static RollbackEggsAndTournamentBannerWindow 丑丝丈下下下丁丗丒; //Field offset: 0x0
	private static 丙丗丈与东不丗下万 丐丙与丈丆业专一专; //Field offset: 0x8
	private static 丕不丛与与丙与专东 丗世世丙丅丟丛一丝; //Field offset: 0x10
	[SerializeField]
	private GameObject _tournamentWithReward; //Field offset: 0x1A0
	[SerializeField]
	private UILabel _tournamentWithRewardText; //Field offset: 0x1A8
	[SerializeField]
	private UITable _tournamentWithRewardTable; //Field offset: 0x1B0
	[SerializeField]
	private UILabel _tournamentWithRewardGems; //Field offset: 0x1B8
	[SerializeField]
	private UILabel _tournamentWithRewardCoins; //Field offset: 0x1C0
	[SerializeField]
	private UIBasicSprite _eggTexture; //Field offset: 0x1C8
	[SerializeField]
	private GameObject _tournamentWithoutReward; //Field offset: 0x1D0
	[SerializeField]
	private UILabel _tournamentWithoutRewardText; //Field offset: 0x1D8
	[SerializeField]
	private GameObject _pets; //Field offset: 0x1E0
	[SerializeField]
	private UILabel _petsText; //Field offset: 0x1E8
	[SerializeField]
	private EggsMigrationView _eggsMigrationView; //Field offset: 0x1F0
	private IDisposable 世丅丘丁丗三丗丄丗; //Field offset: 0x1F8
	private Coroutine 东东业与七丄世丞丝; //Field offset: 0x200

	internal static bool 丙丑丈丛丑万丗丈专
	{
		internal get { } //Length: 3
	}

	private static RollbackEggsAndTournamentBannerWindow() { }

	public RollbackEggsAndTournamentBannerWindow() { }

	protected virtual void Awake() { }

	protected virtual void OnDestroy() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public virtual void Show() { }

	public void U_HidePets() { }

	public void U_HidePetsMigration() { }

	public void U_HideTornament() { }

	[IteratorStateMachine(typeof(丕与丗世丌丄丒丅丂))]
	private IEnumerator 与三七丐东丈丗一丒() { }

	protected virtual void 专上丝丝不下丗不万(BannerWindowType 东丞丏丂且七不业三) { }

	internal static void 丘七下丁万下丁丐丈() { }

	private static 丕不丛与与丙与专东 丙丄丆专不东万三丆() { }

	internal static bool 丞丈不丐丐丈丄上且() { }

}
