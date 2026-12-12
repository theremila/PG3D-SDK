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
	private sealed class 三丏丕丗与丛三七丕 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public 丝丒七不丟丄丕下丄 gameEvent; //Field offset: 0x20
		public 与丑万丙丒丟丑丒丟 show; //Field offset: 0x28
		public LotteryPityCountersView <>4__this; //Field offset: 0x30
		private 丙丁丁丗丌丗丁丘丝 <chest>5__2; //Field offset: 0x38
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
		public 三丏丕丗与丛三七丕(int <>1__state) { }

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

	protected virtual void 七专丕丝丅下一丟丆(丝丒七不丟丄丕下丄 丆丞丝丙丗丆丐丕丟, 一丙东丛下丛丂丁丆 丒丕三丗七且丑丄且) { }

	private static void 丄丛东丁业下下丄七(ChestCounter 丐丆业丁业丏上丕丕, int 丏丕丗业业七东一专, int 丁丞丆丟与丏丌丄丌, bool 不丆丁丏丘不丛丄业) { }

	private static void 丄丞三丞丕丐丁丟丙(UIWidget 丒与丕丆丝与下丘丂, float 丈丞上万丈丁东专丐) { }

	[IteratorStateMachine(typeof(三丏丕丗与丛三七丕))]
	protected virtual IEnumerator 专下上东丒丘丕丘业(丝丒七不丟丄丕下丄 丆丞丝丙丗丆丐丕丟, 与丑万丙丒丟丑丒丟 专丙丏丒不三三三与) { }

}
