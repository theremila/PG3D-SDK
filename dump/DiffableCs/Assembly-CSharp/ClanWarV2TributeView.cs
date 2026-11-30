//Type is in global namespace

internal sealed class ClanWarV2TributeView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<丂七丙丟丛东丄丑丑, Boolean> <>9__23_0; //Field offset: 0x8
		public static Func<丂七丙丟丛东丄丑丑, Boolean> <>9__23_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool 丒丁下丗丞下丛丂丆(丂七丙丟丛东丄丑丑 it) { }

		internal bool 丒丝丄丙丞专丏丝丐(丂七丙丟丛东丄丑丑 it) { }

	}

	[CompilerGenerated]
	private sealed class 丞丘丒七与丄一丒丆 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ClanWarV2TributeView <>4__this; //Field offset: 0x20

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
		public 丞丘丒七与丄一丒丆(int <>1__state) { }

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

	internal static bool 丘万不丄丅万丟丁不; //Field offset: 0x0
	[SerializeField]
	private BoxCollider _tributeContBoxCollider; //Field offset: 0x50
	[SerializeField]
	private GameObject tributeTimerState; //Field offset: 0x58
	[SerializeField]
	private GameObject underSiegeState; //Field offset: 0x60
	[SerializeField]
	private GameObject collectTributeState; //Field offset: 0x68
	[SerializeField]
	private GameObject noTributeState; //Field offset: 0x70
	[SerializeField]
	private GameObject goblinUnderSiegeState; //Field offset: 0x78
	[SerializeField]
	private GameObject goblinNoUnderSiegeState; //Field offset: 0x80
	[SerializeField]
	private GameObject goblinNoIncomeState; //Field offset: 0x88
	[SerializeField]
	private TimerUI _goblinTimerUnderSiege; //Field offset: 0x90
	[SerializeField]
	private TimerUI _goblinTimerNoUnderSiege; //Field offset: 0x98
	[SerializeField]
	private TimerUI _goblinTimerNoIncome; //Field offset: 0xA0
	[SerializeField]
	private TimerUI clanTributeTimer; //Field offset: 0xA8
	[SerializeField]
	private UILabel silverTributeReward; //Field offset: 0xB0
	[SerializeField]
	private UILabel silverTributeRewardBuff; //Field offset: 0xB8
	[SerializeField]
	private GameObject silverTributeRewardBuffHolder; //Field offset: 0xC0
	[SerializeField]
	private UILabel shildsTributeReward; //Field offset: 0xC8
	[SerializeField]
	private ClanWarV2TributeAnimation _tributeAnimation; //Field offset: 0xD0
	[SerializeField]
	private GameObject _touchBlocker; //Field offset: 0xD8
	private Coroutine 东丑丟丅丈丞丌世且; //Field offset: 0xE0
	private IDisposable 一丏丑丛且丙丄丒丝; //Field offset: 0xE8

	public ClanWarV2TributeView() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_CollectTribureButton() { }

	[IteratorStateMachine(typeof(丞丘丒七与丄一丒丆))]
	private IEnumerator 万丆下丅下世丑专丂() { }

	internal void 三丄丕丟丕三业丞丝() { }

	private void 专专丄与丌丕丝丏上() { }

	private void 且丘丟丈三一一七上(List<上丏丅东业丒三万丄> 丌丆东丒万丝业丛丘) { }

}
