//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Drag and Drop Item")]
public class UIDragDropItem : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 世一丑丙丏丏业下丗 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UIDragDropItem <>4__this; //Field offset: 0x20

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
		public 世一丑丙丏丏业下丗(int <>1__state) { }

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

	internal enum 丛丈丟丑丙丅万丏丆 : int
	{
		None = 0,
		Horizontal = 1,
		Vertical = 2,
		PressAndHold = 3,
	}

	public static List<UIDragDropItem> draggedItems; //Field offset: 0x0
	internal bool 丅丁丈丗丞丞一丛专; //Field offset: 0x20
	public 丛丈丟丑丙丅万丏丆 restriction; //Field offset: 0x24
	public bool cloneOnDrag; //Field offset: 0x28
	[HideInInspector]
	public float pressAndHoldDelay; //Field offset: 0x2C
	public bool interactable; //Field offset: 0x30
	protected Transform 七三业专丙丄丝上丈; //Field offset: 0x38
	protected Transform 一丌丁丟丕与丆丛万; //Field offset: 0x40
	protected Collider 丄丄丙专丂万专丞丟; //Field offset: 0x48
	protected Collider2D 丐且丐丅万东丅丟丙; //Field offset: 0x50
	protected UIButton 丘丘丒丙丗三丗与下; //Field offset: 0x58
	protected UIRoot 七丁丗与丟丁丄三三; //Field offset: 0x60
	protected UIGrid 丑丘丄丒不一丒丙丐; //Field offset: 0x68
	protected UITable 丈上一不丂丐且丅丙; //Field offset: 0x70
	protected float 业一丝七丄不丏丆万; //Field offset: 0x78
	protected UIDragScrollView 不业下丘万丞东一七; //Field offset: 0x80
	protected bool 世业业一专丁丙七丂; //Field offset: 0x88
	protected bool 丄丅不丂三万不丁万; //Field offset: 0x89
	protected 丞丙丛东上丒一丈丐 三丈丏上万丐不丄三; //Field offset: 0x90

	private static UIDragDropItem() { }

	public UIDragDropItem() { }

	protected override void Awake() { }

	protected override void OnDisable() { }

	protected override void OnDrag(Vector2 delta) { }

	protected override void OnDragEnd() { }

	protected override void OnDragStart() { }

	protected override void OnEnable() { }

	protected override void OnPress(bool isPressed) { }

	protected override void Start() { }

	public override void StartDragging() { }

	public void StopDragging(GameObject 丂丄丝丂业一丝丆丟) { }

	protected override void Update() { }

	protected override void 丄专丐丝丅一丆万世(GameObject 业专且世丗万上丆东) { }

	protected override void 丄业七丁万丈丐丙丞() { }

	[IteratorStateMachine(typeof(世一丑丙丏丏业下丗))]
	protected IEnumerator 三丄丗丄丅丁丕东丛() { }

	protected override void 与丏世丁下丐丈丕丅(Vector2 一丏上丌丈丈丘万丁) { }

	protected override void 丙丄丗丙上业丐丐丝() { }

	protected override void 东七丏且下一东且丌(GameObject 万丄上丏业丈丈丝丕) { }

}
