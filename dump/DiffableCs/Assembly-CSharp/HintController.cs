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
		public 且业专东丏七丏三丁 showReason; //Field offset: 0x40
		public 且一丅丌丞一上丗与 hideReason; //Field offset: 0x44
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
		public 丄丗丕一丘丟丌丝专 labelPivot; //Field offset: 0xA4
		[HideInInspector]
		public string defaultSpriteName; //Field offset: 0xA8
		public bool enableColliders; //Field offset: 0xB0
		public GameObject collidersObj; //Field offset: 0xB8
		public 七与丝丗丌上东丞三 trainingStage; //Field offset: 0xC0

		public HintItem() { }

	}

	[CompilerGenerated]
	private sealed class 丂丂且专万丂丌丒东 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丂丂且专万丂丌丒东(int <>1__state) { }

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

	internal enum 丄业丏专丐业丈丏丅 : int
	{
		onStart = 0,
		onEnable = 1,
	}

	internal enum 且一丅丌丞一上丗与 : int
	{
		None = 0,
		ButtonClick = 1,
	}

	[CompilerGenerated]
	private sealed class 且丗下丈丞七上丑世 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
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
		public 且丗下丈丞七上丑世(int <>1__state) { }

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

	internal enum 且业专东丏七丏三丁 : int
	{
		New = 0,
		PlayerDay = 1,
		PlayerSession = 2,
		level = 3,
		TrainingStage = 4,
		OpenByScript = 5,
	}

	private static readonly List<HintController> 丝丌丐丆丟丆丑丒丕; //Field offset: 0x0
	internal static bool 不东不不丈丌丆丛丒; //Field offset: 0x8
	public 丄业丏专丐业丈丏丅 typeRegister; //Field offset: 0x20
	public HintObject hintObject; //Field offset: 0x28
	public HintItem[] hints; //Field offset: 0x30
	private readonly List<HintItem> 丁下丄丙丑不与三丕; //Field offset: 0x38
	private EventDelegate 丟丗丈专丌丛丟丐与; //Field offset: 0x40
	private HintItem 不丐丁不丁一一丒与; //Field offset: 0x48

	internal static bool 丄三丑丑丑丞三丄下
	{
		internal get { } //Length: 195
	}

	internal static HintController 上业三三专丝世业世
	{
		internal get { } //Length: 177
	}

	private static HintController() { }

	public HintController() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void ShowNext() { }

	[IteratorStateMachine(typeof(且丗下丈丞七上丑世))]
	public IEnumerable ShowNextD(float 丘丗丙上且三丒丏丛) { }

	private void Start() { }

	public void StartShow() { }

	internal void 丆三丟丕下一专丈专(string 丞七专万丞丐一三丒) { }

	private void 丈丑一一东丛与丒丄() { }

	internal static HintController 丌七丟丏万丟丁丟业() { }

	[IteratorStateMachine(typeof(丂丂且专万丂丌丒东))]
	private IEnumerable 与丛丂三丞丝丞丐业(float 丘丗丙上且三丒丏丛) { }

	internal void 丗丙下业且丅丈丄丅(string 丞七专万丞丐一三丒, float 丏一丒上丛丝丏三丌 = 0) { }

	internal static bool 丘丄丘不丂且丕世丟() { }

	internal void 业丐不万丙丙与丟东() { }

	private bool 东丘丏上丌与万丒丂(HintItem 一丞业丏丟丛丅万丟) { }

	internal void 丝且丆丅不万不一丈() { }

}
