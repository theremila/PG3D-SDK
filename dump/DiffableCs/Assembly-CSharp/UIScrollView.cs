//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Scroll View")]
[ExecuteInEditMode]
[RequireComponent(typeof(UIPanel))]
public class UIScrollView : MonoBehaviour
{
	internal sealed class 丁丌丑丟丑丕丑下丄 : MulticastDelegate
	{

		public 丁丌丑丟丑丕丑下丄(object 万东丕丁不丆丟丌一, IntPtr 丆不丕丝丆丏丄上丟) { }

		public override IAsyncResult BeginInvoke(AsyncCallback 东七下丆且丗东丏丞, object 万东丕丁不丆丟丌一) { }

		public override void EndInvoke(IAsyncResult 丛丁丐丈不下丑丈丈) { }

		public override void Invoke() { }

	}

	internal enum 丂不丒丂丈丌丝丁与 : int
	{
		Always = 0,
		OnlyIfNeeded = 1,
		WhenDragging = 2,
	}

	internal enum 丆与丁丟丄丂丂丄丝 : int
	{
		Horizontal = 0,
		Vertical = 1,
		Unrestricted = 2,
		Custom = 3,
	}

	internal enum 业东丈丁万丘丏丄丁 : int
	{
		None = 0,
		Momentum = 1,
		MomentumAndSpring = 2,
	}

	public static 专丒三丂丘丞三三丂<UIScrollView> list; //Field offset: 0x0
	[CompilerGenerated]
	private Action<Boolean> 东三丞世三万丅丐三; //Field offset: 0x20
	internal Action<Boolean> 丞丑丟三业丆丂丕丑; //Field offset: 0x28
	public 丆与丁丟丄丂丂丄丝 movement; //Field offset: 0x30
	public 业东丈丁万丘丏丄丁 dragEffect; //Field offset: 0x34
	public bool restrictWithinPanel; //Field offset: 0x38
	public bool disableDragIfFits; //Field offset: 0x39
	public bool smoothDragStart; //Field offset: 0x3A
	public bool iOSDragEmulation; //Field offset: 0x3B
	public float scrollWheelFactor; //Field offset: 0x3C
	public float momentumAmount; //Field offset: 0x40
	public float dampenStrength; //Field offset: 0x44
	public UIProgressBar horizontalScrollBar; //Field offset: 0x48
	public UIProgressBar verticalScrollBar; //Field offset: 0x50
	public 丂不丒丂丈丌丝丁与 showScrollBars; //Field offset: 0x58
	public Vector2 customMovement; //Field offset: 0x5C
	public 丄丗丕一丘丟丌丝专 contentPivot; //Field offset: 0x64
	public 丁丌丑丟丑丕丑下丄 onDragStarted; //Field offset: 0x68
	public 丁丌丑丟丑丕丑下丄 onDragFinished; //Field offset: 0x70
	public 丁丌丑丟丑丕丑下丄 onMomentumMove; //Field offset: 0x78
	public 丁丌丑丟丑丕丑下丄 onStoppedMoving; //Field offset: 0x80
	public 丁丌丑丟丑丕丑下丄 ScrollbarUpdating; //Field offset: 0x88
	[HideInInspector]
	[SerializeField]
	private Vector3 scale; //Field offset: 0x90
	[HideInInspector]
	[SerializeField]
	private Vector2 relativePositionOnReset; //Field offset: 0x9C
	protected Transform 七三业专丙丄丝上丈; //Field offset: 0xA8
	protected UIPanel 专丟不丆一七专丛东; //Field offset: 0xB0
	protected Plane 丅丛万丂丆世丌三丌; //Field offset: 0xB8
	protected Vector3 丑不与丛专丑丄七丞; //Field offset: 0xC8
	protected bool 世业业一专丁丙七丂; //Field offset: 0xD4
	protected Vector3 丌丕丙世丒三丕丌丅; //Field offset: 0xD8
	protected float 业丅丏丆丝一丝丛丛; //Field offset: 0xE4
	protected Bounds 丛丏业上一与丌丘丛; //Field offset: 0xE8
	protected bool 丞丐三丄世丄上三不; //Field offset: 0x100
	protected bool 丙丙不且丕丗专丕丗; //Field offset: 0x101
	protected bool 下丐丒七与东丆丄三; //Field offset: 0x102
	protected int 世丛丛业丌且三丞丏; //Field offset: 0x104
	protected Vector2 与丄东丄东下丞不丂; //Field offset: 0x108
	protected bool 三业丑丟丈业东东丑; //Field offset: 0x110
	public float moveRelativeValue; //Field offset: 0x114
	public bool constrained; //Field offset: 0x118
	public bool isExtended; //Field offset: 0x119
	[CompilerGenerated]
	private bool <上丐且丘丞丞一丛丂>k__BackingField; //Field offset: 0x11A
	private bool 丈丅丑万世丘丏与丁; //Field offset: 0x11B
	[HideInInspector]
	public UICenterOnChild centerOnChild; //Field offset: 0x120
	private float 丕下不丈丛且东下丗; //Field offset: 0x128

	internal event Action<Boolean> 东三丞世三万丅丐三
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	public override Bounds 一丟丏丐丏丗且丌丛
	{
		 get { } //Length: 147
	}

	public bool 丁丟丗丏丑丙七丑不
	{
		 get { } //Length: 8
	}

	public override bool 丆丑一丗丕丑丄丛专
	{
		 get { } //Length: 565
	}

	public override bool 丈丅丆专丌丟丏丐东
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool 丈与丕专丄丏丗丗丛
	{
		 get { } //Length: 39
	}

	public Vector3 三丌丒丄丝不丑不丘
	{
		 get { } //Length: 25
		 set { } //Length: 29
	}

	public override bool 上丆七不下万丟丑丅
	{
		 get { } //Length: 132
	}

	public UIPanel 与丛丆丌与丞丂丗丐
	{
		 get { } //Length: 8
	}

	public override bool 丐与不丁丈不丛七丆
	{
		 get { } //Length: 134
	}

	public bool 丗丘丐丞丁三丈丅丒
	{
		 get { } //Length: 20
	}

	public bool 丘丐丏丑丌专七一不
	{
		 get { } //Length: 39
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

	public void MoveAbsolute(Vector3 丂丈万丕专丘三丌专) { }

	public override void MoveRelative(Vector3 专万丌丐世丒丞一专) { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void OnPan(Vector2 一丏上丌丈丈丘万丁) { }

	public void OnScrollBar() { }

	public void Press(bool 上丝上丏丟丑万丘丂) { }

	[ContextMenu("Reset Clipping Position")]
	public void ResetPosition() { }

	[ContextMenu("Restrict")]
	public void Restrict() { }

	public bool RestrictWithinBounds(bool 丐丆丗下丙世东业丅) { }

	public bool RestrictWithinBounds(bool 丐丆丗下丙世东业丅, bool 专业丈丗丂世不丞丂, bool 且世丑上世且丂丒丆) { }

	public void Scroll(float 一丏上丌丈丈丘万丁) { }

	public void ScrollStick(Vector2 一丏上丌丈丈丘万丁) { }

	public void set_currentMomentum(Vector3 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public override void set_disableMoving(bool 丞丟丙丅下万丒丙七) { }

	public override void SetDragAmount(float 丛丟丆丅丆丞丟丗丁, float 世下业丈东丟万丝丂, bool 丞上丁丌丂与丘丂丏) { }

	public static Vector3 SpringDampen(ref Vector3 丕丌丌一上丘丂与与, float 专且下业丞丟丝且丛, float 东丌丏丁丆七丐七东) { }

	private void Start() { }

	public void StopMomentumForce() { }

	public void UpdatePosition() { }

	public override void UpdateScrollbars(bool 丙世丒丕丝一三丘且) { }

	public void UpdateScrollbars() { }

	protected void 七业丆丒专丈丝丅七(UIProgressBar 丌丗丏丗专丑丛丈东, float 三丌丂丁丗上万丈三, float 丄世丕不不丄丈上丗, float 丙丟丙万丁不一丘丞, float 丁一万下与丟与业丗, bool 丒丒东与东丑且丌丄) { }

	[CompilerGenerated]
	internal void 丅三且丄世东万丛专(Action<Boolean> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal void 丆丁丂与万丂丘丌丞(Action<Boolean> 丞丟丙丅下万丒丙七) { }

	private void 丆丏与丕丗上丕下丆() { }

	private void 业且丘专丐丝丞丌东() { }

}
