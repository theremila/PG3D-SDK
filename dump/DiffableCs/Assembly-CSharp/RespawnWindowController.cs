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

		internal int 丆三丌世丘一七丏不(Player_move_c x) { }

	}

	[CompilerGenerated]
	private sealed class 丐万专丄东丁下三丆
	{
		public int maxScore; //Field offset: 0x10

		public 丐万专丄东丁下三丆() { }

		internal bool 丆丈丐丄丁丑丝丌丏(Player_move_c x) { }

	}

	[CompilerGenerated]
	private sealed class 世丒丟丈丅专丆丐专 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public 丄丌丄丁一东丅七东 killerInfo; //Field offset: 0x20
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
		public 世丒丟丈丅专丆丐专(int <>1__state) { }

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

	[SerializeField]
	private PrefabHandler _respawnWindowPrefab; //Field offset: 0x20
	[SerializeField]
	private PrefabHandler _respawnWindowWinterPrefab; //Field offset: 0x28
	[SerializeField]
	private PrefabHandler _respawnWindowFDPrefab; //Field offset: 0x30
	[SerializeField]
	private PrefabHandler _respawnWindowEPrefab; //Field offset: 0x38
	private 丙万世丗丁专东东丗<RespawnWindow> 丅丗丙不丈丆丞不丆; //Field offset: 0x40

	public RespawnWindow 丑丒丆丐丕专下与丂
	{
		 get { } //Length: 388
	}

	public bool 丕丕丒丙丒专一丟万
	{
		 get { } //Length: 145
	}

	public RespawnWindowController() { }

	public void Close() { }

	public bool get_isShown() { }

	public RespawnWindow get_window() { }

	public void HandleBackClick() { }

	[IteratorStateMachine(typeof(世丒丟丈丅专丆丐专))]
	internal IEnumerator 丂三丁丗丘丛与下丁(丄丌丄丁一东丅七东 丈上丅丘丘丂与丌丐, float 丝三丘丂丛丙专丛丏, CancellationToken 世丙上丙与不三上且, Vector3 业丅丞丛丄丒丅丆丗, Quaternion 一丘丘丐丝丈丘下世) { }

	internal void 七且丕丗丈丑丌丑丝(bool 丙东丞三丈丘上丄丆 = false) { }

	private void 丌丆丑与且丝丘一万(丄丌丄丁一东丅七东 丈上丅丘丘丂与丌丐) { }

	private void 且丞丗上丕与一丆一(ref bool 丏丕上世业万业丝专) { }

}
