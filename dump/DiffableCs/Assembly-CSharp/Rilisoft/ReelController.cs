namespace Rilisoft;

public class ReelController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丁且丄丗且上丗且万 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ReelController <>4__this; //Field offset: 0x20
		public GameObject obj; //Field offset: 0x28
		public Vector3 localOffset; //Field offset: 0x30
		private UIPanel <panel>5__2; //Field offset: 0x40
		private float <scrollTime>5__3; //Field offset: 0x48
		private float <timeElapsed>5__4; //Field offset: 0x4C
		private float <fakeSpinTimeElapsed>5__5; //Field offset: 0x50
		private int <fakeSpinsCounter>5__6; //Field offset: 0x54
		private Transform <panelTransform>5__7; //Field offset: 0x58
		private Vector3 <startPanelPosition>5__8; //Field offset: 0x60
		private Vector3 <endPanelPosition>5__9; //Field offset: 0x6C
		private Vector2 <startOffset>5__10; //Field offset: 0x78
		private Vector2 <endOffset>5__11; //Field offset: 0x80
		private float <acceleration>5__12; //Field offset: 0x88
		private int <prevElapsedItems>5__13; //Field offset: 0x8C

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
		public 丁且丄丗且上丗且万(int <>1__state) { }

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
	private sealed class 丞丆且丂专不丌丈丛 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ReelController <>4__this; //Field offset: 0x20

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
		public 丞丆且丂专不丌丈丛(int <>1__state) { }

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

	private Vector4 丟下丗丙丐丄丛丆丆; //Field offset: 0x20
	private Action<Transform, Int32> 丝丙丛丆与丂万丟且; //Field offset: 0x30
	private int 丑丙丁丒丗丅七丛丁; //Field offset: 0x38
	private int 丏丌下万丙专丄一丂; //Field offset: 0x3C
	[SerializeField]
	protected UIScrollView _scroll; //Field offset: 0x40
	private Coroutine 丕丙丏丈丐丙丆专丕; //Field offset: 0x48
	[SerializeField]
	protected AudioClip _spinClip; //Field offset: 0x50
	private Coroutine 丄业专丘丗丌万丟丝; //Field offset: 0x58
	private Func<Transform, Boolean> 丘丒丘丑丄丐丏丁一; //Field offset: 0x60
	[SerializeField]
	private AnimationCurve _stopCurve; //Field offset: 0x68
	[SerializeField]
	private float _time; //Field offset: 0x70
	protected bool 一七丑丌丁丘丙与不; //Field offset: 0x74
	[SerializeField]
	protected UIWrapContent _wrap; //Field offset: 0x78
	private bool 丁丑丙丑丄丌丌丝丏; //Field offset: 0x80
	[SerializeField]
	private float spinClipPlayDelay; //Field offset: 0x84
	[CompilerGenerated]
	private bool <丏丌丟上东不丝东丐>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private float <万丞丌丑丗丅丆丝下>k__BackingField; //Field offset: 0x8C
	[CompilerGenerated]
	private Action<Int32> 丒丑丄丟丟丁丘下丕; //Field offset: 0x90

	public event Action<Int32> 丒丑丄丟丟丁丘下丕
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	public private float 丅不丆东丑丂丛与下
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private bool 丑丝丒万丐专一丌丕
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public ReelController() { }

	[CompilerGenerated]
	public void add_OnFakeSpin(Action<Int32> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public float get_ScrollMoveTime() { }

	[CompilerGenerated]
	public bool get_ToCenterMoving() { }

	[CompilerGenerated]
	public void remove_OnFakeSpin(Action<Int32> 丞丟丟上七丗不下丐) { }

	public void Spin(int 丐丅丄三下东且丏不, int 专丕丗专上世丝一且, Action<Transform, Int32> 下七万丅业丘下丏上, Func<Transform, Boolean> 丁丁丒丝丂丂丅丄七) { }

	private void 丁丆业丑丏三丌丈丙(int 丐丅丄三下东且丏不) { }

	[IteratorStateMachine(typeof(丞丆且丂专不丌丈丛))]
	private IEnumerator 丁三丒丕世且丕丗丞() { }

	[IteratorStateMachine(typeof(丁且丄丗且上丗且万))]
	private IEnumerator 丄丁三万丄与丐丙丝(GameObject 且丄丐丄丒丌东丙万, Vector3 丁丆下世下一丐丟丒, float 丘丒下丛丒丂丅丄丐) { }

	[CompilerGenerated]
	private void 丕丅丛丐丆专丙专丑(float 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private void 丘丝丒丑三丅丌上丝(bool 丞丟丟上七丗不下丐) { }

	private void 丟七丆丘东丝东丘与(Transform 下丑丞丛丛丏世丐丆, bool 丒三下万丌丈不丈丆) { }

}
