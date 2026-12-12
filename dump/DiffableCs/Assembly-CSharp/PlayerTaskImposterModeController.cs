//Type is in global namespace

internal sealed class PlayerTaskImposterModeController : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<ImposterModeRoomTasks> <>9__43_1; //Field offset: 0x8
		public static Action<ImposterModeRoomTasks> <>9__44_0; //Field offset: 0x10
		public static Func<PlayerTaskImposterMode, Boolean> <>9__51_0; //Field offset: 0x18
		public static Func<RaycastHit, Single> <>9__53_0; //Field offset: 0x20
		public static Func<RaycastHit, PlayerTaskImposterMode> <>9__53_1; //Field offset: 0x28
		public static Func<PlayerTaskImposterMode, Boolean> <>9__53_2; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal void 丆丗丂丑丈丙一丕丐(ImposterModeRoomTasks room) { }

		internal void 不丈上丕万丞丕丗丕(ImposterModeRoomTasks room) { }

		internal float 丑丗一上东一下丟丑(RaycastHit hit) { }

		internal bool 丝业下上丕且不不丝(PlayerTaskImposterMode hit) { }

		internal PlayerTaskImposterMode 丞丌丝丕丘丑丁丅下(RaycastHit hit) { }

		internal bool 丞业东三世万丆东丆(PlayerTaskImposterMode x) { }

	}

	[CompilerGenerated]
	private sealed class 丈丑丕丐丐专下一丞
	{
		public PlayerTaskImposterMode taskObject; //Field offset: 0x10

		public 丈丑丕丐丐专下一丞() { }

		internal bool 丞丑不上丌丈上丁一(PlayerTaskImposterMode x) { }

	}

	[CompilerGenerated]
	private sealed class 与丈世丌丌与丅丆丂 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PlayerTaskImposterModeController <>4__this; //Field offset: 0x20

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
		public 与丈世丌丌与丅丆丂(int <>1__state) { }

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
	private sealed class 丑与丞丈专丛丟丐且
	{
		public Random random; //Field offset: 0x10

		public 丑与丞丈专丛丟丐且() { }

		internal void 专业丟万一东专与业(ImposterModeRoomTasks room) { }

	}

	[CompilerGenerated]
	private sealed class 丒下丅丘三丞且万丗 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PlayerTaskImposterModeController <>4__this; //Field offset: 0x20
		private 丑与丞丈专丛丟丐且 <>8__1; //Field offset: 0x28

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
		public 丒下丅丘三丞且万丗(int <>1__state) { }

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

	internal static PlayerTaskImposterModeController 丑一三丏不丞上丅万; //Field offset: 0x0
	[SerializeField]
	private int taskNumberForPlayer; //Field offset: 0x50
	[SerializeField]
	private List<ImposterModeRoomTasks> allRoomTasks; //Field offset: 0x58
	[SerializeField]
	private PlayerTaskImposterMode emergencyButtonTask; //Field offset: 0x60
	public AudioClip taskFailureClip; //Field offset: 0x68
	public AudioClip taskCompleteClip; //Field offset: 0x70
	public AudioClip taskStartClip; //Field offset: 0x78
	private List<PlayerTaskImposterMode> 丆丙且丌丛世丟丟万; //Field offset: 0x80
	private List<PlayerTaskImposterMode> 一三且世丆不丅丄丆; //Field offset: 0x88
	private Dictionary<丌三且丗三万丁上丌, Int32> 下东七丁丄与专丐世; //Field offset: 0x90
	internal Action 专丅丁且丆业丅下丟; //Field offset: 0x98
	[CompilerGenerated]
	private bool <丁一丕丕上丒丟丈东>k__BackingField; //Field offset: 0xA0
	private bool 丟丂专东丌丐丄丒七; //Field offset: 0xA1
	[CompilerGenerated]
	private bool <丟丘万东世丒丏七丏>k__BackingField; //Field offset: 0xA2
	internal int 世丗丟世与丑下世不; //Field offset: 0xA4
	private float 丕丁世丘且万丞丛丂; //Field offset: 0xA8
	private HideFromMonsterModeController 三世丈丈一业专一上; //Field offset: 0xB0
	[CompilerGenerated]
	private int <三丕丑丌丟下东丑丄>k__BackingField; //Field offset: 0xB8
	private float 世丅且东丙一三专世; //Field offset: 0xBC
	private float 丒且丂世丝丗丌丆丁; //Field offset: 0xC0

	internal bool 丁专丙丞丅专丌丄专
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal bool 丆丁丈专一上丄与世
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal static int 丆丗丑丝下三不丄丘
	{
		internal get { } //Length: 386
	}

	public bool 上丈七丝丐丙丙业丂
	{
		 get { } //Length: 8
	}

	internal List<ImposterModeRoomTasks> 上东丗专东丆丄丛丕
	{
		internal get { } //Length: 5
	}

	internal bool 丒上丙丅丅万丐丞东
	{
		internal get { } //Length: 110
	}

	private List<PlayerTaskImposterMode> 丗万丟丌丟丂丕不丏
	{
		private get { } //Length: 347
		private set { } //Length: 357
	}

	public bool 丗丕东丕丅不丕丕丅
	{
		 get { } //Length: 55
	}

	internal int 业丆万七丌丅下世丂
	{
		[CompilerGenerated]
		internal get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public PlayerTaskImposterModeController() { }

	private void Awake() { }

	public void DisableAllTasks() { }

	public bool get_TaskIsOpen() { }

	public bool get_TaskWasOpen() { }

	[IteratorStateMachine(typeof(丒下丅丘三丞且万丗))]
	private IEnumerator Start() { }

	private void Update() { }

	[CompilerGenerated]
	internal bool 丁丅丈业丆一世丄丛() { }

	internal void 丁东专专丆世上专且() { }

	private List<PlayerTaskImposterMode> 丄丟业专丒丌东丟丗() { }

	private void 丅七丑下丝一丞丛丗(List<PlayerTaskImposterMode> 丞丟丙丅下万丒丙七) { }

	internal void 丆专下丛下丝丈丐丙() { }

	[CompilerGenerated]
	private void 丆丟专世世万七丞丗(bool 丞丟丙丅下万丒丙七) { }

	private void 丈且丒丞且丙丁丂丙(int 东三丑丗丟丟丑丘与) { }

	internal void 三丄丝不丝丌丙丟一() { }

	private void 上丑丌丙下三下万东() { }

	internal void 丌三业丑三丟一不丙() { }

	[CompilerGenerated]
	internal bool 不下丁丘业业万丏丙() { }

	internal void 丏丛三上业业丅丕丒() { }

	private void 丑丘七七丂上万丒万() { }

	internal static int 丒业丅丘丟万丂丘丒() { }

	internal void 丗丝丐丐丘丘丙丅不() { }

	private void 且丂丁丝上且丗上七(int 万丅不丑丕丞不丄丟, int 丐丗丝丞专下业与业) { }

	internal List<ImposterModeRoomTasks> 且东丈专丁上丗专七() { }

	internal void 丕专丈丘万丁与丒上() { }

	[CompilerGenerated]
	private void 世东丑丟丏丗三七丘(int 丞丟丙丅下万丒丙七) { }

	internal bool 丛下丛上丘不丈下丝() { }

	private void 丛业世三丝专丅丆丟() { }

	[CompilerGenerated]
	private void 丛丝东丞丞丆丌业不(bool 丞丟丙丅下万丒丙七) { }

	private void 丝且万丈丏且丕丅一(int 七丌一专不丅丐下丁) { }

	[IteratorStateMachine(typeof(与丈世丌丌与丅丆丂))]
	private IEnumerator 丞丘丛三世丘丙与且() { }

	[CompilerGenerated]
	internal int 丞丞丞丘丞一丒丌丒() { }

}
