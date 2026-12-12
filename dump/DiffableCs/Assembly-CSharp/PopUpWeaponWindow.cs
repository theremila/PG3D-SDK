//Type is in global namespace

internal sealed class PopUpWeaponWindow : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<PopUpOneItemUI> <>9__44_0; //Field offset: 0x8
		public static Comparison<专丂不丅丂丄与丄丙> <>9__51_0; //Field offset: 0x10
		public static Comparison<专丂不丅丂丄与丄丙> <>9__51_1; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal int 丅丙丅专上上丄一丒(专丂不丅丂丄与丄丙 w1, 专丂不丅丂丄与丄丙 w2) { }

		internal void 上丏丐丝业丕丑丆丝(PopUpOneItemUI value) { }

		internal int 丟三丒丅丟丏下不丅(专丂不丅丂丄与丄丙 w1, 专丂不丅丂丄与丄丙 w2) { }

	}

	[CompilerGenerated]
	private sealed class 丄丑丆业东丗七万丑
	{
		public 专丂不丅丂丄与丄丙 pickUpWeapon; //Field offset: 0x10

		public 丄丑丆业东丗七万丑() { }

		internal bool 万万一丄一专丗丗丆(专丂不丅丂丄与丄丙 x) { }

	}

	[CompilerGenerated]
	private sealed class 丅丆三且丙下丏三七 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PopUpWeaponWindow <>4__this; //Field offset: 0x20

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
		public 丅丆三且丙下丏三七(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 丈丒七丟丁丞万丙丆 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PopUpWeaponWindow <>4__this; //Field offset: 0x20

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
		public 丈丒七丟丁丞万丙丆(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 丘丕丞丑且丘丘专上
	{
		public 专丂不丅丂丄与丄丙 pickUpWeapon; //Field offset: 0x10

		public 丘丕丞丑且丘丘专上() { }

		internal bool 业丐世丐东丗三丗丈(专丂不丅丂丄与丄丙 x) { }

	}

	[SerializeField]
	private UIScrollView scrollView; //Field offset: 0x50
	[SerializeField]
	private ScrollViewHelper scrollViewHelper; //Field offset: 0x58
	[SerializeField]
	private GameObject popUpObject; //Field offset: 0x60
	[SerializeField]
	private List<专丂不丅丂丄与丄丙> currentItemBonuses; //Field offset: 0x68
	[SerializeField]
	private GameObject itemsListGameObject; //Field offset: 0x70
	[SerializeField]
	private WidgetLayout oneItemUiWidgetLayout; //Field offset: 0x78
	[SerializeField]
	private UIPanel panel; //Field offset: 0x80
	[SerializeField]
	private List<PopUpOneItemUI> oneItemUiList; //Field offset: 0x88
	[SerializeField]
	private GameObject bgCollider; //Field offset: 0x90
	[SerializeField]
	private GameObject headerWeapons; //Field offset: 0x98
	[SerializeField]
	private GameObject headerGadgets; //Field offset: 0xA0
	[SerializeField]
	private GameObject headerConsumables; //Field offset: 0xA8
	private List<PopUpOneItemUI> 丆丒与专丛七丞丙丈; //Field offset: 0xB0
	private List<PopUpOneItemUI> 丞丑三世丗上世丒专; //Field offset: 0xB8
	private List<PopUpOneItemUI> 下下丛七下丞东丐丌; //Field offset: 0xC0
	[SerializeField]
	private GameObject itemCategoryHeaderTemplate; //Field offset: 0xC8
	[SerializeField]
	private GameObject itemStackWeaponTemplate; //Field offset: 0xD0
	[SerializeField]
	private GameObject itemStackGadgetTemplate; //Field offset: 0xD8
	[SerializeField]
	private GameObject itemStackConsumableTemplate; //Field offset: 0xE0
	private bool 丛丄丁与丙丅丄上丝; //Field offset: 0xE8
	[SerializeField]
	internal TouchButton openCloseTouchButton; //Field offset: 0xF0
	[SerializeField]
	private GameObject openWeaponIcon; //Field offset: 0xF8
	[SerializeField]
	private GameObject closeWeaponIcon; //Field offset: 0x100
	[SerializeField]
	private GameObject notificationWeaponCountObject; //Field offset: 0x108
	[SerializeField]
	private UILabel weaponCountLabel; //Field offset: 0x110
	[SerializeField]
	private TweenAlpha tweenAlphaForPanel; //Field offset: 0x118
	[SerializeField]
	private GamepadTipView gamepadTip; //Field offset: 0x120
	private bool 丙丕世业丞丄不丟一; //Field offset: 0x128
	private bool 丂丈丛丑上丘丗丘丗; //Field offset: 0x129
	[SerializeField]
	private GameObject tweenPlayerOnLootNearby; //Field offset: 0x130
	private int 下丌丙丗丈丌丁丂丞; //Field offset: 0x138
	private bool 丗丈不不丈上丗丈万; //Field offset: 0x13C
	private bool 丝丟世东世且丙丒丞; //Field offset: 0x13D
	[SerializeField]
	private Dictionary<Int32, Single> timeTouch; //Field offset: 0x140
	[SerializeField]
	private float deltaTouchTime; //Field offset: 0x148
	private IDisposable 专上业且专丐专一丄; //Field offset: 0x150

	internal bool 专丄丒丞丗专丒丌世
	{
		internal get { } //Length: 53
	}

	public PopUpWeaponWindow() { }

	private void Awake() { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	private void Start() { }

	private void Update() { }

	internal bool 丁与一丌丗下东东三(专丂不丅丂丄与丄丙 丂与丄丛丄东一上七) { }

	internal void 丁与丘丁丛万专丄丘() { }

	private void 丆下上专丆丛丈不丗() { }

	private void 丈丄七丆丏丆且丑上() { }

	private bool 下丆丁七丅丕不丆且() { }

	private void 下丝世丞丆丌一万七() { }

	[IteratorStateMachine(typeof(丅丆三且丙下丏三七))]
	private IEnumerator 不丞世业丛丌丙丅丈() { }

	internal void 丏丕丝东丐与丘专丅(专丂不丅丂丄与丄丙 丂与丄丛丄东一上七, bool 不下丟业七丕丛世业 = false) { }

	private static int 丐七丟丈丄东三丘丒() { }

	private void 丐丙丝业丏丄下三丁(与万世下丒丙业丝丌 七丏与七丆丐丞丞下, 与丐东丏上与丟与丞 丑丑东且上不丅丛丙) { }

	private void 丑下与丄丝东丂丅丏() { }

	internal void 丒三业丗丌丄世世下() { }

	internal bool 专万且专丕丑丆丙丂() { }

	internal void 丗且三丏丌且丐丂丟() { }

	private void 丗丘上丂下丕丂丁丛() { }

	private void 且丆丁世丕丑丆丏丆() { }

	[IteratorStateMachine(typeof(丈丒七丟丁丞万丙丆))]
	private IEnumerator 且不丛不丞与丂不丏() { }

	private void 且丏丘丛丛丝三丗东() { }

	private void 世丛且万丈一丐丅丒() { }

	private bool 丙丐丁世丟丝丏丙万() { }

	private void 丙世专丂七丄丐且丗() { }

	internal bool 业丘丛丈七不丈世业(Vector2 不丂万丕上丛丌丝丗) { }

	private void 丝不丗丐丑七专丁丛(bool 丑三且丗万丕丄丅且) { }

	private void 丝世丗丂丘东丟东上(专丂不丅丂丄与丄丙 丏丂丄世不丅万丘丝) { }

	private void 丞丂世丒丅下丂七与() { }

	private void 丞丂世丒丅下丂七与(丂万丙丟丒丕丒丒丁 丁丘东丞丈丗丟丁上) { }

}
