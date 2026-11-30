//Type is in global namespace

internal sealed class HintController : MonoBehaviour
{
	internal class HintItem
	{
		public string name; //Field offset: 0x10
		public GameObject target; //Field offset: 0x18
		public string hintText; //Field offset: 0x20
		public Vector3 relativeHintPosition; //Field offset: 0x28
		public Vector3 relativeLabelPosition; //Field offset: 0x34
		public 丌丌不丌三丝丛世丗 showReason; //Field offset: 0x40
		public 丁一专丐丄丟丟丆丌 hideReason; //Field offset: 0x44
		public UIButton[] buttonsToBlock; //Field offset: 0x48
		public GameObject[] objectsToHide; //Field offset: 0x50
		[HideInInspector]
		public Boolean[] buttonsState; //Field offset: 0x58
		[HideInInspector]
		public Boolean[] objActiveState; //Field offset: 0x60
		[HideInInspector]
		public UIButton targetButton; //Field offset: 0x68
		[HideInInspector]
		public UISprite targetSprite; //Field offset: 0x70
		[HideInInspector]
		public UISprite[] targetSprites; //Field offset: 0x78
		public float timeout; //Field offset: 0x80
		public bool indicateTarget; //Field offset: 0x84
		public bool manualRotateArrow; //Field offset: 0x85
		public bool scaleTween; //Field offset: 0x86
		public bool showLabelByCode; //Field offset: 0x87
		public Vector3 manualArrowRotation; //Field offset: 0x88
		public string indicatedSpriteName; //Field offset: 0x98
		public bool manualLabelPivot; //Field offset: 0xA0
		public 与与丗丟下丌丟丙丛 labelPivot; //Field offset: 0xA4
		[HideInInspector]
		public string defaultSpriteName; //Field offset: 0xA8
		public bool enableColliders; //Field offset: 0xB0
		public GameObject collidersObj; //Field offset: 0xB8
		public 与不丁丏不丛丛与与 trainingStage; //Field offset: 0xC0

		public HintItem() { }

	}

	internal enum 丁一专丐丄丟丟丆丌 : int
	{
		None = 0,
		ButtonClick = 1,
	}

	internal enum 丅丘专丐三丑丂丒丒 : int
	{
		onStart = 0,
		onEnable = 1,
	}

	internal enum 丌丌不丌三丝丛世丗 : int
	{
		New = 0,
		PlayerDay = 1,
		PlayerSession = 2,
		level = 3,
		TrainingStage = 4,
		OpenByScript = 5,
	}

	[CompilerGenerated]
	private sealed class 东丅业丐丂丁丄且七 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float delay; //Field offset: 0x24
		public float <>3__delay; //Field offset: 0x28
		public HintController <>4__this; //Field offset: 0x30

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
		public 东丅业丐丂丁丄且七(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 东丌丙丕丄丏不上且 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float delay; //Field offset: 0x24
		public float <>3__delay; //Field offset: 0x28
		public HintController <>4__this; //Field offset: 0x30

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
		public 东丌丙丕丄丏不上且(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private static readonly List<HintController> 丑丐丅丑丙与三丝世; //Field offset: 0x0
	internal static bool 丄丙丝上丆丗丂丒世; //Field offset: 0x8
	public 丅丘专丐三丑丂丒丒 typeRegister; //Field offset: 0x20
	public HintObject hintObject; //Field offset: 0x28
	public HintItem[] hints; //Field offset: 0x30
	private readonly List<HintItem> 丛丄丁丄丂且丗万与; //Field offset: 0x38
	private EventDelegate 丁东丙丝丏丝丌东丞; //Field offset: 0x40
	private HintItem 丐一三丝丞丂丏丒一; //Field offset: 0x48

	internal static HintController 下万丝丛业丁一丕丁
	{
		internal get { } //Length: 177
	}

	internal static bool 丞丞丞丘丏丂丅丘丕
	{
		internal get { } //Length: 195
	}

	private static HintController() { }

	public HintController() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void ShowNext() { }

	[IteratorStateMachine(typeof(东丌丙丕丄丏不上且))]
	public IEnumerable ShowNextD(float 丄专丄世与与丆丏丙) { }

	private void Start() { }

	public void StartShow() { }

	internal void 七丁下丞丑丙且一上() { }

	internal void 丅万丞不丒丛七丑丘() { }

	internal void 三不三丙且专丒丄丏(string 丐下丄丆丏世丁一一) { }

	internal void 三专丏丝丏丁丘丞一(string 丐下丄丆丏世丁一一, float 与丒丘一丌不万万丘 = 0) { }

	[IteratorStateMachine(typeof(东丅业丐丂丁丄且七))]
	private IEnumerable 丌丏丂丆上丂三丅且(float 丄专丄世与与丆丏丙) { }

	internal static bool 丐丈东丈专丌丂丕丘() { }

	internal static HintController 丑丝丗三丁丆上一上() { }

	private bool 且丕三丅丈世世下丘(HintItem 丙七丐东丑丆与丟丅) { }

	private void 丘丂丏丒丗丕丘丕丁() { }

}
