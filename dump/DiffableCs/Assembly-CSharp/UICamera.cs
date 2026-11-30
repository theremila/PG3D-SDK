//Type is in global namespace

[AddComponentMenu("NGUI/UI/NGUI Event System (UICamera)")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class UICamera : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static 丞丐丌三七丙丕丈丙<丞七丌丁丄丂与丂丆> <>9__164_0; //Field offset: 0x8
		public static 丞丐丌三七丙丕丈丙<丞七丌丁丄丂与丂丆> <>9__164_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal int 七下丕丌三七丐丌丆(丞七丌丁丄丂与丂丆 r1, 丞七丌丁丄丂与丂丆 r2) { }

		internal int 丌丟丏一丛丙丐丈业(丞七丌丁丄丂与丂丆 r1, 丞七丌丁丄丂与丂丆 r2) { }

	}

	internal sealed class 丁丗丞业丁丈丒世与 : MulticastDelegate
	{

		public 丁丗丞业丁丈丒世与(object 业丌丑业下丑丄丑丛, IntPtr 东专丝丛下下专丁丗) { }

		public override IAsyncResult BeginInvoke(int 丏丛七专三丕丆世一, AsyncCallback 丑一丁丒丈丂丕丛丘, object 业丌丑业下丑丄丑丛) { }

		public override 丄丐丁丄专与丛丈与 EndInvoke(IAsyncResult 丐丈丗丗丟丟三丅丌) { }

		public override 丄丐丁丄专与丛丈与 Invoke(int 丏丛七专三丕丆世一) { }

	}

	internal sealed class 丂丆丆丂七丆一与丝 : MulticastDelegate
	{

		public 丂丆丆丂七丆一与丝(object 业丌丑业下丑丄丑丛, IntPtr 东专丝丛下下专丁丗) { }

		public override IAsyncResult BeginInvoke(Vector2 丏丟七东上上且丑且, AsyncCallback 丑一丁丒丈丂丕丛丘, object 业丌丑业下丑丄丑丛) { }

		public override void EndInvoke(IAsyncResult 丐丈丗丗丟丟三丅丌) { }

		public override void Invoke(Vector2 丏丟七东上上且丑且) { }

	}

	internal sealed class 丂丞丐业业丟万丒丁 : MulticastDelegate
	{

		public 丂丞丐业业丟万丒丁(object 业丌丑业下丑丄丑丛, IntPtr 东专丝丛下下专丁丗) { }

		public override IAsyncResult BeginInvoke(KeyCode 丞丝丒万丄上丒丅丑, AsyncCallback 丑一丁丒丈丂丕丛丘, object 业丌丑业下丑丄丑丛) { }

		public override bool EndInvoke(IAsyncResult 丐丈丗丗丟丟三丅丌) { }

		public override bool Invoke(KeyCode 丞丝丒万丄上丒丅丑) { }

	}

	internal sealed class 七万世丞专丟与下丕 : MulticastDelegate
	{

		public 七万世丞专丟与下丕(object 业丌丑业下丑丄丑丛, IntPtr 东专丝丛下下专丁丗) { }

		public override IAsyncResult BeginInvoke(GameObject 上且不丌万丒丛一丆, GameObject 且丄丐丄丒丌东丙万, AsyncCallback 丑一丁丒丈丂丕丛丘, object 业丌丑业下丑丄丑丛) { }

		public override void EndInvoke(IAsyncResult 丐丈丗丗丟丟三丅丌) { }

		public override void Invoke(GameObject 上且不丌万丒丛一丆, GameObject 且丄丐丄丒丌东丙万) { }

	}

	internal enum 七丒不丗丕丛业丂丛 : int
	{
		None = 0,
		Always = 1,
		BasedOnDelta = 2,
	}

	internal enum 七且东丈东万丑丈专 : int
	{
		World_3D = 0,
		UI_3D = 1,
		World_2D = 2,
		UI_2D = 3,
	}

	internal class 丄丐丁丄专与丛丈与
	{
		public int 丕丙丘七丞丟丙一专; //Field offset: 0x10
		public TouchPhase 丈东丏世丗丈丏丈丐; //Field offset: 0x14
		public Vector2 三三丟丝丕丝上丕专; //Field offset: 0x18
		public int 丙丛与丝丌丑丁下丁; //Field offset: 0x20

		public 丄丐丁丄专与丛丈与() { }

	}

	internal sealed class 丆丁丛下万丞丞丕丐 : MulticastDelegate
	{

		public 丆丁丛下万丞丞丕丐(object 业丌丑业下丑丄丑丛, IntPtr 东专丝丛下下专丁丗) { }

		public override IAsyncResult BeginInvoke(GameObject 上且不丌万丒丛一丆, Vector2 丏丟七东上上且丑且, AsyncCallback 丑一丁丒丈丂丕丛丘, object 业丌丑业下丑丄丑丛) { }

		public override void EndInvoke(IAsyncResult 丐丈丗丗丟丟三丅丌) { }

		public override void Invoke(GameObject 上且不丌万丒丛一丆, Vector2 丏丟七东上上且丑且) { }

	}

	internal sealed class 丆丐东丗与丂丌七上 : MulticastDelegate
	{

		public 丆丐东丗与丂丌七上(object 业丌丑业下丑丄丑丛, IntPtr 东专丝丛下下专丁丗) { }

		public override IAsyncResult BeginInvoke(AsyncCallback 丑一丁丒丈丂丕丛丘, object 业丌丑业下丑丄丑丛) { }

		public override void EndInvoke(IAsyncResult 丐丈丗丗丟丟三丅丌) { }

		public override void Invoke() { }

	}

	internal sealed class 丈丁上丝七丐业丆世 : MulticastDelegate
	{

		public 丈丁上丝七丐业丆世(object 业丌丑业下丑丄丑丛, IntPtr 东专丝丛下下专丁丗) { }

		public override IAsyncResult BeginInvoke(AsyncCallback 丑一丁丒丈丂丕丛丘, object 业丌丑业下丑丄丑丛) { }

		public override bool EndInvoke(IAsyncResult 丐丈丗丗丟丟三丅丌) { }

		public override bool Invoke() { }

	}

	internal sealed class 三丈丈丁丑万丕世丕 : MulticastDelegate
	{

		public 三丈丈丁丑万丕世丕(object 业丌丑业下丑丄丑丛, IntPtr 东专丝丛下下专丁丗) { }

		public override IAsyncResult BeginInvoke(AsyncCallback 丑一丁丒丈丂丕丛丘, object 业丌丑业下丑丄丑丛) { }

		public override void EndInvoke(IAsyncResult 丐丈丗丗丟丟三丅丌) { }

		public override void Invoke() { }

	}

	internal sealed class 上丘丞丈丐丐上丞丛 : MulticastDelegate
	{

		public 上丘丞丈丐丐上丞丛(object 业丌丑业下丑丄丑丛, IntPtr 东专丝丛下下专丁丗) { }

		public override IAsyncResult BeginInvoke(AsyncCallback 丑一丁丒丈丂丕丛丘, object 业丌丑业下丑丄丑丛) { }

		public override void EndInvoke(IAsyncResult 丐丈丗丗丟丟三丅丌) { }

		public override void Invoke() { }

	}

	internal sealed class 上丙三丈丏丂不丝丛 : MulticastDelegate
	{

		public 上丙三丈丏丂不丝丛(object 业丌丑业下丑丄丑丛, IntPtr 东专丝丛下下专丁丗) { }

		public override IAsyncResult BeginInvoke(GameObject 上且不丌万丒丛一丆, bool 丗丁丈丒丕三丗东丅, AsyncCallback 丑一丁丒丈丂丕丛丘, object 业丌丑业下丑丄丑丛) { }

		public override void EndInvoke(IAsyncResult 丐丈丗丗丟丟三丅丌) { }

		public override void Invoke(GameObject 上且不丌万丒丛一丆, bool 丗丁丈丒丕三丗东丅) { }

	}

	internal sealed class 不丒丒丞丏与丘丁下 : MulticastDelegate
	{

		public 不丒丒丞丏与丘丁下(object 业丌丑业下丑丄丑丛, IntPtr 东专丝丛下下专丁丗) { }

		public override IAsyncResult BeginInvoke(GameObject 上且不丌万丒丛一丆, AsyncCallback 丑一丁丒丈丂丕丛丘, object 业丌丑业下丑丄丑丛) { }

		public override void EndInvoke(IAsyncResult 丐丈丗丗丟丟三丅丌) { }

		public override void Invoke(GameObject 上且不丌万丒丛一丆) { }

	}

	internal sealed class 丑丟丒丝丝丏业东上 : MulticastDelegate
	{

		public 丑丟丒丝丝丏业东上(object 业丌丑业下丑丄丑丛, IntPtr 东专丝丛下下专丁丗) { }

		public override IAsyncResult BeginInvoke(AsyncCallback 丑一丁丒丈丂丕丛丘, object 业丌丑业下丑丄丑丛) { }

		public override int EndInvoke(IAsyncResult 丐丈丗丗丟丟三丅丌) { }

		public override int Invoke() { }

	}

	internal enum 丒丒与丙丂专下丝丟 : int
	{
		Mouse = 0,
		Touch = 1,
		Controller = 2,
	}

	internal class 世丌下世七丞丝不丕
	{
		public KeyCode 丞丝丒万丄上丒丅丑; //Field offset: 0x10
		public Vector2 丝不丗丙丏丌万丌丂; //Field offset: 0x14
		public Vector2 一世丝与业专七丛丈; //Field offset: 0x1C
		public Vector2 丏丟七东上上且丑且; //Field offset: 0x24
		public Vector2 丝丂万与丌丒东七世; //Field offset: 0x2C
		public Camera 丘且世上下丄丏业丄; //Field offset: 0x38
		public GameObject 丆世世丞丟丝丗丄丒; //Field offset: 0x40
		public GameObject 万与七丕丟丝万丒世; //Field offset: 0x48
		public GameObject 丏不七丁丑丞东丁下; //Field offset: 0x50
		public GameObject 丅丒丈丛下丙丌三丏; //Field offset: 0x58
		public bool 丘丂丅丆丞且下丏丄; //Field offset: 0x60
		public float 丆丟丝丌三一丗万丞; //Field offset: 0x64
		public float 东且万丕丙业与丈丙; //Field offset: 0x68
		public 七丒不丗丕丛业丂丛 三不丒丛丁丟与丒三; //Field offset: 0x6C
		public bool 丒丈一上丞丐专世丐; //Field offset: 0x70
		public bool 丐丘且三丏丆丅丂丂; //Field offset: 0x71
		public bool 三丗丛不丁万丘丏丙; //Field offset: 0x72
		public bool 丝丑丈不三三一一东; //Field offset: 0x73
		public int 专丌专丕丅丏丈丌下; //Field offset: 0x74
		public float 东丒丗丑下丌丙丟与; //Field offset: 0x78
		public float 业下丕丂丘业不丗丅; //Field offset: 0x7C

		public float 丁三丒丏丒一上专丂
		{
			 get { } //Length: 27
		}

		public bool 七丁丝丞业丛专丛丝
		{
			 get { } //Length: 326
		}

		public 世丌下世七丞丝不丕() { }

		public float 下万万东丆丙不丛业() { }

		public bool 业下丒丙丒丅万东丙() { }

	}

	internal sealed class 世世丁丕丆与丐丈丒 : MulticastDelegate
	{

		public 世世丁丕丆与丐丈丒(object 业丌丑业下丑丄丑丛, IntPtr 东专丝丛下下专丁丗) { }

		public override IAsyncResult BeginInvoke(string 丐下丄丆丏世丁一一, AsyncCallback 丑一丁丒丈丂丕丛丘, object 业丌丑业下丑丄丑丛) { }

		public override float EndInvoke(IAsyncResult 丐丈丗丗丟丟三丅丌) { }

		public override float Invoke(string 丐下丄丆丏世丁一一) { }

	}

	internal sealed class 丘丆上丅丂与丟丄丘 : MulticastDelegate
	{

		public 丘丆上丅丂与丟丄丘(object 业丌丑业下丑丄丑丛, IntPtr 东专丝丛下下专丁丗) { }

		public override IAsyncResult BeginInvoke(GameObject 上且不丌万丒丛一丆, float 丏丟七东上上且丑且, AsyncCallback 丑一丁丒丈丂丕丛丘, object 业丌丑业下丑丄丑丛) { }

		public override void EndInvoke(IAsyncResult 丐丈丗丗丟丟三丅丌) { }

		public override void Invoke(GameObject 上且不丌万丒丛一丆, float 丏丟七东上上且丑且) { }

	}

	[CompilerGenerated]
	private sealed class 丛万丘与丛一丕丛丒 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UICamera <>4__this; //Field offset: 0x20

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
		public 丛万丘与丛一丕丛丒(int <>1__state) { }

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

	internal sealed class 丝与一一与且丄丕丄 : MulticastDelegate
	{

		public 丝与一一与且丄丕丄(object 业丌丑业下丑丄丑丛, IntPtr 东专丝丛下下专丁丗) { }

		public override IAsyncResult BeginInvoke(GameObject 上且不丌万丒丛一丆, KeyCode 丞丝丒万丄上丒丅丑, AsyncCallback 丑一丁丒丈丂丕丛丘, object 业丌丑业下丑丄丑丛) { }

		public override void EndInvoke(IAsyncResult 丐丈丗丗丟丟三丅丌) { }

		public override void Invoke(GameObject 上且不丌万丒丛一丆, KeyCode 丞丝丒万丄上丒丅丑) { }

	}

	private struct 丞七丌丁丄丂与丂丆
	{
		public int 丄世一丏世与丟丝丑; //Field offset: 0x0
		public RaycastHit 丅丞下三丝丕万丙三; //Field offset: 0x4
		public Vector3 丟不丐三且丒且丙丕; //Field offset: 0x30
		public GameObject 上且不丌万丒丛一丆; //Field offset: 0x40

	}

	internal static HashSet<GameObject> 一丟不上丐丄丝万丌; //Field offset: 0x0
	public static 丞丛与丝丒丆上丘不<UICamera> list; //Field offset: 0x8
	public static 丂丞丐业业丟万丒丁 GetKeyDown; //Field offset: 0x10
	public static 丂丞丐业业丟万丒丁 GetKeyUp; //Field offset: 0x18
	public static 丂丞丐业业丟万丒丁 GetKey; //Field offset: 0x20
	public static 世世丁丕丆与丐丈丒 GetAxis; //Field offset: 0x28
	public static 丈丁上丝七丐业丆世 GetAnyKeyDown; //Field offset: 0x30
	public static 三丈丈丁丑万丕世丕 onScreenResize; //Field offset: 0x38
	public static 上丘丞丈丐丐上丞丛 onCustomInput; //Field offset: 0x40
	public static bool showTooltips; //Field offset: 0x48
	private static bool 丁丏丈丂丒专世东七; //Field offset: 0x49
	private static Vector2 上丗丞丑万丒丐丞丈; //Field offset: 0x4C
	public static Vector3 lastWorldPosition; //Field offset: 0x54
	public static RaycastHit lastHit; //Field offset: 0x60
	public static int lastHitFrame; //Field offset: 0x8C
	public static UICamera current; //Field offset: 0x90
	public static Camera currentCamera; //Field offset: 0x98
	public static 丆丐东丗与丂丌七上 onSchemeChange; //Field offset: 0xA0
	private static 丒丒与丙丂专下丝丟 丂丌丛丌丆丏丑丗丄; //Field offset: 0xA8
	public static int currentTouchID; //Field offset: 0xAC
	private static KeyCode 丘丘丛丘与丅丆丆专; //Field offset: 0xB0
	public static 世丌下世七丞丝不丕 currentTouch; //Field offset: 0xB8
	private static bool 世专丁专丂万丐丁丂; //Field offset: 0xC0
	private static GameObject 丂丞丙丂丌且专丑东; //Field offset: 0xC8
	public static GameObject fallThrough; //Field offset: 0xD0
	public static 不丒丒丞丏与丘丁下 onClick; //Field offset: 0xD8
	public static 不丒丒丞丏与丘丁下 onDoubleClick; //Field offset: 0xE0
	public static 上丙三丈丏丂不丝丛 onHover; //Field offset: 0xE8
	public static 上丙三丈丏丂不丝丛 onPress; //Field offset: 0xF0
	public static 上丙三丈丏丂不丝丛 onSelect; //Field offset: 0xF8
	public static 丘丆上丅丂与丟丄丘 onScroll; //Field offset: 0x100
	public static 丆丁丛下万丞丞丕丐 onDrag; //Field offset: 0x108
	public static 丆丁丛下万丞丞丕丐 onMovedThumb; //Field offset: 0x110
	public static 不丒丒丞丏与丘丁下 onDragStart; //Field offset: 0x118
	public static 七万世丞专丟与下丕 onDragOver; //Field offset: 0x120
	public static 七万世丞专丟与下丕 onDragOut; //Field offset: 0x128
	public static 不丒丒丞丏与丘丁下 onDragEnd; //Field offset: 0x130
	public static 七万世丞专丟与下丕 onDrop; //Field offset: 0x138
	public static 丝与一一与且丄丕丄 onKey; //Field offset: 0x140
	public static 丝与一一与且丄丕丄 onNavigate; //Field offset: 0x148
	public static 丆丁丛下万丞丞丕丐 onPan; //Field offset: 0x150
	public static 上丙三丈丏丂不丝丛 onTooltip; //Field offset: 0x158
	public static 丂丆丆丂七丆一与丝 onMouseMove; //Field offset: 0x160
	private static 世丌下世七丞丝不丕[] 丛丐丛下世丂万一业; //Field offset: 0x168
	public static 世丌下世七丞丝不丕 controller; //Field offset: 0x170
	public static List<世丌下世七丞丝不丕> activeTouches; //Field offset: 0x178
	private static List<Int32> 丑东丄丌丌丐世且且; //Field offset: 0x180
	private static int 丌丗丄丆丂不丆丅三; //Field offset: 0x188
	private static int 丏丆丈丏东下丏上丏; //Field offset: 0x18C
	private static GameObject 丈丑万三与丅丌专丙; //Field offset: 0x190
	private static float 丐丐一丏专且丐世丁; //Field offset: 0x198
	public static bool isDragging; //Field offset: 0x19C
	private static GameObject 丄上与丂丏丐丕丄世; //Field offset: 0x1A0
	private static GameObject 东业且丗丅上丟丛丛; //Field offset: 0x1A8
	private static GameObject 丒专丌与业丛丗丈丕; //Field offset: 0x1B0
	private static 丞七丌丁丄丂与丂丆 且上丝丒丈丘丟世丂; //Field offset: 0x1B8
	private static 丞丛与丝丒丆上丘不<丞七丌丁丄丂与丂丆> 丒丒丙与丗万丆丟且; //Field offset: 0x200
	private static Plane 三丒东世丄万丈与世; //Field offset: 0x208
	private static float 丑世与丘万与丑丂丒; //Field offset: 0x218
	private static int 专丁丈丐丑丂上丕丅; //Field offset: 0x21C
	private static RaycastHit[] 丞不丌下三丑丗丅丗; //Field offset: 0x220
	private static bool 丑且丅上丝丑业业丆; //Field offset: 0x228
	private static bool 且丕丟丒上丘世丈丛; //Field offset: 0x229
	public static 丑丟丒丝丝丏业东上 GetInputTouchCount; //Field offset: 0x230
	public static 丁丗丞业丁丈丒世与 GetInputTouch; //Field offset: 0x238
	private bool 丅与不丞丛不三丆丆; //Field offset: 0x20
	public 七且东丈东万丑丈专 eventType; //Field offset: 0x24
	public bool eventsGoToColliders; //Field offset: 0x28
	public LayerMask forcedEventReceiverMask; //Field offset: 0x2C
	public LayerMask eventReceiverMask; //Field offset: 0x30
	public bool debug; //Field offset: 0x34
	public bool useMouse; //Field offset: 0x35
	public bool useTouch; //Field offset: 0x36
	public bool allowMultiTouch; //Field offset: 0x37
	public bool useKeyboard; //Field offset: 0x38
	public bool useController; //Field offset: 0x39
	public bool stickyTooltip; //Field offset: 0x3A
	private float 丐下丑且与东丈万下; //Field offset: 0x3C
	public bool longPressTooltip; //Field offset: 0x40
	public float mouseDragThreshold; //Field offset: 0x44
	public float mouseClickThreshold; //Field offset: 0x48
	public float touchDragThreshold; //Field offset: 0x4C
	public float touchClickThreshold; //Field offset: 0x50
	public float rangeDistance; //Field offset: 0x54
	public string horizontalAxisName; //Field offset: 0x58
	public string verticalAxisName; //Field offset: 0x60
	public string horizontalPanAxisName; //Field offset: 0x68
	public string verticalPanAxisName; //Field offset: 0x70
	public string scrollAxisName; //Field offset: 0x78
	public bool commandClick; //Field offset: 0x80
	public KeyCode submitKey0; //Field offset: 0x84
	public KeyCode submitKey1; //Field offset: 0x88
	public KeyCode cancelKey0; //Field offset: 0x8C
	public KeyCode cancelKey1; //Field offset: 0x90
	public bool autoHideCursor; //Field offset: 0x94
	private Camera 丁丞丁七丂丈东丅业; //Field offset: 0x98
	private float 丐丙丁丌丘丗万三与; //Field offset: 0xA0

	[Obsolete("Use lastEventPosition instead. It handles controller input properly.")]
	public static Vector2 一业下丌丝丒丂丗丙
	{
		 get { } //Length: 93
		 set { } //Length: 102
	}

	public static bool 七丁丝丞业丛专丛丝
	{
		 get { } //Length: 1677
	}

	public static GameObject 七专丁与丙一世且丈
	{
		 get { } //Length: 1234
		 set { } //Length: 588
	}

	public static UICamera 丅且丗世丕丒丕业丆
	{
		 get { } //Length: 196
	}

	public Camera 丆与万丆丌专丂专专
	{
		 get { } //Length: 203
	}

	public static bool 丈丁丕且万丆万东上
	{
		 get { } //Length: 297
	}

	public static bool 丈七七丈与丘丕万不
	{
		 get { } //Length: 97
		 set { } //Length: 84
	}

	[Obsolete("Use delegates instead such as UICamera.onClick, UICamera.onHover, etc.")]
	public static GameObject 丈万三不与丙丒不丐
	{
		 get { } //Length: 82
		 set { } //Length: 116
	}

	public static GameObject 丈业且丄丂丑丕东丞
	{
		 get { } //Length: 476
		 set { } //Length: 2377
	}

	public static 丒丒与丙丂专下丝丟 上七丄丙且下下万与
	{
		 get { } //Length: 421
		 set { } //Length: 209
	}

	public static GameObject 上世丅业丕东丌不与
	{
		 get { } //Length: 332
		 set { } //Length: 2280
	}

	public static Vector2 不丆三丝丄七丘一丙
	{
		 get { } //Length: 422
		 set { } //Length: 102
	}

	public static UICamera 与三三丞丛丌下万丁
	{
		 get { } //Length: 359
	}

	[Obsolete("Use new OnDragStart / OnDragOver / OnDragOut / OnDragEnd events instead")]
	public bool 与丘丈丆丟丘丟丞丑
	{
		 get { } //Length: 3
	}

	public static int 丏万丏丞专丆专专且
	{
		 get { } //Length: 621
	}

	public static Camera 丏万丝一专下业世丒
	{
		 get { } //Length: 148
	}

	public static Ray 丕丈丏世丅丅业丒丞
	{
		 get { } //Length: 360
	}

	[Obsolete("Use either 'CountInputSources()' or 'activeTouches.Count'")]
	public static int 丕丘丁专丕丘丑丄丈
	{
		 get { } //Length: 64
	}

	private bool 世万丌丁万世世且业
	{
		private get { } //Length: 129
	}

	public static KeyCode 世专丕三业业下专业
	{
		 get { } //Length: 81
		 set { } //Length: 658
	}

	public static GameObject 丟丆丄丂且一丗且丈
	{
		 get { } //Length: 82
	}

	private static UICamera() { }

	public UICamera() { }

	private void Awake() { }

	public static int CountInputSources() { }

	public static UICamera FindCameraForLayer(int 丂丐丆上丐丙丒丞丂) { }

	public void GamepadClickProcess() { }

	public Camera get_cachedCamera() { }

	public static GameObject get_controllerNavigationObject() { }

	public static KeyCode get_currentKey() { }

	public static Ray get_currentRay() { }

	public static 丒丒与丙丂专下丝丟 get_currentScheme() { }

	public static bool get_disableController() { }

	public static int get_dragCount() { }

	public static UICamera get_eventHandler() { }

	public static UICamera get_first() { }

	public static GameObject get_genericEventHandler() { }

	public static GameObject get_hoveredObject() { }

	public static bool get_inputHasFocus() { }

	public static bool get_isOverUI() { }

	public static Vector2 get_lastEventPosition() { }

	public static Vector2 get_lastTouchPosition() { }

	public static Camera get_mainCamera() { }

	public static GameObject get_selectedObject() { }

	public bool get_stickyPress() { }

	public static GameObject get_tooltipObject() { }

	public static int get_touchCount() { }

	public static 世丌下世七丞丝不丕 GetMouse(int 不丌丕三丛丘万丙丐) { }

	public static 世丌下世七丞丝不丕 GetTouch(int 丟丝万丏丟丑丈丗业, bool 专世丝七丂丆且丞丗 = false) { }

	public static bool HideTooltip() { }

	public static bool IsHighlighted(GameObject 上且不丌万丒丛一丆) { }

	public static bool IsPressed(GameObject 上且不丌万丒丛一丆) { }

	private void LateUpdate() { }

	public static void Notify(GameObject 上且不丌万丒丛一丆, string 三专丈丏专下丐丙与, object 且丄丐丄丒丌东丙万) { }

	private void OnApplicationPause(bool 丟与丂丁丆万丅丟三) { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void ProcessMouse() { }

	public void ProcessOthers() { }

	public void ProcessTouch(bool 丏不七丁丑丞东丁下, bool 业丕不丕丞不专丂万) { }

	public void ProcessTouches() { }

	public static void Raycast(世丌下世七丞丝不丕 丄世丗东万丆丑不七) { }

	public static bool Raycast(Vector3 丁东与丝专七丏丈世) { }

	public static void RemoveTouch(int 丟丝万丏丟丑丈丗业) { }

	[IteratorStateMachine(typeof(丛万丘与丛一丕丛丒))]
	private IEnumerator ReturnAccesToScreenSize() { }

	public static void set_controllerNavigationObject(GameObject 丞丟丟上七丗不下丐) { }

	public static void set_currentKey(KeyCode 丞丟丟上七丗不下丐) { }

	public static void set_currentScheme(丒丒与丙丂专下丝丟 丞丟丟上七丗不下丐) { }

	public static void set_disableController(bool 丞丟丟上七丗不下丐) { }

	public static void set_genericEventHandler(GameObject 丞丟丟上七丗不下丐) { }

	public static void set_hoveredObject(GameObject 丞丟丟上七丗不下丐) { }

	public static void set_lastEventPosition(Vector2 丞丟丟上七丗不下丐) { }

	public static void set_lastTouchPosition(Vector2 丞丟丟上七丗不下丐) { }

	public static void set_selectedObject(GameObject 丞丟丟上七丗不下丐) { }

	public static bool ShowTooltip(GameObject 上且不丌万丒丛一丆) { }

	private void Start() { }

	private void Update() { }

	private void 丁丑丙专下东丒上万(bool 业丆东下丛丈丄丛万, float 世丐七万丟丌万七七) { }

	private static Rigidbody2D 丂万丈丑专丙上丁丐(Transform 丛丝丄丒丝丘丗丟丝) { }

	private bool 丄三丒丅丈与丏与丄(GameObject 上且不丌万丒丛一丆) { }

	private void 与丗丒丄东丙业世丑() { }

	private void 丏三丟丁丑丁世丏丘(bool 丏不七丁丑丞东丁下, float 且丘丑丐世丒丞丝七, float 世丐七万丟丌万七七) { }

	private bool 丒丅丏丄专丌三丘丝() { }

	private static Rigidbody 且丟东东丛上东丏丗(Transform 丛丝丄丒丝丘丗丟丝) { }

	private static int 丛丈丅不万下业丁业(KeyCode 七丈且一下丐且东丂, KeyCode 业丆丟不丅丛专丕世) { }

	private static int 丛丈丅不万下业丁业(KeyCode 丗丙业专下丂丂下丂, KeyCode 丕丒一丌一丟业丁丐, KeyCode 丗丙丂世东丅丐三业, KeyCode 上与与丏丑丞丗丒丅) { }

	private static int 丛丈丅不万下业丁业(string 丁丟业上一丂丕专丅) { }

	private static int 丞丐丌三七丙丕丈丙(UICamera 丛一丑三一下丌世与, UICamera 丆丅专一丑世丕丞丟) { }

	private static bool 丟三不丂丝下丆丝丙(Vector3 丙且万丗丝专专丂丝, GameObject 上且不丌万丒丛一丆) { }

	private static bool 丟三不丂丝下丆丝丙(ref 丞七丌丁丄丂与丂丆 不丛丙三与专且万不) { }

}
