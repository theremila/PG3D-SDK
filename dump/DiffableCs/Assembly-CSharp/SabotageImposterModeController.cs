//Type is in global namespace

internal sealed class SabotageImposterModeController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<PlayerTaskImposterMode, Boolean> <>9__45_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 丛万不下丞丛东丄丂(PlayerTaskImposterMode x) { }

	}

	public class SabotageTask
	{
		public 丗丛一丝丗丒专丒丙 sabotageType; //Field offset: 0x10
		public int secondsForComplete; //Field offset: 0x14
		public string localizationKey; //Field offset: 0x18
		public string localizationText; //Field offset: 0x20
		public List<PlayerTaskImposterMode> tasks; //Field offset: 0x28
		public bool isDeadly; //Field offset: 0x30
		internal bool sabotageIsActive; //Field offset: 0x31
		internal int roomIndex; //Field offset: 0x34
		public List<OpenCloseDoorTriggerByPlayers> roomDoors; //Field offset: 0x38

		public SabotageTask() { }

	}

	[CompilerGenerated]
	private sealed class 丁丁世丗下丌且丏丄 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float time; //Field offset: 0x20
		public EventDelegate endTimeDelegate; //Field offset: 0x28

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
		public 丁丁世丗下丌且丏丄(int <>1__state) { }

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
	private sealed class 丅丁丒丄丑专丄丑丂 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public SabotageImposterModeController <>4__this; //Field offset: 0x20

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
		public 丅丁丒丄丑专丄丑丂(int <>1__state) { }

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
	private sealed class 与丆丑丅世丞七一丒
	{
		public int roomInitIndex; //Field offset: 0x10
		public SabotageImposterModeController <>4__this; //Field offset: 0x18

		public 与丆丑丅世丞七一丒() { }

		internal void 下丐业丄丙丏丌上丄() { }

	}

	[CompilerGenerated]
	private sealed class 丒万丁丐三万七丒丌
	{
		public int roomIndex; //Field offset: 0x10

		public 丒万丁丐三万七丒丌() { }

		internal bool 上丗与丛专丒丟专万(SabotageTask x) { }

	}

	public enum 丗丛一丝丗丒专丒丙 : int
	{
		None = 0,
		Reactor = 1,
		Oxygen = 2,
		DoorClose = 3,
	}

	[CompilerGenerated]
	private sealed class 丛世下丆丑万且丝东
	{
		public PlayerTaskImposterMode taskObject; //Field offset: 0x10

		public 丛世下丆丑万且丝东() { }

		internal bool 丅丈丕丗与丙万丘丆(PlayerTaskImposterMode x) { }

	}

	[CompilerGenerated]
	private sealed class 丛丟且丁万丟上丒丞
	{
		public int roomIndex; //Field offset: 0x10
		public SabotageImposterModeController <>4__this; //Field offset: 0x18

		public 丛丟且丁万丟上丒丞() { }

		internal bool 丑丄丞丆业且且丞丒(SabotageTask x) { }

		internal bool 丗与丌丈丙丆且一七(SabotageTask x) { }

		internal void 世丈丟丞与下丐丌一() { }

	}

	private const string 丛丐丆世东丘世丌丈; //Field offset: 0x0
	private const string 丒七专丟丘丟且丛与; //Field offset: 0x0
	internal static SabotageImposterModeController 丑一三丏不丞上丅万; //Field offset: 0x0
	private List<Coroutine> 丏丁丏丅万三且上丌; //Field offset: 0x20
	[SerializeField]
	private float _startSabotageLockTime; //Field offset: 0x28
	[SerializeField]
	private float _afterVoteLockTime; //Field offset: 0x2C
	[SerializeField]
	private float _doorSabotageReloadingTime; //Field offset: 0x30
	[SerializeField]
	private float _sabotageLockTimeAfterDoorSabotage; //Field offset: 0x34
	[SerializeField]
	private float _timeLockAfterDeactivateSabotage; //Field offset: 0x38
	private int 丝三下丘丏下丝丘丏; //Field offset: 0x3C
	private double 一丕下七下丐一丛专; //Field offset: 0x40
	[SerializeField]
	private List<SabotageTask> sabotageTasks; //Field offset: 0x48
	private int 不丙万专东丐七丁丟; //Field offset: 0x50
	private int 丛七三丒万下丈下且; //Field offset: 0x54
	internal Action 丒丑丌丛丒且丐丌七; //Field offset: 0x58
	private ImposterModeController 三业丞下丝专与丟丏; //Field offset: 0x60

	private int 不专丛丅丟丙丆丗丒
	{
		private get { } //Length: 4
		private set { } //Length: 4
	}

	internal bool 丒丕丞世三上丁七丒
	{
		internal get { } //Length: 9
	}

	internal bool 专三三丌丄丟丘与丝
	{
		internal get { } //Length: 8
	}

	public SabotageImposterModeController() { }

	private void Awake() { }

	[IteratorStateMachine(typeof(丁丁世丗下丌且丏丄))]
	public IEnumerator SabotageTimeCoroutine(float 丏一丒上丛丝丏三丌, EventDelegate 上丏丈三世万丄与丟) { }

	private void Start() { }

	private void Update() { }

	private int 一丗不丒东丐丏下东() { }

	internal void 丁丐丒丗丘丂丆丗丅(丗丛一丝丗丒专丒丙 三万丟东丗七丘丁上) { }

	private void 七与丒下东上丏不丂() { }

	private void 丅专不三不丘世丁丂(float 丈丕丒三丆三丌丁丟) { }

	private void 万丕万业万丘世丄丐() { }

	private void 丈且丒丞且丙丁丂丙() { }

	internal void 丈丛且七丝丆丕丟丂(int 丅下丌丘丂丌七七丒, double 丕丆下丝专丂万与丘) { }

	private void 三丂丅丒丌丛丝且东(int 下且丝丅专上丞丂七) { }

	private void 三丑丐专丕丆丙丅专(int 东三丑丗丟丟丑丘与) { }

	private void 上丑丌丙下三下万东() { }

	internal void 下丐万丏丐丞丟下专() { }

	[IteratorStateMachine(typeof(丅丁丒丄丑专丄丑丂))]
	private IEnumerator 下丙丅上丐丟丛丛丛() { }

	private void 不丈丌业三丁丆丌丄(int 丅下丌丘丂丌七七丒) { }

	private void 不丐丅丅上丒丑丅丐(丗丛一丝丗丒专丒丙 三万丟东丗七丘丁上, int 下且丝丅专上丞丂七, bool 丕七丆一万上专丘丁) { }

	private void 与下世丞丆东丕丌丈(int 东三丑丗丟丟丑丘与) { }

	internal bool 与世丘丒万专万与丗() { }

	private int 丏丒下丝丏世丈一丆(丗丛一丝丗丒专丒丙 三万丟东丗七丘丁上) { }

	[CompilerGenerated]
	private void 丐且丘丌丅丐业丂丙() { }

	[CompilerGenerated]
	private void 丑丗丆丟专且丒丆丘() { }

	private void 专不丂丗上丌三东丑() { }

	internal void 专与丏丕东专丗丕丘(PlayerTaskImposterMode 丂专丆丝上丟东丏丗) { }

	private void 且丈丄丈丗东丐不丅() { }

	private void 且丝世万丛万万丂丅(int 丞丟丙丅下万丒丙七) { }

	internal List<PlayerTaskImposterMode> 丕不丞丛丄丒丑丘丘() { }

	private void 丕东丌丙丘专且万三(int 丅下丌丘丂丌七七丒) { }

	internal bool 丘万丒上丞丗一丆三() { }

	private void 丘下丄丁世七上丂下() { }

	internal bool 丘丌丗不丂丄丒丅业() { }

	private void 丙丐不不下丕丑东丑(int 东三丑丗丟丟丑丘与, int 下且丝丅专上丞丂七 = 0) { }

	internal void 丛不丌东与丘世丑丕(bool 不不且丗丐与不万业) { }

	internal void 丛丕丈丂丕不丒专丌() { }

	internal void 丝丞丄下丝且丞丙丒() { }

	private bool 丞丑丗丑丑丏且与业() { }

	internal void 丟丈丕上丑丄一丂丞() { }

}
