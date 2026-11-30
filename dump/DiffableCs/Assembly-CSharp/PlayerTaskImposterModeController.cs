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

		internal void 上丝三丗丁丙东上专(ImposterModeRoomTasks room) { }

		internal void 丌万一丒丏丙丙丈业(ImposterModeRoomTasks room) { }

		internal bool 丏丄一丒丟丝丞丑上(PlayerTaskImposterMode hit) { }

		internal float 丒丑不丈丈世三丑丅(RaycastHit hit) { }

		internal bool 东七丒丘一业丐丆业(PlayerTaskImposterMode x) { }

		internal PlayerTaskImposterMode 丝东丄丗丘丆丛业东(RaycastHit hit) { }

	}

	[CompilerGenerated]
	private sealed class 丏丝丄且丆丑丝丂丘
	{
		public PlayerTaskImposterMode taskObject; //Field offset: 0x10

		public 丏丝丄且丆丑丝丂丘() { }

		internal bool 与丟世专东丌上丗丈(PlayerTaskImposterMode x) { }

	}

	[CompilerGenerated]
	private sealed class 丐三丈下丅一与东丑 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PlayerTaskImposterModeController <>4__this; //Field offset: 0x20
		private 东丘丆丘三丘丝丆丒 <>8__1; //Field offset: 0x28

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
		public 丐三丈下丅一与东丑(int <>1__state) { }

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
	private sealed class 丕丒丗下丈且丞世丏 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丕丒丗下丈且丞世丏(int <>1__state) { }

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
	private sealed class 东丘丆丘三丘丝丆丒
	{
		public Random random; //Field offset: 0x10

		public 东丘丆丘三丘丝丆丒() { }

		internal void 丗丝丛三不丕丐丈丆(ImposterModeRoomTasks room) { }

	}

	internal static PlayerTaskImposterModeController 丒丘丆丒丟丕万东东; //Field offset: 0x0
	[SerializeField]
	private int taskNumberForPlayer; //Field offset: 0x50
	[SerializeField]
	private List<ImposterModeRoomTasks> allRoomTasks; //Field offset: 0x58
	[SerializeField]
	private PlayerTaskImposterMode emergencyButtonTask; //Field offset: 0x60
	public AudioClip taskFailureClip; //Field offset: 0x68
	public AudioClip taskCompleteClip; //Field offset: 0x70
	public AudioClip taskStartClip; //Field offset: 0x78
	private List<PlayerTaskImposterMode> 丐世丗东三丏丂上丑; //Field offset: 0x80
	private List<PlayerTaskImposterMode> 丙丆丅丕东丐丛丁丗; //Field offset: 0x88
	private Dictionary<专东丈丞丒东丂丗丟, Int32> 丅万丐一丈七丒丆丒; //Field offset: 0x90
	internal Action 上丄丘丅丐且丏丟丛; //Field offset: 0x98
	[CompilerGenerated]
	private bool <丙丙一丌世上七丟丛>k__BackingField; //Field offset: 0xA0
	private bool 下七丑下丏上丒丐业; //Field offset: 0xA1
	[CompilerGenerated]
	private bool <丝业上一丘万丘且丈>k__BackingField; //Field offset: 0xA2
	internal int 丏一下丅世与东丑丁; //Field offset: 0xA4
	private float 业丕且东丅上丅丘世; //Field offset: 0xA8
	private HideFromMonsterModeController 七三丛丙丑丈丅丞丌; //Field offset: 0xB0
	[CompilerGenerated]
	private int <三丂丘丑丙丒丕世丏>k__BackingField; //Field offset: 0xB8
	private float 丞丌东丙专且七丁世; //Field offset: 0xBC
	private float 丞丌丙上与一丙丐一; //Field offset: 0xC0

	private List<PlayerTaskImposterMode> 下三丕丕丟丅上丐丄
	{
		private get { } //Length: 347
		private set { } //Length: 357
	}

	internal int 与万上丆且下下丝丄
	{
		[CompilerGenerated]
		internal get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal bool 与丞上专三丈万专丙
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal bool 丑且东丐且丏一世丂
	{
		internal get { } //Length: 110
	}

	public bool 丕丄丅下丂不丗一丒
	{
		 get { } //Length: 55
	}

	internal List<ImposterModeRoomTasks> 丘且与丛业丕专专丙
	{
		internal get { } //Length: 5
	}

	public bool 业上丗丞丈东丗丅且
	{
		 get { } //Length: 8
	}

	internal static int 东与丑丟丙丗丌丈丝
	{
		internal get { } //Length: 386
	}

	internal bool 丝一下丐丘丂丑上丟
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public PlayerTaskImposterModeController() { }

	private void Awake() { }

	public void DisableAllTasks() { }

	public bool get_TaskIsOpen() { }

	public bool get_TaskWasOpen() { }

	[IteratorStateMachine(typeof(丐三丈下丅一与东丑))]
	private IEnumerator Start() { }

	private void Update() { }

	internal void 丂一且丂丞丑上丑下() { }

	private void 七丁三万丑东丕丂专(int 丏丛七专三丕丆世一) { }

	internal void 丅丁专丌丟业东一下() { }

	internal void 丅丑丝七丘专丞丗丐() { }

	internal void 丆下丙丘丝一丅丂业() { }

	[CompilerGenerated]
	private void 丆丐业且丌丅丑一丐(bool 丞丟丟上七丗不下丐) { }

	private List<PlayerTaskImposterMode> 万丌专业万丛与下丆() { }

	[CompilerGenerated]
	internal bool 万丏上且丄丅丛丝丅() { }

	internal void 万东不不三丗丞与下() { }

	[CompilerGenerated]
	private void 三七丅丈丝丒丘丒不(int 丞丟丟上七丗不下丐) { }

	internal void 上丂丑七丆丂丛丗丁() { }

	private void 上丏万世丙七丌东世(int 丌丘七七不丒业丝丆) { }

	private void 不丄三且东丙丞丑不() { }

	private void 与丐丘丛业丐上丂一() { }

	internal void 丏丞丐世丗丑丆七不() { }

	private void 丑上丌丕上上丙三丛() { }

	[CompilerGenerated]
	internal bool 丑业丂万丙丅丐丞下() { }

	internal bool 专丁丒上丗丕丆上丕() { }

	[IteratorStateMachine(typeof(丕丒丗下丈且丞世丏))]
	private IEnumerator 丕与丒丈与丆丈三丁() { }

	private void 丘丂业丒丛世丕丂且(int 丗丒丌丗万七丂丁不, int 三丅下丒三丅丑不一) { }

	internal List<ImposterModeRoomTasks> 丘东万丂上丗丒丙世() { }

	internal static int 业七丅三丟丝丒丛丄() { }

	[CompilerGenerated]
	private void 丞七上专丘东且世丕(bool 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal int 丞不一不丄下丈上东() { }

	private void 丞不丟丞丛丘一不丛(List<PlayerTaskImposterMode> 丞丟丟上七丗不下丐) { }

}
