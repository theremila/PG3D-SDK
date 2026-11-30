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

		internal Transform 上丒丛丐丝丐丗世丑(GameObject o) { }

		internal float 丝丒业东丏丛丆丒丟(Transform i) { }

	}

	[CompilerGenerated]
	private sealed class 丛七丘上七专不丆丌 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丛七丘上七专不丆丌(int <>1__state) { }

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
	private bool 三丐丂上丙丗下丄三; //Field offset: 0x28
	private UIScrollView 丄丗上丁丗下不丛丟; //Field offset: 0x30
	public bool DetectEmptySides; //Field offset: 0x38
	public bool InstantMoving; //Field offset: 0x39
	public float MoveSpeed; //Field offset: 0x3C

	public bool 万丟上丌万丐丟万业
	{
		 get { } //Length: 5
	}

	private GameObject 不七丂下上丗丈丁丄
	{
		private get { } //Length: 239
	}

	public UIScrollMover() { }

	private void Awake() { }

	public bool get_IsMoving() { }

	public void MoveTo(int 世丞丘世三丐丄丙丝, Action 丏丕与下丙丏丐上丞 = null) { }

	private void OnDisable() { }

	private void Start() { }

	[IteratorStateMachine(typeof(丛七丘上七专不丆丌))]
	private IEnumerator 丄东七丘与丝丁丂一(float 丁下三世万东业丟丏, bool 世丒丄上七丝且业丐, bool 专世丟丝业且业上东, float 丛丌万不丌东丗专世, Action 丏丕与下丙丏丐上丞) { }

	[CompilerGenerated]
	private void 丏丆丙丄丝世万丒丌(UIGrid 上丈丕丙上丕丅东丂) { }

	private GameObject 丑一丝丌万与丛且丞() { }

	private IEnumerable<Transform> 专七上丏丆一丒丌上() { }

	private void 丝一丂丂丆专七丒丁() { }

}
