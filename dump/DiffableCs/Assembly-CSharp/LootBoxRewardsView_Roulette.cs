//Type is in global namespace

internal sealed class LootBoxRewardsView_Roulette : LootBoxRewardsView
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<UIRect> <>9__66_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 丞丝业丝且三丟下不(UIRect x) { }

	}

	[CompilerGenerated]
	private sealed class 丄三七专丆丌东丅专 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LootBoxRewardsView_Roulette <>4__this; //Field offset: 0x20
		private float <currentPreDropTime>5__2; //Field offset: 0x28
		private bool <finalPreDropShown>5__3; //Field offset: 0x2C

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
		public 丄三七专丆丌东丅专(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 丄丑丆业东丗七万丑
	{
		public 专丗三丛丗不丟且专 reward; //Field offset: 0x10

		public 丄丑丆业东丗七万丑() { }

		internal bool 丁丗丄丟丗七丟且丂(LootBoxRewardView x) { }

		internal bool 丕与丒世不业且丐业(LootBoxRewardView x) { }

	}

	[CompilerGenerated]
	private Action 丕丏东丁丆专东丛且; //Field offset: 0x118
	[CompilerGenerated]
	private Action 与下一世丟丑丑丑七; //Field offset: 0x120
	[CompilerGenerated]
	private Action<专丗三丛丗不丟且专> 丐丘七与丟丌丏丑不; //Field offset: 0x128
	[SerializeField]
	private AudioClip onSelectItemClip; //Field offset: 0x130
	[SerializeField]
	private AudioClip onPreDropItemClip; //Field offset: 0x138
	[SerializeField]
	private AudioClip onDropItemClip; //Field offset: 0x140
	[Header("Animation Settings")]
	public float startDelay; //Field offset: 0x148
	public float timeStep; //Field offset: 0x14C
	public float finishDelay; //Field offset: 0x150
	public float droppedRewardShowTime; //Field offset: 0x154
	public float preDropTime; //Field offset: 0x158
	public float finalPreDropDistance; //Field offset: 0x15C
	[Header("Looped Scroll Settings")]
	[SerializeField]
	private LootBoxRewardView droppedRewardView; //Field offset: 0x160
	[SerializeField]
	private LoopedScrollItemSelector itemSelector; //Field offset: 0x168
	[SerializeField]
	public UIPanel scrollPanel; //Field offset: 0x170
	[SerializeField]
	private UIScrollView scrollView; //Field offset: 0x178
	[SerializeField]
	private Transform scrollContent; //Field offset: 0x180
	[SerializeField]
	private UIWrapContent wrapContent; //Field offset: 0x188
	[SerializeField]
	private List<UIRect> anchoredToScrollPanel; //Field offset: 0x190
	[Header("Scroll Settings")]
	[SerializeField]
	private float maxScrollWidht; //Field offset: 0x198
	[SerializeField]
	private float screenWidhtOffset; //Field offset: 0x19C
	public float finalLapsCount; //Field offset: 0x1A0
	public float randomOffset; //Field offset: 0x1A4
	public float distanceDelta; //Field offset: 0x1A8
	public float scrollSpeed; //Field offset: 0x1AC
	public float scrollAcceleration; //Field offset: 0x1B0
	public int countForMiltipyer; //Field offset: 0x1B4
	public float deltaMiltipyer; //Field offset: 0x1B8
	public float maxFinalStepTime; //Field offset: 0x1BC
	private List<KeyValuePair`2<LootBoxRewardView, 专丗三丛丗不丟且专>> 丒不丒丑一丆上丟丝; //Field offset: 0x1C0
	private float 且丝万丏世丗丏三丝; //Field offset: 0x1C8
	private float 下丐丝业丏与上丄丈; //Field offset: 0x1CC
	private KeyValuePair<LootBoxRewardView, 专丗三丛丗不丟且专> 上世业且丁丝且丆丘; //Field offset: 0x1D0
	private Nullable<Vector3> 丁与上丟丈丗东丅万; //Field offset: 0x1E0
	private Nullable<Vector3> 丙与丈丅丞三上丄业; //Field offset: 0x1F0
	private float 万一三丕丝丛东丝丘; //Field offset: 0x200

	internal event Action 与下一世丟丑丑丑七
	{
		[CompilerGenerated]
		internal add { } //Length: 162
		[CompilerGenerated]
		internal remove { } //Length: 162
	}

	internal event Action<专丗三丛丗不丟且专> 丐丘七与丟丌丏丑不
	{
		[CompilerGenerated]
		internal add { } //Length: 186
		[CompilerGenerated]
		internal remove { } //Length: 186
	}

	internal event Action 丕丏东丁丆专东丛且
	{
		[CompilerGenerated]
		internal add { } //Length: 162
		[CompilerGenerated]
		internal remove { } //Length: 162
	}

	internal float 七丕丗丆丟世不丂丞
	{
		internal get { } //Length: 112
	}

	internal float 下丕丑不丐上丂丝丗
	{
		internal get { } //Length: 112
	}

	internal 上丕丂业丈丐七丆上 丕万丌丌丏丞丕丞丌
	{
		internal get { } //Length: 210
	}

	public LootBoxRewardsView_Roulette() { }

	public void ForceFinishAnimation() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void SetFinalTargetPosition() { }

	private void 一丄丏不丑东丞丗丐() { }

	[CompilerGenerated]
	internal void 万丄一业丟丙丆专丄(Action<专丗三丛丗不丟且专> 丞丟丙丅下万丒丙七) { }

	private void 丈丂七七丂与丅与不() { }

	private void 下丐丒且丈丅不丟丄() { }

	private void 丌不且丆世丕丐上一(Nullable<KeyValuePair`2<LootBoxRewardView, 专丗三丛丗不丟且专>> 与丟丒下上世丒丗上) { }

	[CompilerGenerated]
	internal void 丌丏上丄不三丘下丙(Action 丞丟丙丅下万丒丙七) { }

	internal float 与万丛万下丕丄丝且() { }

	internal 上丕丂业丈丐七丆上 丏丘丗世一不业不丄() { }

	private void 丏丙丞三丆丅业丗上() { }

	private float 丒世丁丁专丌业丄世(LootBoxRewardView 上世业且丁丝且丆丘) { }

	protected virtual void 专七业七丐专世丅丄() { }

	internal virtual void 专丞丁东与专不丄丏() { }

	[CompilerGenerated]
	private void 且丛丑丗丟东丁世丄() { }

	internal virtual void 世丅专与且万丌丗七(与与丂丝丝下丌丅上 下丏丕专丕丞世与丄) { }

	private void 世丛丐不丒丅丗不一() { }

	[CompilerGenerated]
	internal void 丙丄丈丗丏丄且世三(Action<专丗三丛丗不丟且专> 丞丟丙丅下万丒丙七) { }

	protected virtual void 丙丗丗不丐且与且万() { }

	private void 业丕丛上上业且丌不() { }

	private void 丛不业丑丒丛丈丛丟() { }

	internal float 丛丙丕丑三七专不下() { }

	[CompilerGenerated]
	internal void 丝丒不丆丙与丘丝三(Action 丞丟丙丅下万丒丙七) { }

	private float 丝丞世三下丗丏丟丆() { }

	[CompilerGenerated]
	internal void 丞专丐丅丈丈丅万丈(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal void 丟丁丄丘丕丟业丐丞(Action 丞丟丙丅下万丒丙七) { }

	[IteratorStateMachine(typeof(丄三七专丆丌东丅专))]
	protected virtual IEnumerator 丟七万丄丏丈丘丗丛() { }

}
