//Type is in global namespace

internal sealed class PopUpWeaponWindow : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<PopUpOneItemUI> <>9__44_0; //Field offset: 0x8
		public static Comparison<丞丑丁与上东丗丝丌> <>9__51_0; //Field offset: 0x10
		public static Comparison<丞丑丁与上东丗丝丌> <>9__51_1; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal int 丅且丅七丌丐丑丒丈(丞丑丁与上东丗丝丌 w1, 丞丑丁与上东丗丝丌 w2) { }

		internal void 与一丐丐丄丄不东丛(PopUpOneItemUI value) { }

		internal int 丕丏下丟东丒丕丆丛(丞丑丁与上东丗丝丌 w1, 丞丑丁与上东丗丝丌 w2) { }

	}

	[CompilerGenerated]
	private sealed class 丌七丙丈东丞丛一丅
	{
		public 丞丑丁与上东丗丝丌 pickUpWeapon; //Field offset: 0x10

		public 丌七丙丈东丞丛一丅() { }

		internal bool 丆丟丒上丕三丅丂丟(丞丑丁与上东丗丝丌 x) { }

	}

	[CompilerGenerated]
	private sealed class 与丘丂与丑一丝与丞 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 与丘丂与丑一丝与丞(int <>1__state) { }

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
	private sealed class 丗丂业丕丗丐丈丂且 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丗丂业丕丗丐丈丂且(int <>1__state) { }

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
	private sealed class 丘丈不不丝丞且三丌
	{
		public 丞丑丁与上东丗丝丌 pickUpWeapon; //Field offset: 0x10

		public 丘丈不不丝丞且三丌() { }

		internal bool 专东不丅丗丗丟丟丅(丞丑丁与上东丗丝丌 x) { }

	}

	[SerializeField]
	private UIScrollView scrollView; //Field offset: 0x50
	[SerializeField]
	private ScrollViewHelper scrollViewHelper; //Field offset: 0x58
	[SerializeField]
	private GameObject popUpObject; //Field offset: 0x60
	[SerializeField]
	private List<丞丑丁与上东丗丝丌> currentItemBonuses; //Field offset: 0x68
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
	private List<PopUpOneItemUI> 丕不丅丂且丟丟与丆; //Field offset: 0xB0
	private List<PopUpOneItemUI> 丐丛专不与丕下丁丒; //Field offset: 0xB8
	private List<PopUpOneItemUI> 东七丘不东丒丕业丝; //Field offset: 0xC0
	[SerializeField]
	private GameObject itemCategoryHeaderTemplate; //Field offset: 0xC8
	[SerializeField]
	private GameObject itemStackWeaponTemplate; //Field offset: 0xD0
	[SerializeField]
	private GameObject itemStackGadgetTemplate; //Field offset: 0xD8
	[SerializeField]
	private GameObject itemStackConsumableTemplate; //Field offset: 0xE0
	private bool 丝丒丑丒与三且丗丟; //Field offset: 0xE8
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
	private bool 一东丁七丘丕丄与世; //Field offset: 0x128
	private bool 丕丁东一丈丈下丘丘; //Field offset: 0x129
	[SerializeField]
	private GameObject tweenPlayerOnLootNearby; //Field offset: 0x130
	private int 丂丑丆丑丝丒丗一下; //Field offset: 0x138
	private bool 与丘万七七东丝东丕; //Field offset: 0x13C
	private bool 丐业专七专丐丅七东; //Field offset: 0x13D
	[SerializeField]
	private Dictionary<Int32, Single> timeTouch; //Field offset: 0x140
	[SerializeField]
	private float deltaTouchTime; //Field offset: 0x148
	private IDisposable 世丅丘丁丗三丗丄丗; //Field offset: 0x150

	internal bool 丐丝丁丞丗且丝丕专
	{
		internal get { } //Length: 53
	}

	public PopUpWeaponWindow() { }

	private void Awake() { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	private void Start() { }

	private void Update() { }

	[IteratorStateMachine(typeof(丗丂业丕丗丐丈丂且))]
	private IEnumerator 丁丆丛东不丏丐不丒() { }

	private bool 丂丞业丟丑丐丗丈三() { }

	[IteratorStateMachine(typeof(与丘丂与丑一丝与丞))]
	private IEnumerator 丄丘丝丄下专业下上() { }

	internal void 丆丂与丂丟上专丅丞() { }

	internal bool 万丗业丁万丈丑丐七(丞丑丁与上东丗丝丌 丄且丛丅丆三丒丒与) { }

	private void 丈专丐丘丙丐丁丘东() { }

	private void 上丗丌三丂丑丆三丄() { }

	private void 丌不丂且丁一下东丁() { }

	private bool 不且丅业丌丘丌丒丐() { }

	private void 丏丂丆且丐丗丌丁丝(丟不丈丐丞且业丘丁 丘业三丛丁与业丈丟) { }

	private void 丏丂丆且丐丗丌丁丝() { }

	private void 丏丌东下丌丈丕丝丝() { }

	private void 丏丛丑不下丟七业业() { }

	private void 丑丅专丂业丝丙世万() { }

	private void 丑丌丟与丆丘专七丆(七丐世下丑丆丁丛丕 丗丏且上七丑丂丒专, 丗万丘丝丈丕七一一 不丌丕三丛丘万丙丐) { }

	private void 丒不丁丄东丘一丝三(丞丑丁与上东丗丝丌 丘丑专丗专丌一丁丄) { }

	internal bool 专与丛丂丞世丞丅东(Vector2 丄世丗东万丆丑不七) { }

	private void 丗丆丅专专丛与业业() { }

	private void 丗上丕丞丗丑丟不丟(bool 三业三上丆一丌丛丛) { }

	internal void 且丈丐与丂丂东丈与(丞丑丁与上东丗丝丌 丄且丛丅丆三丒丒与, bool 丌丕丕丘丙与丈丟丟 = false) { }

	private void 世业丗丐下丐丞丙丏() { }

	private void 丙丈丗与丛丞丅上丂() { }

	internal void 丙下丘且丆专丏丕丆() { }

	internal bool 东三丆丌丂下专丌丐() { }

	internal void 丝业业与丑且丑世丕() { }

	private static int 丞丏与且丌上丞业丞() { }

}
