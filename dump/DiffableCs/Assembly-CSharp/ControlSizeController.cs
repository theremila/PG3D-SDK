//Type is in global namespace

internal sealed class ControlSizeController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<UISprite, Boolean> <>9__22_0; //Field offset: 0x8
		public static Func<UISprite, Boolean> <>9__22_1; //Field offset: 0x10
		public static Func<UISprite, Int32> <>9__39_0; //Field offset: 0x18
		public static Func<UISprite, Boolean> <>9__44_0; //Field offset: 0x20
		public static Func<UISprite, Boolean> <>9__50_0; //Field offset: 0x28
		public static Func<UIBasicSprite, Boolean> <>9__50_1; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal bool 上丟丕丛世丘上丅丁(UIBasicSprite sp) { }

		internal bool 丒下丁丅上丛万丕世(UISprite b) { }

		internal bool 丗与丂丟丐丈丆丛丛(UISprite b) { }

		internal bool 世丐丅丌丗丙专丐丟(UISprite j) { }

		internal int 业三丁丞丁丆一业下(UISprite s) { }

		internal bool 丟丏业丁与丗专丌丑(UISprite j) { }

	}

	[CompilerGenerated]
	private sealed class 丌丙丌丌丄业丛丞丕
	{
		public ControlSizeController <>4__this; //Field offset: 0x10
		public ControlSize cs; //Field offset: 0x18

		public 丌丙丌丌丄业丛丞丕() { }

		internal 丌万东丝丙丝丈上丈 丆丛万丄万丂一下丈(UISprite j) { }

		internal bool 丝且丗丗丁不业丑丞(float w) { }

	}

	[CompilerGenerated]
	private sealed class 丕丏丄一不丂东丐且 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ControlSizeController <>4__this; //Field offset: 0x20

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
		public 丕丏丄一不丂东丐且(int <>1__state) { }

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

	internal const string 丗丞业世世丝世丄万; //Field offset: 0x0
	[CompilerGenerated]
	private static ControlSizeController <丛三七七丛世世丆丏>k__BackingField; //Field offset: 0x0
	internal const string 丆丗丗丟丄丈七业丕; //Field offset: 0x0
	private float 丄上丁世丁业丕丆丌; //Field offset: 0x20
	private float 世丝一丅万丄丑丆丕; //Field offset: 0x24
	private readonly float 丄丈且东丂丄下七丐; //Field offset: 0x28
	private readonly float 专丂丁丂丛上丗丟丆; //Field offset: 0x2C
	public UISprite _currentSprite; //Field offset: 0x30
	private List<丌万东丝丙丝丈上丈> 丈与丟丕上丞丌丂丆; //Field offset: 0x38
	private UISprite[] 万东三丄丞七丏丁丘; //Field offset: 0x40
	private float 丄丕丘且丅丌专丘业; //Field offset: 0x48
	private Boolean[] 七东东丏丁且不丒丆; //Field offset: 0x50
	public UISprite _brMap; //Field offset: 0x58
	public UISprite _weaponPanel; //Field offset: 0x60
	public UISprite[] _weaponPanelSprites; //Field offset: 0x68
	internal 丄上丂丛东不且丙七 与丁丗丗丆丕丂丞丗; //Field offset: 0x70
	internal 东丒丙业丆丗丝东丒 三丞七东与丒丛且丁; //Field offset: 0x78
	public ControlSizeView view; //Field offset: 0x80
	private Coroutine 一丟业专一丐丈东丛; //Field offset: 0x88

	internal static ControlSizeController 丑一三丏不丞上丅万
	{
		[CompilerGenerated]
		internal get { } //Length: 54
		[CompilerGenerated]
		internal set { } //Length: 81
	}

	public ControlSizeController() { }

	private void Awake() { }

	public void CheckAllButtonsForCollision() { }

	public bool CheckBRMapCollision(UISprite 上上丆丄东七专丄丐, Vector3 上丁丄东专丅丂丏下, int 丗丅不丝万丝丂丁上, out Vector2 丐丑丆丏丛丞与丅东) { }

	public bool CheckBRMapCollision(UISprite 上上丆丄东七专丄丐, Vector3 上丁丄东专丅丂丏下, int 丗丅不丝万丝丂丁上) { }

	public bool CheckWeaponPanelCollision(UISprite 上上丆丄东七专丄丐, Vector3 上丁丄东专丅丂丏下, int 丗丅不丝万丝丂丁上, bool 丌丑下丅丛三不七丞 = false) { }

	public bool CheckWeaponPanelCollision(UISprite 上上丆丄东七专丄丐, Vector3 上丁丄东专丅丂丏下, int 丗丅不丝万丝丂丁上, out Vector2 丐丑丆丏丛丞与丅东, bool 丌丑下丅丛三不七丞 = false) { }

	public void HandleAlphaSliderChanged(UISlider 丌丗丏丗专丑丛丈东) { }

	public void HandleCancelButton() { }

	public void HandleControlButton(UISprite 专下丌与丆丞丛世丗, UISlider 丌丗丏丗专丑丛丈东) { }

	public void HandleDefaultButton() { }

	public void HandleSaveButton() { }

	public void HandleSizeSliderChanged(UISlider 丌丗丏丗专丑丛丈东) { }

	private void OnDestroy() { }

	public void SaveControlSize() { }

	private void 丂丞丌且东丕丞丝丙(UISlider 丌丗丏丗专丑丛丈东, bool 丏丄世丈丘丏世万丐 = false) { }

	private bool 七丝丘丐万与丈丈且(UISprite 上上丆丄东七专丄丐, Vector2 上丁丄东专丅丂丏下, int 丗丅不丝万丝丂丁上, out Vector2 上东丕业丙丘丗丘丘, bool 业丂丄丙丏七丂丙万 = false) { }

	[CompilerGenerated]
	private float 丅丏丑业东丁下丏丗(UISprite 且丗丑丁万不不丐上) { }

	private bool 丆与丏丁丐丗丙丛丂(ButtonJoystickAdjust 下丘丅不不丟丘丁丅, 丌万东丝丙丝丈上丈 与丘丒丑丅且丟丄丑) { }

	private void 丈三七丏一丒丏万丒(UISprite 专下丌与丆丞丛世丗) { }

	private bool 三丘丙丄丐一一丆万(UISprite 上上丆丄东七专丄丐, Vector2 上丁丄东专丅丂丏下, int 丗丅不丝万丝丂丁上, out Vector2 丙三三不与丕丂七丂, bool 业丂丄丙丏七丂丙万 = false, bool 丌丑下丅丛三不七丞 = false, int 不丛三万丙丄丘专丕 = 0, int 东下丘一丛丙丙专丏 = 0) { }

	private bool 三丘丙丄丐一一丆万(UISprite 上上丆丄东七专丄丐, Vector2 上丁丄东专丅丂丏下, int 丗丅不丝万丝丂丁上, bool 丌丑下丅丛三不七丞 = false, int 不丛三万丙丄丘专丕 = 0, int 东下丘一丛丙丙专丏 = 0) { }

	private bool 三丘丙丄丐一一丆万(UISprite 上上丆丄东七专丄丐, Vector2 上丁丄东专丅丂丏下, int 丗丅不丝万丝丂丁上) { }

	private void 上丈三上丝与三丌丆(UISprite 专下丌与丆丞丛世丗, float 丌丌丘丏丏丘业业丐) { }

	private void 上丐丕万一丏一丁丑() { }

	private float 上专丁世丞丙专丟丁(UISprite 丑丑东且上不丅丛丙) { }

	[CompilerGenerated]
	internal static ControlSizeController 丌丗丆丌不丑丝世下() { }

	[CompilerGenerated]
	internal static void 丌且丏丗且丞丐丟东(ControlSizeController 丞丟丙丅下万丒丙七) { }

	internal void 丐与业丂万丗世丗丌() { }

	internal static void 专丏丛丐丗丄不丏不(bool 丞丄丌世丛世世丒一, Action 万丒下丒且丌业万七 = null) { }

	private void 丕东丂业丝丛丂丌丐(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	[IteratorStateMachine(typeof(丕丏丄一不丂东丐且))]
	private IEnumerator 丘丌丙丆与丅世七丒() { }

	private float 丞丏丑不东不丆丅三(float 专丈且七世丐不三丕, float 不丆上东丆东丘丆丒) { }

}
