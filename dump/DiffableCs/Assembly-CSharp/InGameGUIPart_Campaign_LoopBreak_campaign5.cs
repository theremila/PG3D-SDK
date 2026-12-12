//Type is in global namespace

public class InGameGUIPart_Campaign_LoopBreak_campaign5 : InGameGUIPartContainer
{
	[CompilerGenerated]
	private sealed class 丙丆丐丄业丕上丝丏 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public SimpleTweenePlayer tweener; //Field offset: 0x20
		public InGameGUIPart_Campaign_LoopBreak_campaign5 <>4__this; //Field offset: 0x28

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
		public 丙丆丐丄业丕上丝丏(int <>1__state) { }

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

	private const string 丂业世丛丏丘丁丞丏; //Field offset: 0x0
	[SerializeField]
	private UILabel killMobsLabel; //Field offset: 0x28
	[SerializeField]
	private SimpleTweenePlayer holderNotifRun; //Field offset: 0x30
	[SerializeField]
	private SimpleTweenePlayer holderNotifKillMobs; //Field offset: 0x38
	[SerializeField]
	private SimpleTweenePlayer holderNotifTimeRanOut; //Field offset: 0x40
	[SerializeField]
	private SimpleTweenePlayer holderActivateCheckpoint; //Field offset: 0x48
	[SerializeField]
	private float notifsHideDelay; //Field offset: 0x50
	[SerializeField]
	private UILabel checkPointZoneKillMobsLabel; //Field offset: 0x58
	[Header("Timer")]
	[SerializeField]
	private GameObject holderTimer; //Field offset: 0x60
	[SerializeField]
	private UILabel timeLabel; //Field offset: 0x68
	[SerializeField]
	private SimpleTweenePlayer tweenTimerScale; //Field offset: 0x70
	[SerializeField]
	private GameObject tweenTimerLastMinute; //Field offset: 0x78
	[SerializeField]
	private UILabel timeLabelLastMinute; //Field offset: 0x80
	[SerializeField]
	[Tooltip("In seconds")]
	private Int32[] timerScaleThresholds; //Field offset: 0x88
	private readonly StringBuilder 七世丄七丄业丞丟丘; //Field offset: 0x90
	private KeyValuePair<Int32, String> 丘丘与七丒且丛丂与; //Field offset: 0x98
	private int 上丁上丕丑万丝丒下; //Field offset: 0xA8
	private float 丆丗世丗丕丟七专丙; //Field offset: 0xAC
	private bool 丄专丛丗与与丒丌丁; //Field offset: 0xB0
	private float 不丈丑万丛丅与丑不; //Field offset: 0xB4

	internal float 丁丅丗丝丝东丒与丛
	{
		internal set { } //Length: 9
	}

	public int 专专丄丅万丐不丞专
	{
		 get { } //Length: 187
	}

	public InGameGUIPart_Campaign_LoopBreak_campaign5() { }

	public void ActivateTargetsCount() { }

	private void Awake() { }

	public void DeactivateTargetsCount() { }

	public int get_LapTimeMili() { }

	public void SetTargets(int 丈丌丒万三丐一丂丅) { }

	public void ShowRun() { }

	public void StartTimer(int 丄丕丕七且万丐丄东) { }

	private void Update() { }

	[IteratorStateMachine(typeof(丙丆丐丄业丕上丝丏))]
	private IEnumerator 下丂不专丒丞三丁不(SimpleTweenePlayer 丒丗万丟丑世丂丒丛) { }

	private string 丝丙丛丂丐万丐丐丑(int 丐与丕一丄丙上丈丒) { }

	internal void 丞丘七业东丌且一丄(float 丞丟丙丅下万丒丙七) { }

}
