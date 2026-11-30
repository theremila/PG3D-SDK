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

		internal bool 丄丟丆丁与丄丒七丟(PlayerTaskImposterMode x) { }

	}

	public class SabotageTask
	{
		public 丏丐丟丑下万专丁丂 sabotageType; //Field offset: 0x10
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
	private sealed class 丄且丒且丗业丁东丘
	{
		public int roomIndex; //Field offset: 0x10
		public SabotageImposterModeController <>4__this; //Field offset: 0x18

		public 丄且丒且丗业丁东丘() { }

		internal void 上下丟万丌丈丘七丅() { }

		internal bool 丏东专且一丛且与丗(SabotageTask x) { }

		internal bool 丑万丞丗丗万丌七七(SabotageTask x) { }

	}

	[CompilerGenerated]
	private sealed class 丌东不且丒七丑丄丌 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丌东不且丒七丑丄丌(int <>1__state) { }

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
	private sealed class 不丅丁丒丁丘不下与
	{
		public int roomIndex; //Field offset: 0x10

		public 不丅丁丒丁丘不下与() { }

		internal bool 丅七东七一丝不丒万(SabotageTask x) { }

	}

	public enum 丏丐丟丑下万专丁丂 : int
	{
		None = 0,
		Reactor = 1,
		Oxygen = 2,
		DoorClose = 3,
	}

	[CompilerGenerated]
	private sealed class 丘丄不丘专专丗三丕
	{
		public PlayerTaskImposterMode taskObject; //Field offset: 0x10

		public 丘丄不丘专专丗三丕() { }

		internal bool 丘丑一丂丒丛丆丑丝(PlayerTaskImposterMode x) { }

	}

	[CompilerGenerated]
	private sealed class 丘丆东丐丏世且不丆 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丘丆东丐丏世且不丆(int <>1__state) { }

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
	private sealed class 丙丕丆业丆与丒七东
	{
		public int roomInitIndex; //Field offset: 0x10
		public SabotageImposterModeController <>4__this; //Field offset: 0x18

		public 丙丕丆业丆与丒七东() { }

		internal void 万丛三丌丒丂且丝丏() { }

	}

	private const string 丝业丏丞丂丙丐且丟; //Field offset: 0x0
	private const string 东丘七丏丆专万丗丕; //Field offset: 0x0
	internal static SabotageImposterModeController 丒丘丆丒丟丕万东东; //Field offset: 0x0
	private List<Coroutine> 且与丗且丘上丛丂丌; //Field offset: 0x20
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
	private int 丝专三丞丆丛业丑丆; //Field offset: 0x3C
	private double 丘丂丟丄丙下丆丂专; //Field offset: 0x40
	[SerializeField]
	private List<SabotageTask> sabotageTasks; //Field offset: 0x48
	private int 丞万不丑丒且丟丆与; //Field offset: 0x50
	private int 丆丌丁丄丈东东三丕; //Field offset: 0x54
	internal Action 不下万上丘一世丅上; //Field offset: 0x58
	private ImposterModeController 丂不丐下丏丄丌丌不; //Field offset: 0x60

	internal bool 三三丟丐丙与丆业丐
	{
		internal get { } //Length: 9
	}

	internal bool 上丐世世东丘一丙一
	{
		internal get { } //Length: 8
	}

	private int 东丅丘东万一丐万下
	{
		private get { } //Length: 4
		private set { } //Length: 4
	}

	public SabotageImposterModeController() { }

	private void Awake() { }

	[IteratorStateMachine(typeof(丌东不且丒七丑丄丌))]
	public IEnumerator SabotageTimeCoroutine(float 与丒丘一丌不万万丘, EventDelegate 与丆丗丁丑丒丝丄丘) { }

	private void Start() { }

	private void Update() { }

	private void 一丐丕丗丅东丆丁丄(丏丐丟丑下万专丁丂 丘丟丄丁丐丒丆丌东, int 业与世丏丆丐丞丈丙, bool 与丅与丘丏万上丅丈) { }

	private void 丁丈丈世业专丆丙丐(int 丙丄丕丆丈万丙上专) { }

	internal void 丁下丂丞一丐丐丌不(bool 丐丘丗三七与世丁一) { }

	private void 丁世三且东且丆丛丐(int 丙丄丕丆丈万丙上专) { }

	private void 七丁三万丑东丕丂专() { }

	internal void 丆丛丛丝丂丂丙东丙(PlayerTaskImposterMode 七丗丂丟下丞丈丏丁) { }

	private void 丈丂不丐丕一丞与丁(int 业与世丏丆丐丞丈丙) { }

	internal bool 上丕丙丈丄一东丏世() { }

	internal void 下丅丟丁丛丑丒丂且(int 丙丄丕丆丈万丙上专, double 且丟丂丂丆丞三丙丕) { }

	private bool 丌丏丐一丞丁丂世下() { }

	internal List<PlayerTaskImposterMode> 不丄丆丒万不丑丕丂() { }

	private void 不丄三且东丙丞丑不() { }

	internal bool 不丘丂丅与丅上丁三() { }

	private void 与丄丐丞丈专丆丙与() { }

	private void 丏三丑且丏丅七东不(int 丏丛七专三丕丆世一) { }

	private int 丏丘丛丈丝丗三世一(丏丐丟丑下万专丁丂 丘丟丄丁丐丒丆丌东) { }

	private void 丑丅丙且丄丆丁专东() { }

	private void 丗丈丄上丌万且丛丂(float 不与丈一且下丑业世) { }

	internal void 且业丄且丘东丛丄丂() { }

	private void 丕丆万业丁丞丛丁丄(int 丏丛七专三丕丆世一, int 业与世丏丆丐丞丈丙 = 0) { }

	private void 丕业七一丏丂业丈东(int 丏丛七专三丕丆世一) { }

	internal void 丕东东下丁丏一丐丞() { }

	private int 世万丒世丝丏世丅且() { }

	private void 丘丌丑丗不丐丌丝丆() { }

	internal bool 丘丗丘万丆丒丙丂丗() { }

	private void 丘丞专东丏丟丅三万() { }

	private void 丙丅丌丅不丁专丙丐() { }

	[CompilerGenerated]
	private void 丛丗丅丄丐丈下专上() { }

	private void 丛丗丌上丏丕且丈与(int 丞丟丟上七丗不下丐) { }

	internal void 东丌丌丆丞业三丟丂(丏丐丟丑下万专丁丂 丘丟丄丁丐丒丆丌东) { }

	internal void 东不丞东丂不丄不丕() { }

	internal void 丝丕丞丘七万业上丁() { }

	[IteratorStateMachine(typeof(丘丆东丐丏世且不丆))]
	private IEnumerator 丞业丝丝丟丒丝丅丏() { }

	[CompilerGenerated]
	private void 丟专不世且且丒丟不() { }

}
