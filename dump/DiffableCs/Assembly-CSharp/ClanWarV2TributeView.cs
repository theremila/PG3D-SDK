//Type is in global namespace

internal sealed class ClanWarV2TributeView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<上丕丂业丈丐七丆上, Boolean> <>9__23_0; //Field offset: 0x8
		public static Func<上丕丂业丈丐七丆上, Boolean> <>9__23_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool 丑丐丐丐丟不丒丄丌(上丕丂业丈丐七丆上 it) { }

		internal bool 东丛不丄下丂丒丟且(上丕丂业丈丐七丆上 it) { }

	}

	[CompilerGenerated]
	private sealed class 丝丂丈丂上七专丌业 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丝丂丈丂上七专丌业(int <>1__state) { }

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

	internal static bool 丌丁丁业丄丕一专三; //Field offset: 0x0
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
	private Coroutine 丟与一丗丛三且丝七; //Field offset: 0xE0
	private IDisposable 丕三丁丗上丁万万丕; //Field offset: 0xE8

	public ClanWarV2TributeView() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_CollectTribureButton() { }

	internal void 丒丁万丄与丕一专丆() { }

	private void 丒不丑一丑上上业丟(List<且与丄丕业七丝业丌> 与万丒东东丗丕下丑) { }

	[IteratorStateMachine(typeof(丝丂丈丂上七专丌业))]
	private IEnumerator 世且丅下丌且丑丞不() { }

	private void 东一丄且业与丝丕三() { }

}
