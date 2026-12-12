//Type is in global namespace

internal sealed class ProgressRoadView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<丕七世丏万丙丅与丐, Boolean> <>9__86_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 丂三下丕丆且丑东万(丕七世丏万丙丅与丐 x) { }

	}

	[CompilerGenerated]
	private sealed class 上丐与丆丝丘丗下专
	{
		public int indexOfCurrentPointData; //Field offset: 0x10

		public 上丐与丆丝丘丗下专() { }

		internal bool 与丐丆丗七丄世世东(EndlessScrollCellDynamic x) { }

	}

	[CompilerGenerated]
	private sealed class 丗七且丑专丛丟一丑
	{
		public int currentPointIndex; //Field offset: 0x10

		public 丗七且丑专丛丟一丑() { }

		internal bool 东下丛一一与东丐下(EndlessScrollCellDynamic x) { }

	}

	[CompilerGenerated]
	private sealed class 世丗且丆七七且七丒 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 世丗且丆七七且七丒(int <>1__state) { }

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
	private static ProgressRoadView <丛三七七丛世世丆丏>k__BackingField; //Field offset: 0x0
	private static bool 三一万丟丕业丞丐丟; //Field offset: 0x8
	[CompilerGenerated]
	private static Action 东丄丄七业万丅丄七; //Field offset: 0x10
	[CompilerGenerated]
	private Action 丗下丙东丕丟与丕丁; //Field offset: 0x50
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
	private int 世丅一丁丘专世万七; //Field offset: 0xCC
	private int 专丁世丏丞丆丆丘与; //Field offset: 0xD0
	private int 丂东丌丁丈丐丌丝业; //Field offset: 0xD4
	private bool 业丝丝业万世专专丆; //Field offset: 0xD8
	private ProgressRoadPointView 丄世丕丙上丞丅东丈; //Field offset: 0xE0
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
	private bool 丄万丛丄丂丆一一丒; //Field offset: 0x120
	private int 专丏丗丅丂丈丏丏七; //Field offset: 0x124
	private int 丂上一丈与不丕七丄; //Field offset: 0x128
	private IDisposable 丕三丁丗上丁万万丕; //Field offset: 0x130
	private Coroutine 且丏丏东丅丈专七丘; //Field offset: 0x138
	private List<丕七世丏万丙丅与丐> 丙丄丂丑三丄丕上东; //Field offset: 0x140
	[SerializeField]
	private UIScrollView scrollView; //Field offset: 0x148
	[SerializeField]
	private UIPanel scrollPanel; //Field offset: 0x150
	private float 丘与丂丈丁不一丄丌; //Field offset: 0x158
	private float 丈丘世丂七丐丒丁丏; //Field offset: 0x15C
	private float 丟世不丐丒丙丘丌世; //Field offset: 0x160
	[SerializeField]
	private AudioListener audioListener; //Field offset: 0x168

	internal event Action 丗下丙东丕丟与丕丁
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal static event Action 东丄丄七业万丅丄七
	{
		[CompilerGenerated]
		internal add { } //Length: 184
		[CompilerGenerated]
		internal remove { } //Length: 184
	}

	public static bool 丁不七且丞世一三与
	{
		 get { } //Length: 55
	}

	public int 丁业丑丒且一丝丞与
	{
		 get { } //Length: 13
	}

	public int 丆东东丅丝万丑七专
	{
		 get { } //Length: 7
	}

	private ProgressRoadPointView 下丁丅丑专丗丌东丗
	{
		private get { } //Length: 8
	}

	public int 下业丑丈丁丌丂且丝
	{
		 get { } //Length: 290
	}

	internal static ProgressRoadView 丑一三丏不丞上丅万
	{
		[CompilerGenerated]
		internal get { } //Length: 54
		[CompilerGenerated]
		private set { } //Length: 81
	}

	public bool 丘丘丈丏下丈丟东不
	{
		 get { } //Length: 8
	}

	public int 业丌且下丛丌丝丆丅
	{
		 get { } //Length: 7
	}

	public int 东三丏与丆丝丟丗丕
	{
		 get { } //Length: 7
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

	public void ShowLevelUpInfo(丕七世丏万丙丅与丐 七丂丆东与丙业上下) { }

	public void ShowPointInfo(List<丕七世丏万丙丅与丐> 七丂丆东与丙业上下) { }

	public void ShowPointInfo(丕七世丏万丙丅与丐 丞丈且一与丌且丝业) { }

	public void U_Back() { }

	public void U_OpenVeteranChest() { }

	public void UpdateRects() { }

	private void 一下万丌三丏丘丙世() { }

	private ProgressRoadPointView 一与丗丛世业丄丂不() { }

	private void 七丙七丕丄不上与上(ProgressRoadPointView 丐丞丘世丌东丙丏丁) { }

	private Transform 丄丛上且万丗不下一(int 丌与下丁丛三丒业一) { }

	private bool 丆丒丆丗一丕不业三(int 东三丑丗丟丟丑丘与) { }

	private void 丆丕丟丄三一丗丆丌() { }

	private void 丆丟丛丙丐丆一丏世() { }

	private void 上丒不且丙丝东丝万() { }

	[CompilerGenerated]
	internal static ProgressRoadView 丌丗丆丌不丑丝世下() { }

	[CompilerGenerated]
	private static void 丌且丏丗且丞丐丟东(ProgressRoadView 丞丟丙丅下万丒丙七) { }

	private void 不不丒丑万丑丂丈丒() { }

	private bool 不且丙上万丆丏丒万(int 东三丑丗丟丟丑丘与) { }

	private void 与丕上丆丂七丑丗一() { }

	[CompilerGenerated]
	internal void 丏且下且一丌丘丌丙(Action 丞丟丙丅下万丒丙七) { }

	private void 丐丞业丕丞丛丄专丄() { }

	private ProgressRoadPointView 丐丟丝三上丈丂丌丐() { }

	[CompilerGenerated]
	internal static void 丑业丈下丂丁丑下下(Action 丞丟丙丅下万丒丙七) { }

	private void 丒丁万丄与丕一专丆() { }

	private void 丒丅万一东丁不丁丁(bool 丂东丛丂上业一丘丛) { }

	private void 丗丁丘专丏丄丄丗丞() { }

	private int 丗丒丗丆丐丞丐丂丝() { }

	private void 丗丛丁与丙丁不上且(EndlessScrollCellDynamic 丗丞丏与万业丘专业) { }

	[CompilerGenerated]
	internal void 且丆丈丂丂丗世丒业(Action 丞丟丙丅下万丒丙七) { }

	private ProgressRoadPointView 世丁与丏丝丆丂东丆() { }

	internal void 世丅专与且万丌丗七(int 丏丂下丘且丟万世三, int 与丏上专且丌丁丙丒) { }

	[IteratorStateMachine(typeof(世丗且丆七七且七丒))]
	private IEnumerator 世下丐上且丞丐丗丐() { }

	private void 世丑丕丂世丌丙丗丁() { }

	private void 丘丑丁东且与丌上上() { }

	private void 丛丆专丘下丘业丝丙() { }

	private void 东丘且丁丟丗三万七() { }

	private void 东丞丝不丕丙丅丁丂(bool 丂东丛丂上业一丘丛) { }

	[CompilerGenerated]
	internal static void 丝丑丆世丛丌世不与(Action 丞丟丙丅下万丒丙七) { }

	private Transform 丝丒东不七丝上丅不() { }

}
