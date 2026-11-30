namespace Rilisoft;

internal sealed class LotteryPityCountersView : LotteryPityViewBase
{
	public sealed class ChestCounter
	{
		public GameObject root; //Field offset: 0x10
		public UILabel counterLabel; //Field offset: 0x18
		public UIWidget fill; //Field offset: 0x20
		public GameObject stateDefault; //Field offset: 0x28
		public GameObject stateOneLeft; //Field offset: 0x30
		public GameObject stateFull; //Field offset: 0x38
		public GameObject stateCollected; //Field offset: 0x40
		public GameObject gainLabel; //Field offset: 0x48
		public GameObject guaranteedTag; //Field offset: 0x50
		public GameObject nextGunTooltip; //Field offset: 0x58

		public ChestCounter() { }

	}

	[CompilerGenerated]
	private sealed class 丟丏丑丙丞下丆丌丐 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public 丘丌丑专七专七世丈 gameEvent; //Field offset: 0x20
		public 丐三世三丄丞丛丘万 show; //Field offset: 0x28
		public LotteryPityCountersView <>4__this; //Field offset: 0x30
		private 上上世丏丟丁丝一三 <chest>5__2; //Field offset: 0x38
		private ChestCounter <counter>5__3; //Field offset: 0x40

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
		public 丟丏丑丙丞下丆丌丐(int <>1__state) { }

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

	[SerializeField]
	private List<ChestCounter> _counters; //Field offset: 0x38
	[SerializeField]
	private UILabel _ruleLabel; //Field offset: 0x40
	[SerializeField]
	private List<GameObject> _grantFlowObjects; //Field offset: 0x48
	[SerializeField]
	private GameObject _superGainLabel; //Field offset: 0x50

	public LotteryPityCountersView() { }

	private void Awake() { }

	protected virtual void 丄一下丙丆丂专丛丕(丘丌丑专七专七世丈 丘下丘丘一上丌且丕, 丗丐丝丘丄丗丂丅丘 丗丁丈丒丕三丗东丅) { }

	private static void 三上丕丌丛丈七丟丑(ChestCounter 与东丑丅丕丏东下丝, int 丅丙丕丝丝丈下业丂, int 丕丙上丁丂世丒七不, bool 丙不丁七上丁不且丏) { }

	private static void 丑丞丞上且万丝丆东(UIWidget 丑一业丈东七丈三不, float 丈丟丌丞丕丛东丛丄) { }

	[IteratorStateMachine(typeof(丟丏丑丙丞下丆丌丐))]
	protected virtual IEnumerator 丟丒丙一丞丛与丘丏(丘丌丑专七专七世丈 丘下丘丘一上丌且丕, 丐三世三丄丞丛丘万 且三丆丈丙丏东丏业) { }

}
