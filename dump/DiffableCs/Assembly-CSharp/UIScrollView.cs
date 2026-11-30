//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Scroll View")]
[ExecuteInEditMode]
[RequireComponent(typeof(UIPanel))]
public class UIScrollView : MonoBehaviour
{
	internal enum 七丏丏下丐丌丟东下 : int
	{
		None = 0,
		Momentum = 1,
		MomentumAndSpring = 2,
	}

	internal enum 丗丒下丒丘丒丗丕七 : int
	{
		Horizontal = 0,
		Vertical = 1,
		Unrestricted = 2,
		Custom = 3,
	}

	internal sealed class 且丂专万丑丞业丗万 : MulticastDelegate
	{

		public 且丂专万丑丞业丗万(object 业丌丑业下丑丄丑丛, IntPtr 东专丝丛下下专丁丗) { }

		public override IAsyncResult BeginInvoke(AsyncCallback 丑一丁丒丈丂丕丛丘, object 业丌丑业下丑丄丑丛) { }

		public override void EndInvoke(IAsyncResult 丐丈丗丗丟丟三丅丌) { }

		public override void Invoke() { }

	}

	internal enum 丞专与万丏丒三丑三 : int
	{
		Always = 0,
		OnlyIfNeeded = 1,
		WhenDragging = 2,
	}

	public static 丞丛与丝丒丆上丘不<UIScrollView> list; //Field offset: 0x0
	[CompilerGenerated]
	private Action<Boolean> 丏丞丂丐专七丑丙丅; //Field offset: 0x20
	internal Action<Boolean> 东不丕东万上与丆丞; //Field offset: 0x28
	public 丗丒下丒丘丒丗丕七 movement; //Field offset: 0x30
	public 七丏丏下丐丌丟东下 dragEffect; //Field offset: 0x34
	public bool restrictWithinPanel; //Field offset: 0x38
	public bool disableDragIfFits; //Field offset: 0x39
	public bool smoothDragStart; //Field offset: 0x3A
	public bool iOSDragEmulation; //Field offset: 0x3B
	public float scrollWheelFactor; //Field offset: 0x3C
	public float momentumAmount; //Field offset: 0x40
	public float dampenStrength; //Field offset: 0x44
	public UIProgressBar horizontalScrollBar; //Field offset: 0x48
	public UIProgressBar verticalScrollBar; //Field offset: 0x50
	public 丞专与万丏丒三丑三 showScrollBars; //Field offset: 0x58
	public Vector2 customMovement; //Field offset: 0x5C
	public 与与丗丟下丌丟丙丛 contentPivot; //Field offset: 0x64
	public 且丂专万丑丞业丗万 onDragStarted; //Field offset: 0x68
	public 且丂专万丑丞业丗万 onDragFinished; //Field offset: 0x70
	public 且丂专万丑丞业丗万 onMomentumMove; //Field offset: 0x78
	public 且丂专万丑丞业丗万 onStoppedMoving; //Field offset: 0x80
	public 且丂专万丑丞业丗万 ScrollbarUpdating; //Field offset: 0x88
	[HideInInspector]
	[SerializeField]
	private Vector3 scale; //Field offset: 0x90
	[HideInInspector]
	[SerializeField]
	private Vector2 relativePositionOnReset; //Field offset: 0x9C
	protected Transform 七丘七丘丁丁专丄七; //Field offset: 0xA8
	protected UIPanel 丈丕丁与不丑业东丁; //Field offset: 0xB0
	protected Plane 上三丝三丆丐丒丅不; //Field offset: 0xB8
	protected Vector3 上丗丞丑万丒丐丞丈; //Field offset: 0xC8
	protected bool 丂丅丝三丟上丌丕东; //Field offset: 0xD4
	protected Vector3 丁丏下且七万丈丕丗; //Field offset: 0xD8
	protected float 丄七丄丏丟丛万丅丞; //Field offset: 0xE4
	protected Bounds 下丏丒丘专丟丅七三; //Field offset: 0xE8
	protected bool 丁丕丅丟业丁丁上丏; //Field offset: 0x100
	protected bool 上丑三一不丞上丗上; //Field offset: 0x101
	protected bool 丁丛丆丈丙丘丐东丞; //Field offset: 0x102
	protected int 一丙东丈丟丗万专世; //Field offset: 0x104
	protected Vector2 丅与丞不一且世三七; //Field offset: 0x108
	protected bool 丁丅不丏下丛上下东; //Field offset: 0x110
	public float moveRelativeValue; //Field offset: 0x114
	public bool constrained; //Field offset: 0x118
	public bool isExtended; //Field offset: 0x119
	[CompilerGenerated]
	private bool <丝丆丈丁丌不三三不>k__BackingField; //Field offset: 0x11A
	private bool 丈丑丂丑万丁业七世; //Field offset: 0x11B
	[HideInInspector]
	public UICenterOnChild centerOnChild; //Field offset: 0x120
	private float 万丝三丆业丏丄丟丟; //Field offset: 0x128

	internal event Action<Boolean> 丏丞丂丐专七丑丙丅
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	public override bool 丁丏丒三丑三丘丕万
	{
		 get { } //Length: 565
	}

	public override Bounds 丂丛业不丏上丒东不
	{
		 get { } //Length: 147
	}

	public bool 丅丅丏丟七丐下丘丘
	{
		 get { } //Length: 8
	}

	public bool 丅与丟万七丟七丄丘
	{
		 get { } //Length: 39
	}

	public UIPanel 三丄上丁丛七丝丄丛
	{
		 get { } //Length: 8
	}

	public bool 下丂与下专东丝丌丁
	{
		 get { } //Length: 39
	}

	public override bool 下丘丆与丅丙丆丂丌
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool 不世不丕丐丙丈上且
	{
		 get { } //Length: 20
	}

	public override bool 丒丙三丆丘东且东丑
	{
		 get { } //Length: 132
	}

	public override bool 丛且丄丘丂业丏七丆
	{
		 get { } //Length: 134
	}

	public Vector3 丞丈丕丏丕一丂丝七
	{
		 get { } //Length: 25
		 set { } //Length: 29
	}

	private static UIScrollView() { }

	public UIScrollView() { }

	private void Awake() { }

	public void DisableSpring() { }

	public void Drag() { }

	public override Bounds get_bounds() { }

	public bool get_canMoveHorizontally() { }

	public bool get_canMoveVertically() { }

	public Vector3 get_currentMomentum() { }

	[CompilerGenerated]
	public override bool get_disableMoving() { }

	public bool get_isDragging() { }

	public bool get_isPressed() { }

	public UIPanel get_panel() { }

	public override bool get_shouldMove() { }

	public override bool get_shouldMoveHorizontally() { }

	public override bool get_shouldMoveVertically() { }

	public void InvalidateBounds() { }

	private void LateUpdate() { }

	[ContextMenu("Log Bounds")]
	public override void LogBounds() { }

	[ContextMenu("Move Relative On Value")]
	public void Move() { }

	public void MoveAbsolute(Vector3 不丙世七业丅专丝与) { }

	public override void MoveRelative(Vector3 东业丑丒丐丈丝下丄) { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void OnPan(Vector2 丏丟七东上上且丑且) { }

	public void OnScrollBar() { }

	public void Press(bool 丏不七丁丑丞东丁下) { }

	[ContextMenu("Reset Clipping Position")]
	public void ResetPosition() { }

	[ContextMenu("Restrict")]
	public void Restrict() { }

	public bool RestrictWithinBounds(bool 丒丝上丌丌东丞万万) { }

	public bool RestrictWithinBounds(bool 丒丝上丌丌东丞万万, bool 丁万丕丒下下上下万, bool 丝丛三丙丕万上一丁) { }

	public void Scroll(float 丏丟七东上上且丑且) { }

	public void ScrollStick(Vector2 丏丟七东上上且丑且) { }

	public void set_currentMomentum(Vector3 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public override void set_disableMoving(bool 丞丟丟上七丗不下丐) { }

	public override void SetDragAmount(float 丈丞丗丞丞丂世丆丒, float 丅三丟丌不丙丙丆世, bool 丈丘世丏与丏丙世三) { }

	public static Vector3 SpringDampen(ref Vector3 上上与丈一七丂东丘, float 丈丞世业三丕丒丘三, float 丁三丒丏丒一上专丂) { }

	private void Start() { }

	public void StopMomentumForce() { }

	public void UpdatePosition() { }

	public override void UpdateScrollbars(bool 丞东一丒丏丁丑下业) { }

	public void UpdateScrollbars() { }

	private void 丆业丘丗一东三万专() { }

	protected void 下万专丒丑丂丈丐丁(UIProgressBar 一专丛三专不丄丞丗, float 且丈丐专丈专与下丒, float 三丂丞丈丑丑不丏丗, float 丞丗丘丟丅丄丑丌三, float 丆丛且丕三丙丗与东, bool 东与丒丁下丈丘丂丏) { }

	[CompilerGenerated]
	internal void 丏丛丅七丞丐丕专不(Action<Boolean> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal void 业一丁丁专七丝七丛(Action<Boolean> 丞丟丟上七丗不下丐) { }

	private void 业丏丈七丒丒丛丐丏() { }

}
