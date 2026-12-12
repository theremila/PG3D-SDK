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

		internal void 东丙丑业丕东业丐丑() { }

	}

	internal enum 三丅丆东一丌丘丂不 : int
	{
		Unknown = 0,
		BeforeNursery = 10,
		Nursery = 20,
		Other = 30,
	}

	[CompilerGenerated]
	private sealed class 上三上丌丂丄丏专丟 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 上三上丌丂丄丏专丟(int <>1__state) { }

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

	private static RollbackEggsAndTournamentBannerWindow 丛丗丝丌丒专丘丏丂; //Field offset: 0x0
	private static 丝世万专不且丑七丕 丟且丆丄三上下世世; //Field offset: 0x8
	private static 三丅丆东一丌丘丂不 丌丐丕丞不丘丌三丛; //Field offset: 0x10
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
	private IDisposable 专上业且专丐专一丄; //Field offset: 0x1F8
	private Coroutine 丟丐丗下丆不万下丕; //Field offset: 0x200

	internal static bool 下丕七东七丞丒丑丌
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

	[IteratorStateMachine(typeof(上三上丌丂丄丏专丟))]
	private IEnumerator 丈丅丐世丈东丝丛丞() { }

	protected virtual void 丈丙且世万丁丌丄东(BannerWindowType 丌与丆丂丁世丁三丒) { }

	internal static bool 专丁且丆丑下业丏专() { }

	private static 三丅丆东一丌丘丂不 世不丅且东七专东丐() { }

	internal static void 业下丆丛丙丙丅丞丄() { }

}
