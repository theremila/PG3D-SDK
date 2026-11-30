namespace Rilisoft.WebSocket;

internal class WebSocketManager : Singleton<WebSocketManager>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<KeyValuePair`2<Int32, TaskCompletionSource`1<上丟丏丝丛丕业丅上>>> <>9__34_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 业丒且丗上东丄三丝(KeyValuePair<Int32, TaskCompletionSource`1<上丟丏丝丛丕业丅上>> x) { }

	}

	[CompilerGenerated]
	private sealed class 上一丅丌三丟丝东丈 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public WebSocketManager <>4__this; //Field offset: 0x28
		private WaitForSeconds <waitForSeconds>5__2; //Field offset: 0x30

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
		public 上一丅丌三丟丝东丈(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private static float 丙丝下专丐丒丑丂丟; //Field offset: 0x0
	private Dictionary<String, Object> 丌丁丗万一万一丟丈; //Field offset: 0x20
	private Dictionary<Int32, 丗七丕万丗七丅万七> 丒丘丆丁业丏三丞丁; //Field offset: 0x28
	private 与丅三万丕丂与丛丌 丗万丛丌万丞不下丌; //Field offset: 0x30
	private Dictionary<Int32, TaskCompletionSource`1<上丟丏丝丛丕业丅上>> 丆丈丑丝业专丈丐丆; //Field offset: 0x38
	private int 丁丟且丝三七丏丆丒; //Field offset: 0x40
	private Coroutine 丗丁业且上丁丟丈东; //Field offset: 0x48
	private string 丌丅不业丑丛一丂万; //Field offset: 0x50
	private 七丆丑万东丘万丝丆 专丆丌东丙一丁业不; //Field offset: 0x58
	private bool 丗丒丄下丐丏丘一丗; //Field offset: 0x60
	private bool 三专丗三丛下一丞丈; //Field offset: 0x61
	[CompilerGenerated]
	private SocketManager <七三不丘七丏丁下且>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private float <丁丛丘丟丙丒丙丅丌>k__BackingField; //Field offset: 0x70

	internal string 丁丌下世专世丕丏业
	{
		internal get { } //Length: 5
		internal set { } //Length: 67
	}

	private bool 七丁丈丝丌丏丐丐万
	{
		private get { } //Length: 17
	}

	internal bool 七且东不专七业丁且
	{
		internal get { } //Length: 31
	}

	internal bool 丅丒一业丞丞与且七
	{
		internal get { } //Length: 224
	}

	internal float 三丐丂丗丈七丑与专
	{
		[CompilerGenerated]
		internal get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	internal bool 丌丆万七丂丌丌丟丌
	{
		internal get { } //Length: 22
	}

	internal SocketManager 丌丐丆业丝丆业与且
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal float 丐三丝丂丞丞丙丙丏
	{
		internal get { } //Length: 300
	}

	internal bool 专丐下专丟万一七一
	{
		internal get { } //Length: 110
	}

	internal bool 东丙丅丌丄业丌丕上
	{
		internal get { } //Length: 80
	}

	private Socket 丞丐三丝丗丁丕丞丞
	{
		private get { } //Length: 74
	}

	private static WebSocketManager() { }

	public WebSocketManager() { }

	protected virtual void Awake() { }

	private void OnApplicationFocus(bool 丐丆丅丕丛世丏丆上) { }

	private void OnApplicationPause(bool 业丕丝丙丗万专丕一) { }

	private void Start() { }

	private void Update() { }

	internal bool 一万丞丆丂世丅丑不() { }

	private ValueTuple<Int32, Task`1<上丟丏丝丛丕业丅上>> 一三丟且丌不万丑业(string 业上与下上七上丝不, Dictionary<Object, Object> 丗不专下丒丗丞丝丄, float 丆与丐七一丑东东丘, 丗七丕万丗七丅万七 丑一丁丒丈丂丕丛丘, Byte[] 丙上丆世丄且丅且丘) { }

	private void 一不丘业上丌专下万(string 且与丆丐业丗丒丟丝) { }

	internal bool 一丐丏下七业三丞丌() { }

	internal void 一丝丌且万丂东丌一(string 丂丝丝丒丁丐丙丑业) { }

	internal Task<上丟丏丝丛丕业丅上> 一丝丌且万丂东丌一(string 丂丝丝丒丁丐丙丑业, Dictionary<Object, Object> 丗不专下丒丗丞丝丄) { }

	[CompilerGenerated]
	private void 丂丟丁三丕丄丌三三(SocketManager 丞丟丟上七丗不下丐) { }

	private void 万一三丏丁东丕与不(Dictionary<String, Object> 丛丗一七下业上丄丞, Dictionary<Object, Object> 业七丟丛丏丞专丒丂, List<Byte[]> 世万丄丟东丐丘丂丙) { }

	internal void 万丆与丙万不不不丆(string 丂丝丝丒丁丐丙丑业) { }

	internal Task<上丟丏丝丛丕业丅上> 万丆与丙万不不不丆(string 丂丝丝丒丁丐丙丑业, Dictionary<Object, Object> 丗不专下丒丗丞丝丄) { }

	private bool 丈世且丁上万丐丝与() { }

	internal bool 三丒丒丑东三丑三业() { }

	internal void 上丏丐丛丗丏丅上丐(string 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal float 上业万丐与丄丗丆不() { }

	internal float 下丁丑丐世上三与丐() { }

	private object 下专丐丅丆丒专万丑(object 丁丂七丘丞丌丘业不) { }

	private void 下丕专世丝丐丅东不(object 丗不专下丒丗丞丝丄) { }

	private void 不不业东丕丝下丑与(Object[] 丌丗与丈丂下丂丛七) { }

	private void 与丈与下丛丘专东下(Dictionary<String, Object> 丛丗一七下业上丄丞, Dictionary<Object, Object> 业七丟丛丏丞专丒丂, List<Byte[]> 世万丄丟东丐丘丂丙) { }

	internal int 与丌丙下丞丙丁一与(string 业上与下上七上丝不, Dictionary<Object, Object> 丗不专下丒丗丞丝丄) { }

	internal int 与丌丙下丞丙丁一与(string 业上与下上七上丝不, Dictionary<Object, Object> 丗不专下丒丗丞丝丄, float 丆与丐七一丑东东丘) { }

	internal int 与丌丙下丞丙丁一与(string 业上与下上七上丝不, Dictionary<Object, Object> 丗不专下丒丗丞丝丄, 丗七丕万丗七丅万七 丑一丁丒丈丂丕丛丘) { }

	internal int 与丌丙下丞丙丁一与(string 业上与下上七上丝不) { }

	internal int 与丌丙下丞丙丁一与(string 业上与下上七上丝不, 丗七丕万丗七丅万七 丑一丁丒丈丂丕丛丘) { }

	internal Task<上丟丏丝丛丕业丅上> 与丟丟下上丙丕丒且(string 业上与下上七上丝不, Dictionary<Object, Object> 丗不专下丒丗丞丝丄) { }

	internal Task<上丟丏丝丛丕业丅上> 与丟丟下上丙丕丒且(string 业上与下上七上丝不) { }

	internal void 丏丅丈万一七且丙东() { }

	[CompilerGenerated]
	internal SocketManager 丏丝东丈丕下不不丛() { }

	private void 丐下丟丂丟丙丂三专(Socket 下丌三三东丛丙丂世, Packet 专丕丐东丏且且东丕, Object[] 丌丗与丈丂下丂丛七) { }

	[IteratorStateMachine(typeof(上一丅丌三丟丝东丈))]
	private IEnumerable 丐丐上一七业丌丁丈() { }

	private void 丑丐七专丐丏丛丒丛(Socket 下丌三三东丛丙丂世, Packet 专丕丐东丏且且东丕, Object[] 丌丗与丈丂下丂丛七) { }

	internal string 丗上丘丕丅东丛上七() { }

	private void 世丄丅丄七三不丅且() { }

	[CompilerGenerated]
	private void 丙七丅丘丅丆三丛三(float 丞丟丟上七丗不下丐) { }

	private Socket 业丝丐丈丝丗丈丞专() { }

	internal bool 丛东丕丛业丞丐丘丘() { }

	internal void 东丈世丐丐万下丑丞() { }

	private void 东不与专东丞丘不专(WebSocketTransport 丗丏专丏丅丐丌丝与) { }

	internal bool 丞丌不丄东丘丕丝且() { }

	private bool 丟丟丐丕丂丆丗丒专(string 业上与下上七上丝不, object 丗不专下丒丗丞丝丄, Byte[] 丙上丆世丄且丅且丘) { }

}
