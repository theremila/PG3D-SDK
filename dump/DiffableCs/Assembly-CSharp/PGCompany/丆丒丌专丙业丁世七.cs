namespace PGCompany;

internal class 丆丒丌专丙业丁世七
{
	public class ResorcesState : ISerializationCallbackReceiver
	{
		internal Dictionary<String, String> Resources; //Field offset: 0x10
		[SerializeField]
		private List<String> _keys; //Field offset: 0x18
		[SerializeField]
		private List<String> _values; //Field offset: 0x20

		internal ResorcesState() { }

		public override void OnAfterDeserialize() { }

		public override void OnBeforeSerialize() { }

	}

	[CompilerGenerated]
	private sealed class 业业且丒丑且丟世丏 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public string resourceId; //Field offset: 0x20
		public string url; //Field offset: 0x28
		public Action onUpdated; //Field offset: 0x30
		private bool <removeSavedImg>5__2; //Field offset: 0x38
		private UnityWebRequest <loadPic>5__3; //Field offset: 0x40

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
		public 业业且丒丑且丟世丏(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

		private void 丛丘万业业七丗丙世() { }

	}

	private static 丘丏丂丗丈丟丛丒上<ResorcesState> 三七且丄丒丂与丑丅; //Field offset: 0x0
	private static Dictionary<String, Coroutine> 丅丕丙丁丂丘丅专丐; //Field offset: 0x8

	private static Dictionary<String, String> 丞丛丌专丝东下东万
	{
		private get { } //Length: 418
	}

	private static 丆丒丌专丙业丁世七() { }

	public 丆丒丌专丙业丁世七() { }

	public static bool 一丂丄不不丙万七丕(string 丞丝丒万丄上丒丅丑) { }

	public static void 丄万丄不丛上丄万万(string 丘丟丈丗丟丙下丄丝, string 东丗丌丒丒一下丟丟, Action 上世丂丈上丛丒丟丛) { }

	public static Texture2D 丄丕丑丏东丞丘东丞(string 丞丝丒万丄上丒丅丑, FilterMode 丘丝世三丆与三丅丝 = 0) { }

	private static void 丅丟丄丙不丑丛丟下(string 东丗丌丒丒一下丟丟, Byte[] 丗不专下丒丗丞丝丄) { }

	private static void 丆丘丁丙丆不丙万且(string 东丗丌丒丒一下丟丟) { }

	private static Dictionary<String, String> 下丄丛丑丗丞一丞丅() { }

	public static Byte[] 丐丅下丑且丗丕下且(string 丞丝丒万丄上丒丅丑) { }

	[IteratorStateMachine(typeof(业业且丒丑且丟世丏))]
	private static IEnumerator 丕七一丆丝上上丈丙(string 丘丟丈丗丟丙下丄丝, string 东丗丌丒丒一下丟丟, Action 上世丂丈上丛丒丟丛) { }

	private static void 东丁丝万万丗下丞丄(string 丝丛业丅丄且丏丑丏) { }

}
