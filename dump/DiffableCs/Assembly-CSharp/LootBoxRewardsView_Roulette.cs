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

		internal void 丂且丛东丅与与三丆(UIRect x) { }

	}

	[CompilerGenerated]
	private sealed class 丑东丏丘丞丂丟丒丏 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丑东丏丘丞丂丟丒丏(int <>1__state) { }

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
	private sealed class 丘丈不不丝丞且三丌
	{
		public 上万业丂丑丒下业丁 reward; //Field offset: 0x10

		public 丘丈不不丝丞且三丌() { }

		internal bool 丌丆世业丆丂丁丐世(LootBoxRewardView x) { }

		internal bool 世丛丑不丞丏丄专丄(LootBoxRewardView x) { }

	}

	[CompilerGenerated]
	private Action 东丌下一一丒丙丕丝; //Field offset: 0x118
	[CompilerGenerated]
	private Action 丕丘下上万丝东丞上; //Field offset: 0x120
	[CompilerGenerated]
	private Action<上万业丂丑丒下业丁> 丆业丆东丞丐三丂丞; //Field offset: 0x128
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
	private List<KeyValuePair`2<LootBoxRewardView, 上万业丂丑丒下业丁>> 下丁专丞丂丒丙丄丈; //Field offset: 0x1C0
	private float 万丕丁丏丁丛东丁丈; //Field offset: 0x1C8
	private float 下专世丌丝上丒丑丞; //Field offset: 0x1CC
	private KeyValuePair<LootBoxRewardView, 上万业丂丑丒下业丁> 下丑丞丛丛丏世丐丆; //Field offset: 0x1D0
	private Nullable<Vector3> 丏三丑七世丑丏上世; //Field offset: 0x1E0
	private Nullable<Vector3> 专丂丕丟丅丅丘专丗; //Field offset: 0x1F0
	private float 丙且东丆丌丐丁丄三; //Field offset: 0x200

	internal event Action<上万业丂丑丒下业丁> 丆业丆东丞丐三丂丞
	{
		[CompilerGenerated]
		internal add { } //Length: 186
		[CompilerGenerated]
		internal remove { } //Length: 186
	}

	internal event Action 丕丘下上万丝东丞上
	{
		[CompilerGenerated]
		internal add { } //Length: 162
		[CompilerGenerated]
		internal remove { } //Length: 162
	}

	internal event Action 东丌下一一丒丙丕丝
	{
		[CompilerGenerated]
		internal add { } //Length: 162
		[CompilerGenerated]
		internal remove { } //Length: 162
	}

	internal float 丂且丕丝业且丏丆七
	{
		internal get { } //Length: 112
	}

	internal 丂七丙丟丛东丄丑丑 七且丞丕三丘丟专丏
	{
		internal get { } //Length: 210
	}

	internal float 丞业东上丙丒业丞且
	{
		internal get { } //Length: 112
	}

	public LootBoxRewardsView_Roulette() { }

	public void ForceFinishAnimation() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void SetFinalTargetPosition() { }

	private void 丁丄丘专丄丒七世丁() { }

	[CompilerGenerated]
	private void 丂丛不丘世业万一世() { }

	[CompilerGenerated]
	internal void 丄世丒丈丈世与与专(Action 丞丟丟上七丗不下丐) { }

	private float 丅丂万丁业业上丟丗(LootBoxRewardView 下丑丞丛丛丏世丐丆) { }

	[IteratorStateMachine(typeof(丑东丏丘丞丂丟丒丏))]
	protected virtual IEnumerator 丅丕万丂丅专丂丐丈() { }

	private void 丆丁东丘丙三丞丌丞() { }

	internal 丂七丙丟丛东丄丑丑 丈世上与丅世且一丘() { }

	internal float 下万下丘东丆丌丑丒() { }

	[CompilerGenerated]
	internal void 下上丝丟丗丙三丏不(Action 丞丟丟上七丗不下丐) { }

	private void 不丑丈业丏丄丄世丙() { }

	protected virtual void 不丞丈与丙七丌上一() { }

	protected virtual void 丐丆丄万丅一丒丄业() { }

	[CompilerGenerated]
	internal void 丐与世丙丘东东丏下(Action 丞丟丟上七丗不下丐) { }

	private void 丑丞丁丏丕丗丒丄下() { }

	[CompilerGenerated]
	internal void 专丌上世专丕丛上丈(Action<上万业丂丑丒下业丁> 丞丟丟上七丗不下丐) { }

	internal virtual void 专丛与丝七东丛不一() { }

	internal float 专丞一万丛丅丈丐丌() { }

	private float 丕丗丅丏下七丅丛丗() { }

	internal virtual void 丙一丈丞上万丑业丝(丐上万世丆丕丌上且 上专丘丙丐一丂丒丗) { }

	[CompilerGenerated]
	internal void 丙丄万丐丄专丁丌丅(Action<上万业丂丑丒下业丁> 丞丟丟上七丗不下丐) { }

	private void 丙上丑丟专一丝一丞() { }

	private void 东下丘丑丘丄丈丐丄() { }

	[CompilerGenerated]
	internal void 东丗丙东丒丘丛丕丄(Action 丞丟丟上七丗不下丐) { }

	private void 丞丗丐丟丞万东丑三(Nullable<KeyValuePair`2<LootBoxRewardView, 上万业丂丑丒下业丁>> 丐丄丗丑丗丁丆万丁) { }

	private void 丞丟世七丂丆东丁专() { }

}
