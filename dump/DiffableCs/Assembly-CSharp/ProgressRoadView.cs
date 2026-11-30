//Type is in global namespace

internal sealed class ProgressRoadView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<下丕丄丒丄上一丑丒, Boolean> <>9__86_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 丁丌丁丐且万丄万业(下丕丄丒丄上一丑丒 x) { }

	}

	[CompilerGenerated]
	private sealed class 下三丅下专丌专丙丟
	{
		public int currentPointIndex; //Field offset: 0x10

		public 下三丅下专丌专丙丟() { }

		internal bool 专丂专丗丕丈丏丘七(EndlessScrollCellDynamic x) { }

	}

	[CompilerGenerated]
	private sealed class 丗丒丆丈上丂丁世丗
	{
		public int indexOfCurrentPointData; //Field offset: 0x10

		public 丗丒丆丈上丂丁世丗() { }

		internal bool 丑丒下丈东丑世丐丛(EndlessScrollCellDynamic x) { }

	}

	[CompilerGenerated]
	private sealed class 丙丞一丘与丛丛丒七 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ProgressRoadView <>4__this; //Field offset: 0x20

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
		public 丙丞一丘与丛丛丒七(int <>1__state) { }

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
	private static ProgressRoadView <专业东丑丐丘丈丞丟>k__BackingField; //Field offset: 0x0
	private static bool 丆丕丅丑丏丈丁丘丌; //Field offset: 0x8
	[CompilerGenerated]
	private static Action 业丝三丐丟上丛丙丗; //Field offset: 0x10
	[CompilerGenerated]
	private Action 丐与万上与与丝丆丙; //Field offset: 0x50
	public UIPanel mainPanel; //Field offset: 0x58
	public UIPanel sizePanel; //Field offset: 0x60
	[SerializeField]
	private EndlessScrollDynamic _roadScroll; //Field offset: 0x68
	[SerializeField]
	private ScrollViewHelper _scrollHelper; //Field offset: 0x70
	[SerializeField]
	private ProgressRoadPointInfoView pointInfoView; //Field offset: 0x78
	[SerializeField]
	private ProgressRoadLevelUpView levelUpView; //Field offset: 0x80
	[SerializeField]
	private ProgressRoadXpView xpView; //Field offset: 0x88
	[SerializeField]
	private ProgressRoadFloatingView _floatingView; //Field offset: 0x90
	[SerializeField]
	internal SimpleBunner veteranHintPanel; //Field offset: 0x98
	[SerializeField]
	private float barFillSpeed; //Field offset: 0xA0
	[SerializeField]
	private float startAnimationsDelay; //Field offset: 0xA4
	[SerializeField]
	private float animationSpeedMultiplier; //Field offset: 0xA8
	[SerializeField]
	private int animationSpeedThreshold; //Field offset: 0xAC
	[SerializeField]
	private GameObject _leftNavigateContainer; //Field offset: 0xB0
	[SerializeField]
	private GameObject _rightNavigateContainer; //Field offset: 0xB8
	[SerializeField]
	private GameObject _buttonToVeteranChestContainer; //Field offset: 0xC0
	public int _targetedProgress_DEBUG; //Field offset: 0xC8
	private int 东丟东世丌世丗丏丞; //Field offset: 0xCC
	private int 丕三丒业丐上丅专不; //Field offset: 0xD0
	private int 丅丘丘丞丈丐万丞丑; //Field offset: 0xD4
	private bool 丟专万丌丕丌丅万丂; //Field offset: 0xD8
	private ProgressRoadPointView 不专不丆下上万丝丒; //Field offset: 0xE0
	[SerializeField]
	private PGPlaySound showRewardsSound; //Field offset: 0xE8
	[SerializeField]
	private List<GameObject> enableOnAnimation; //Field offset: 0xF0
	[SerializeField]
	private List<GameObject> disableOnAnimation; //Field offset: 0xF8
	[SerializeField]
	private GameObject backButton; //Field offset: 0x100
	[SerializeField]
	private GameObject continueButton; //Field offset: 0x108
	[SerializeField]
	public List<UIRect> rectsToUpdate; //Field offset: 0x110
	[SerializeField]
	private GameObject tpGo; //Field offset: 0x118
	private bool 丙丗与且丅下专七丛; //Field offset: 0x120
	private int 丞丗丕丌世丄丐一与; //Field offset: 0x124
	private int 丄丟且一丕丑丆丒世; //Field offset: 0x128
	private IDisposable 一丏丑丛且丙丄丒丝; //Field offset: 0x130
	private Coroutine 丙丑丏丞丄丄七丞七; //Field offset: 0x138
	private List<下丕丄丒丄上一丑丒> 丄丝万丗业丒丁与丟; //Field offset: 0x140
	[SerializeField]
	private UIScrollView scrollView; //Field offset: 0x148
	[SerializeField]
	private UIPanel scrollPanel; //Field offset: 0x150
	private float 丂丞丌丑且丄东业万; //Field offset: 0x158
	private float 七丑世一丁丈七世丟; //Field offset: 0x15C
	private float 丝丕丄丆东与丏丘丄; //Field offset: 0x160
	[SerializeField]
	private AudioListener audioListener; //Field offset: 0x168

	internal event Action 丐与万上与与丝丆丙
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal static event Action 业丝三丐丟上丛丙丗
	{
		[CompilerGenerated]
		internal add { } //Length: 184
		[CompilerGenerated]
		internal remove { } //Length: 184
	}

	public int 一万不专丏丒东丑下
	{
		 get { } //Length: 13
	}

	private ProgressRoadPointView 丂下业业专丄三丏丘
	{
		private get { } //Length: 8
	}

	public int 丅丘丘下丌丙丞上丘
	{
		 get { } //Length: 290
	}

	public int 丆丙丅与七丄丕东丙
	{
		 get { } //Length: 7
	}

	public static bool 万世业下丑世下业东
	{
		 get { } //Length: 55
	}

	public int 丌世一丂丐东万丐丌
	{
		 get { } //Length: 7
	}

	internal static ProgressRoadView 丒丘丆丒丟丕万东东
	{
		[CompilerGenerated]
		internal get { } //Length: 54
		[CompilerGenerated]
		private set { } //Length: 81
	}

	public int 丗不丂丞丕万丌下丕
	{
		 get { } //Length: 7
	}

	public bool 且丑七丘七与一丌三
	{
		 get { } //Length: 8
	}

	public ProgressRoadView() { }

	private void Awake() { }

	public int get_AddedProgress() { }

	public int get_AnimatedProgress() { }

	public bool get_AnimationInProgress() { }

	public int get_CurrentViewProgress() { }

	public int get_InitialViewProgress() { }

	public static bool get_IsActive() { }

	public int get_TargetedViewProgress() { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void ScrollToCurrentPoint() { }

	public void ShowLevelUpInfo(下丕丄丒丄上一丑丒 且丞一丛专丁丟丟丈) { }

	public void ShowPointInfo(List<下丕丄丒丄上一丑丒> 且丞一丛专丁丟丟丈) { }

	public void ShowPointInfo(下丕丄丒丄上一丑丒 丐下业丞丞丏且东万) { }

	public void U_Back() { }

	public void U_OpenVeteranChest() { }

	public void UpdateRects() { }

	private void 一丁丁与东丗丙东丂() { }

	private void 丂上丆三且丛丕三万() { }

	private ProgressRoadPointView 丂世与丆丆丒不丐丅() { }

	private void 丂丝下丆专不东万丂(ProgressRoadPointView 东不丗丙丂丝丟丛三) { }

	private bool 丆丛丞丘业丝丄且业(int 丏丛七专三丕丆世一) { }

	private ProgressRoadPointView 丈东七万丞丟丗专丌() { }

	private void 三丄丕丟丕三业丞丝() { }

	private void 三丑与丑丆七丙下七() { }

	private void 三丘丁下丝东丟丟业() { }

	[CompilerGenerated]
	internal static void 上一且丙丝东世丕丝(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal void 上丅丌七世万丙丑丄(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal void 上丗丒丕丞万丂丕上(Action 丞丟丟上七丗不下丐) { }

	private void 下丘丅丈上丟与丁与(bool 丈丅丘丈丏且东下丑) { }

	private Transform 丌丗且丂世丗丗丞且(int 专上不丞丕丝丄丄不) { }

	private bool 不丁丙丙世上七丒丕(int 丏丛七专三丕丆世一) { }

	private Transform 不丒丆丑三业业万世() { }

	private void 不丝世专丗丅丂世丟() { }

	private void 与丁丌下丂丙丅丙丙(bool 丈丅丘丈丏且东下丑) { }

	private void 与七东丟丒丑丕丂专() { }

	[IteratorStateMachine(typeof(丙丞一丘与丛丛丒七))]
	private IEnumerator 与丙丁万丅丛丒丈丟() { }

	private void 丏丄三丟丏丞丅万且() { }

	private void 丏且丅世丘三与丏不() { }

	[CompilerGenerated]
	internal static void 丏丝上一不丗丅丟七(Action 丞丟丟上七丗不下丐) { }

	private void 丐下专丕丛丆丟七丘() { }

	private void 丑一丄丁丂丁一丘万() { }

	private void 丑丁丛丛与丄丘丆丙() { }

	[CompilerGenerated]
	internal static ProgressRoadView 丑下与丕一丈丅丁丛() { }

	[CompilerGenerated]
	private static void 丗丕丑丞丒世丁丕三(ProgressRoadView 丞丟丟上七丗不下丐) { }

	private void 丗东丟与三丙丁丒丘(EndlessScrollCellDynamic 丐下丝丁丁丏丆万丁) { }

	private void 世东丈丅丅一专丌丘() { }

	internal void 丙一丈丞上万丑业丝(int 丟丛下丂丑丒丈丅丁, int 丕三丝七丐丛不上且) { }

	private int 东丑丂丑丞丆丒丁专() { }

	private ProgressRoadPointView 丞一三东且丆丈丈丏() { }

}
