namespace Rilisoft;

[RequireComponent(typeof(UIScrollView))]
public sealed class UIScrollMover : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<GameObject, Transform> <>9__13_0; //Field offset: 0x8
		public static Func<Transform, Single> <>9__14_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal Transform 三一三丏丏丟丈万丗(GameObject o) { }

		internal float 东丒丗上世丈万一丕(Transform i) { }

	}

	[CompilerGenerated]
	private sealed class 丁业三丆下丌专丐丟 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UIScrollMover <>4__this; //Field offset: 0x20
		public float offset; //Field offset: 0x28
		public float moveSpeed; //Field offset: 0x2C
		public Action onMoveEnded; //Field offset: 0x30
		public bool isHorizontal; //Field offset: 0x38
		public bool detectEmptySides; //Field offset: 0x39
		private Transform <panelTransform>5__2; //Field offset: 0x40
		private float <left>5__3; //Field offset: 0x48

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
		public 丁业三丆下丌专丐丟(int <>1__state) { }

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
	private GameObject _itemsContainer; //Field offset: 0x20
	private bool 丂丘万专一东丞三七; //Field offset: 0x28
	private UIScrollView 一世丅丄上一丕上丒; //Field offset: 0x30
	public bool DetectEmptySides; //Field offset: 0x38
	public bool InstantMoving; //Field offset: 0x39
	public float MoveSpeed; //Field offset: 0x3C

	public bool 下东万丁不一一丈丑
	{
		 get { } //Length: 5
	}

	private GameObject 丏七丗丘丆丌丕丏下
	{
		private get { } //Length: 239
	}

	public UIScrollMover() { }

	private void Awake() { }

	public bool get_IsMoving() { }

	public void MoveTo(int 丄一丄业下丗上丞丏, Action 丐丏丝七丏东业丂丅 = null) { }

	private void OnDisable() { }

	private void Start() { }

	[IteratorStateMachine(typeof(丁业三丆下丌专丐丟))]
	private IEnumerator 丄丁丒丁丂上丏丈丌(float 万丏丐丒七丁丙丈丕, bool 丁丄丆且上丛丗世丘, bool 且丟丆丗丙丕丏丈七, float 丛丞丌一丒且丑丛丈, Action 丐丏丝七丏东业丂丅) { }

	private GameObject 上上丛丛丏丅丏丗上() { }

	private void 上与丄丂不万上下丏() { }

	private IEnumerable<Transform> 与东丁一丞与与丟丏() { }

	[CompilerGenerated]
	private void 丘七丁丆丘丏丏世丅(UIGrid 上丐丄丞丏七且丂丈) { }

}
