//Type is in global namespace

internal sealed class SimpleRowClearProgressView : SimpleProgressView
{
	[CompilerGenerated]
	private sealed class 上且丌丆丆丁丂三丘
	{
		public SimpleRowClearProgressView <>4__this; //Field offset: 0x10
		public int row; //Field offset: 0x18
		public Func<Int32, Boolean> <>9__0; //Field offset: 0x20

		public 上且丌丆丆丁丂三丘() { }

		internal bool 丑上不专下且丅丒丗(int col) { }

	}

	[CompilerGenerated]
	private sealed class 与七丏丗东丂且丁丆 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public SimpleRowClearProgressView <>4__this; //Field offset: 0x20
		public int rowToRemove; //Field offset: 0x28
		private int <maxPerRow>5__2; //Field offset: 0x2C
		private int <row>5__3; //Field offset: 0x30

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
		public 与七丏丗东丂且丁丆(int <>1__state) { }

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
	private sealed class 专一丈下东上丛丏丘
	{
		public int i; //Field offset: 0x10
		public Func<Int32, Boolean> <>9__0; //Field offset: 0x18

		public 专一丈下东上丛丏丘() { }

		internal bool 丟丟丄七丞丙与专且(int x) { }

	}

	[SerializeField]
	private int gridRows; //Field offset: 0x180
	[SerializeField]
	private float rowClearAnimationDuration; //Field offset: 0x184
	[SerializeField]
	private float cellMoveAnimationDuration; //Field offset: 0x188
	[SerializeField]
	private float rowsMoveDelay; //Field offset: 0x18C
	[SerializeField]
	private AnimationCurve rowClearCurve; //Field offset: 0x190
	[SerializeField]
	private AnimationCurve cellMoveCurve; //Field offset: 0x198
	[SerializeField]
	private GameObject rowClearEffectPrefab; //Field offset: 0x1A0
	[SerializeField]
	private Transform effectsContainer; //Field offset: 0x1A8
	[SerializeField]
	private GameObject uiBlocker; //Field offset: 0x1B0
	private BaseProgressCellView[2] 丕丛世下世丂上一丌; //Field offset: 0x1B8
	private List<BaseProgressCellView> 下丘丙一三丑丈丆世; //Field offset: 0x1C0

	private List<七世丒丂不万上丅东> 世丆丐丒丑丞丞丆丑
	{
		private get { } //Length: 53
	}

	public SimpleRowClearProgressView() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	private List<Int32> 丂东丆丄万世三丗丑() { }

	private List<七世丒丂不万上丅东> 丄丂且丌且与丆丗丅() { }

	private BaseProgressCellView 三东七丗丙且世丂丟(七世丒丂不万上丅东 丐下丝丁丁丏丆万丁, int 专下七丈丑丝东丛业, int 丁丐丙专一丌丒丘丞, int 丝丈万丆专丛丅丕不) { }

	private static bool 上与丙丌丝东丝丈丙() { }

	[IteratorStateMachine(typeof(与七丏丗东丂且丁丆))]
	private IEnumerator 丏万丘业丝东且一东(int 丆丆三丐丝丏上一专) { }

	protected virtual void 专丛与丝七东丛不一() { }

	private Vector3 丗丄一业丛一万下专(int 专下七丈丑丝东丛业, int 丁丐丙专一丌丒丘丞) { }

	protected virtual void 业丁丞上丅丕专三丄() { }

	private void 业丙丞下丘丗丛丝东(七世丒丂不万上丅东 丐下丝丁丁丏丆万丁, 丏丄上丑丆丏丝丘业 上东丄世丂丁七丈丝) { }

	private BaseProgressCellView 丛七上七七上七丅丂(七世丒丂不万上丅东 丐下丝丁丁丏丆万丁, int 丝丈万丆专丛丅丕不) { }

	private void 丛丅丏丈丞万丝且万() { }

	private static bool 东一丝下丗不七业丝() { }

	private void 丞丕丙丐一且业下丕() { }

	private void 丟丑与丘丌丞万丙丄() { }

}
