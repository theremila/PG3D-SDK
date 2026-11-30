//Type is in global namespace

public class InGameGUIPart_Campaign_LoopBreak_campaign5 : InGameGUIPartContainer
{
	[CompilerGenerated]
	private sealed class 丙三七丌专专丂丏万 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丙三七丌专专丂丏万(int <>1__state) { }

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

	private const string 丈世丐丒丗丐丝丒丂; //Field offset: 0x0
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
	private readonly StringBuilder 丝丛七世下丞丏丅与; //Field offset: 0x90
	private KeyValuePair<Int32, String> 丂丆东与丒与丛三与; //Field offset: 0x98
	private int 丒不三丗下丏丅丂与; //Field offset: 0xA8
	private float 三万不且下世世下丙; //Field offset: 0xAC
	private bool 丝丈丗丑丆丐丏丅世; //Field offset: 0xB0
	private float 丘上东丅不东东东丆; //Field offset: 0xB4

	internal float 世丈丗与一丛东丈丗
	{
		internal set { } //Length: 9
	}

	public int 丟东丂业丗丕与丝丒
	{
		 get { } //Length: 187
	}

	public InGameGUIPart_Campaign_LoopBreak_campaign5() { }

	public void ActivateTargetsCount() { }

	private void Awake() { }

	public void DeactivateTargetsCount() { }

	public int get_LapTimeMili() { }

	public void SetTargets(int 丆东东万丟丁东丂丌) { }

	public void ShowRun() { }

	public void StartTimer(int 与丞丈丘与丛不丑丆) { }

	private void Update() { }

	internal void 丕与丂丁与丐丏丕丕(float 丞丟丟上七丗不下丐) { }

	[IteratorStateMachine(typeof(丙三七丌专专丂丏万))]
	private IEnumerator 丕与七丆一丏丌丟丛(SimpleTweenePlayer 丄丐与丆丕丟下丗丆) { }

	private string 丛且丄丅丁丝丗丅丟(int 上万上丏丁丝丆丏丏) { }

}
