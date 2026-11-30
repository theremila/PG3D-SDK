//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Drag and Drop Item")]
public class UIDragDropItem : MonoBehaviour
{
	internal enum 三丗下丌万丘与丞东 : int
	{
		None = 0,
		Horizontal = 1,
		Vertical = 2,
		PressAndHold = 3,
	}

	[CompilerGenerated]
	private sealed class 不丌东丝丂丌丄与专 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 不丌东丝丂丌丄与专(int <>1__state) { }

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

	public static List<UIDragDropItem> draggedItems; //Field offset: 0x0
	internal bool 丈丟丞专丆丏丐丌丒; //Field offset: 0x20
	public 三丗下丌万丘与丞东 restriction; //Field offset: 0x24
	public bool cloneOnDrag; //Field offset: 0x28
	[HideInInspector]
	public float pressAndHoldDelay; //Field offset: 0x2C
	public bool interactable; //Field offset: 0x30
	protected Transform 七丘七丘丁丁专丄七; //Field offset: 0x38
	protected Transform 丗丑丂一丂丅与七丄; //Field offset: 0x40
	protected Collider 丗丈丏丟七丘万丌世; //Field offset: 0x48
	protected Collider2D 丟丝丈丟上丗丝丞专; //Field offset: 0x50
	protected UIButton 下丌丛丒丌上与丈丟; //Field offset: 0x58
	protected UIRoot 且丘万丞丛且丈一丁; //Field offset: 0x60
	protected UIGrid 丕丏上七上专丁丏且; //Field offset: 0x68
	protected UITable 东丆三三丘丐丞下七; //Field offset: 0x70
	protected float 且丆与丈丗一专丕丛; //Field offset: 0x78
	protected UIDragScrollView 丘丈世丛专丗丒丙丑; //Field offset: 0x80
	protected bool 丂丅丝三丟上丌丕东; //Field offset: 0x88
	protected bool 丕丆业丝丐丕丏七万; //Field offset: 0x89
	protected 世丌下世七丞丝不丕 丞丂丛丕丑不丈丈下; //Field offset: 0x90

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

	public void StopDragging(GameObject 上且不丌万丒丛一丆) { }

	protected override void Update() { }

	protected override void 丂与丕丒丐丑丗丛一(GameObject 丌万且三丛丁丁丄丘) { }

	protected override void 上丞丏丟丐专万丝万(Vector2 丏丟七东上上且丑且) { }

	protected override void 与下丒业丟专业丒万() { }

	[IteratorStateMachine(typeof(不丌东丝丂丌丄与专))]
	protected IEnumerator 与世丗丌东丂丅丁丒() { }

	protected override void 丘丗丁丙且丐丕丏三(GameObject 专丑丄丘丝丛丑世丆) { }

	protected override void 丝且丗丞丝丏丝且不() { }

}
