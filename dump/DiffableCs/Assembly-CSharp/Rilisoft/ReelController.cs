namespace Rilisoft;

public class ReelController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丂丆业丞三一丁业且 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丂丆业丞三一丁业且(int <>1__state) { }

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
	private sealed class 七丆丈丄丐丐万丁丕 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 七丆丈丄丐丐万丁丕(int <>1__state) { }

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

	private Vector4 丆丂丆丘丈与丅专且; //Field offset: 0x20
	private Action<Transform, Int32> 丑且丕丗丄丙三丂三; //Field offset: 0x30
	private int 丏丙丄丙且业专丛丄; //Field offset: 0x38
	private int 丄不七与丈与下与专; //Field offset: 0x3C
	[SerializeField]
	protected UIScrollView _scroll; //Field offset: 0x40
	private Coroutine 丞一专丄丑丄丏业丄; //Field offset: 0x48
	[SerializeField]
	protected AudioClip _spinClip; //Field offset: 0x50
	private Coroutine 丟丁丄丑世丈不且丏; //Field offset: 0x58
	private Func<Transform, Boolean> 七丐丁丙且丂丆上不; //Field offset: 0x60
	[SerializeField]
	private AnimationCurve _stopCurve; //Field offset: 0x68
	[SerializeField]
	private float _time; //Field offset: 0x70
	protected bool 丞丏丒丑丄一丘万丗; //Field offset: 0x74
	[SerializeField]
	protected UIWrapContent _wrap; //Field offset: 0x78
	private bool 专世丙丒业丟丕丄专; //Field offset: 0x80
	[SerializeField]
	private float spinClipPlayDelay; //Field offset: 0x84
	[CompilerGenerated]
	private bool <丘丄不丄丝丝丘东且>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private float <世丌丄世丌与且一下>k__BackingField; //Field offset: 0x8C
	[CompilerGenerated]
	private Action<Int32> 丁业丄丅丆东丑丐丛; //Field offset: 0x90

	public event Action<Int32> 丁业丄丅丆东丑丐丛
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	public private float 丄丐丁丈丟丁丟东丙
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private bool 丑不万与丁且丝世万
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public ReelController() { }

	[CompilerGenerated]
	public void add_OnFakeSpin(Action<Int32> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public float get_ScrollMoveTime() { }

	[CompilerGenerated]
	public bool get_ToCenterMoving() { }

	[CompilerGenerated]
	public void remove_OnFakeSpin(Action<Int32> 丞丟丙丅下万丒丙七) { }

	public void Spin(int 三业专丐丈东丙专三, int 上三且丏世丞丛万业, Action<Transform, Int32> 丞专三丕专万不世丏, Func<Transform, Boolean> 丕与丞且丝不丛丘业) { }

	[CompilerGenerated]
	private void 七不丏世丑丐丄丗专(bool 丞丟丙丅下万丒丙七) { }

	private void 丄业丅一一丙丝丘丗(Transform 上世业且丁丝且丆丘, bool 专丂丁丞丙世丘丈三) { }

	[CompilerGenerated]
	private void 丈丑丂丑一丞上业丕(float 丞丟丙丅下万丒丙七) { }

	private void 下丛丐丞丝丞丈丌业(int 三业专丐丈东丙专三) { }

	[IteratorStateMachine(typeof(七丆丈丄丐丐万丁丕))]
	private IEnumerator 丒丒东世丟丒不丞且() { }

	[IteratorStateMachine(typeof(丂丆业丞三一丁业且))]
	private IEnumerator 业丘七丈上丌三世专(GameObject 丕世上丌丆丌丑丆且, Vector3 上丑丘世专丗业东东, float 丗丅不丝万丝丂丁上) { }

}
