//Type is in global namespace

public class RespawnWindowController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Player_move_c, Int32> <>9__14_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int 不且丅东丟丗丝下万(Player_move_c x) { }

	}

	[CompilerGenerated]
	private sealed class 丄专三业业专丄且丐 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public 万专不丅七丂丁下丈 killerInfo; //Field offset: 0x20
		public RespawnWindowController <>4__this; //Field offset: 0x28
		public Vector3 cameraPosition; //Field offset: 0x30
		public Quaternion cameraRotation; //Field offset: 0x3C
		public float seconds; //Field offset: 0x4C
		public CancellationToken token; //Field offset: 0x50
		private SkinName <skinNameComponent>5__2; //Field offset: 0x58
		private float <closeTime>5__3; //Field offset: 0x60
		private bool <showCharacter>5__4; //Field offset: 0x64
		private bool <killCharacter>5__5; //Field offset: 0x65
		private float <allowCloseTime>5__6; //Field offset: 0x68
		private bool <showCursor>5__7; //Field offset: 0x6C
		private float <freeCameraTimer>5__8; //Field offset: 0x70
		private float <closeTimeDiff>5__9; //Field offset: 0x74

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
		public 丄专三业业专丄且丐(int <>1__state) { }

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
	private sealed class 万七上丂丝丑丄丂下
	{
		public int maxScore; //Field offset: 0x10

		public 万七上丂丝丑丄丂下() { }

		internal bool 专丈丄丞不一一丙丈(Player_move_c x) { }

	}

	[SerializeField]
	private PrefabHandler _respawnWindowPrefab; //Field offset: 0x20
	[SerializeField]
	private PrefabHandler _respawnWindowWinterPrefab; //Field offset: 0x28
	[SerializeField]
	private PrefabHandler _respawnWindowFDPrefab; //Field offset: 0x30
	[SerializeField]
	private PrefabHandler _respawnWindowEPrefab; //Field offset: 0x38
	private 丙丏丞丄丝丅丗下丑<RespawnWindow> 与丝丙丗业万丁万世; //Field offset: 0x40

	public RespawnWindow 万丆丐丌一与下万丏
	{
		 get { } //Length: 388
	}

	public bool 丛与丄丙世丁业丂与
	{
		 get { } //Length: 145
	}

	public RespawnWindowController() { }

	public void Close() { }

	public bool get_isShown() { }

	public RespawnWindow get_window() { }

	public void HandleBackClick() { }

	[IteratorStateMachine(typeof(丄专三业业专丄且丐))]
	internal IEnumerator 上业万丘丆业丑丝丝(万专不丅七丂丁下丈 丝一世世丐上丘丌丛, float 丘三丘万丐与丐丂丗, CancellationToken 丙三丏与丞三三东丌, Vector3 丞东一万与七丁世丝, Quaternion 专丒丏不三丑丏丑丐) { }

	internal void 丏丒丈丕丙丕丄丘世(bool 三不世丝且丞且丒丞 = false) { }

	private void 丘七丂丈丂丛且业东(ref bool 专专丏丛一丘丈专一) { }

	private void 丝丄丟丈丈丆不丄一(万专不丅七丂丁下丈 丝一世世丐上丘丌丛) { }

}
