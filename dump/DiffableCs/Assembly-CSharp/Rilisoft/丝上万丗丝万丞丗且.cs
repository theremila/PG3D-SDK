namespace Rilisoft;

internal class 丝上万丗丝万丞丗且 : 业与丑丁上世三丗业
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<专丟丝且丅东丈一丂> <>9__54_0; //Field offset: 0x8
		public static Action<专丟丝且丅东丈一丂> <>9__54_1; //Field offset: 0x10
		public static Action<丅丘业万丄丆丟丘专> <>9__54_2; //Field offset: 0x18
		public static Func<丘丌丑专七专七世丈, Boolean> <>9__71_0; //Field offset: 0x20
		public static Func<丘丌丑专七专七世丈, Boolean> <>9__77_0; //Field offset: 0x28
		public static Func<丘丌丑专七专七世丈, Boolean> <>9__79_0; //Field offset: 0x30
		public static Func<丘丌丑专七专七世丈, Boolean> <>9__81_0; //Field offset: 0x38
		public static Func<丘丌丑专七专七世丈, Boolean> <>9__92_0; //Field offset: 0x40
		public static Func<丘丌丑专七专七世丈, Int32> <>9__100_1; //Field offset: 0x48
		public static Func<与丝一七万丏与东丑, Boolean> <>9__115_0; //Field offset: 0x50
		public static Func<丘丌丑专七专七世丈, Boolean> <>9__130_0; //Field offset: 0x58
		public static Func<丘丌丑专七专七世丈, Int32> <>9__130_7; //Field offset: 0x60
		public static Func<丘丌丑专七专七世丈, Int32> <>9__130_8; //Field offset: 0x68
		public static Func<丘丌丑专七专七世丈, 丕丂丛与丄丅丞丟丟> <>9__130_1; //Field offset: 0x70
		public static Func<丘丌丑专七专七世丈, 丌丙不丐丙且丕三业> <>9__130_2; //Field offset: 0x78
		public static Func<KeyValuePair`2<String, GameEventType>, String> <>9__140_1; //Field offset: 0x80
		public static Func<FreeSpin, Int32> <>9__153_2; //Field offset: 0x88
		public static Func<FreeSpin, Int32> <>9__154_2; //Field offset: 0x90

		private static <>c() { }

		public <>c() { }

		internal void 一丙丅万专丌七丞丟(丅丘业万丄丆丟丘专 <p0>) { }

		internal bool 丁丁下丅七丙丌丒丒(丘丌丑专七专七世丈 e) { }

		internal bool 丁与万丂东世丈丛丆(丘丌丑专七专七世丈 e) { }

		internal void 七一丝不三丙丆丝丙(专丟丝且丅东丈一丂 monitor) { }

		internal int 丄丕与东丗丏丂七三(丘丌丑专七专七世丈 e) { }

		internal bool 丅七丞丅丑丘不业丑(丘丌丑专七专七世丈 e) { }

		internal bool 丆七丗三与一业下专(丘丌丑专七专七世丈 e) { }

		internal int 三丘丙丒丈万丙丈上(丘丌丑专七专七世丈 e) { }

		internal string 丌万丞丐丐丐丝上丆(KeyValuePair<String, GameEventType> kv) { }

		internal int 不丏一上万丌丛丐丈(丘丌丑专七专七世丈 e) { }

		internal void 与丝丈且东丅上业丒(专丟丝且丅东丈一丂 monitor) { }

		internal bool 丏东丛丑不三丌东丆(丘丌丑专七专七世丈 e) { }

		internal 丌丙不丐丙且丕三业 丐丂丝丁上丄丈与上(丘丌丑专七专七世丈 e) { }

		internal int 丗东丝丝丗丗丗丄业(FreeSpin s) { }

		internal 丕丂丛与丄丅丞丟丟 且丆专丑丑丘丝丆丟(丘丌丑专七专七世丈 e) { }

		internal int 业丏三丝七丝丑万丞(FreeSpin s) { }

		internal bool 丞东一丟丒丑业丞丑(与丝一七万丏与东丑 x) { }

		internal bool 丟且丌与且丄不丈丑(丘丌丑专七专七世丈 e) { }

	}

	public class FreeSpinsContainer
	{
		[SerializeField]
		public List<FreeSpin> FreeSpins; //Field offset: 0x10

		public FreeSpinsContainer() { }

	}

	private class KnownChestsContainer : ISerializationCallbackReceiver
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0
			public static Func<String, Int32> <>9__3_0; //Field offset: 0x8
			public static Func<Int32, String> <>9__4_0; //Field offset: 0x10

			private static <>c() { }

			public <>c() { }

			internal string 丆丛万丄丂丗丆丄丄(int i) { }

			internal int 万丕丝且丗不丗万丐(string r) { }

		}

		[SerializeField]
		private List<Int32> _keys; //Field offset: 0x10
		[SerializeField]
		private List<String> _values; //Field offset: 0x18
		public Dictionary<Int32, List`1<Int32>> Events; //Field offset: 0x20

		public KnownChestsContainer() { }

		public override void OnAfterDeserialize() { }

		public override void OnBeforeSerialize() { }

	}

	private class LastSavedEventDataObject : ISerializationCallbackReceiver
	{
		[SerializeField]
		private List<Int32> _keys; //Field offset: 0x10
		[SerializeField]
		private List<String> _values; //Field offset: 0x18
		public Dictionary<Int32, String> Events; //Field offset: 0x20

		public LastSavedEventDataObject() { }

		public override void OnAfterDeserialize() { }

		public override void OnBeforeSerialize() { }

	}

	[CompilerGenerated]
	private sealed class 丂丛世丟东丕专丄丈
	{
		public List<GameEventType> types; //Field offset: 0x10

		public 丂丛世丟东丕专丄丈() { }

		internal bool 丏不丁丂丏东七且丙(丘丌丑专七专七世丈 e) { }

	}

	[CompilerGenerated]
	private sealed class 七丙上丑丛万丐业三 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public 丝上万丗丝万丞丗且 <>4__this; //Field offset: 0x20
		private WaitForSeconds <waitForSeconds>5__2; //Field offset: 0x28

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
		public 七丙上丑丛万丐业三(int <>1__state) { }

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
	private sealed class 丅丑且丞东丑丕丟一 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public 丝上万丗丝万丞丗且 <>4__this; //Field offset: 0x20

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
		public 丅丑且丞东丑丕丟一(int <>1__state) { }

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
	private sealed class 丅丙七丌丞丙丄丄丘
	{
		public List<String> knownCurrencyEvents; //Field offset: 0x10

		public 丅丙七丌丞丙丄丄丘() { }

		internal bool 丗七七丂丆丄一丒丘(string id) { }

	}

	[CompilerGenerated]
	private sealed class 丆丅丅专丟七丙万丞
	{
		public GameEventType type; //Field offset: 0x10

		public 丆丅丅专丟七丙万丞() { }

		internal bool 丁专业与与丑丂丝丄(丘丌丑专七专七世丈 e) { }

	}

	[CompilerGenerated]
	private sealed class 万丘丅丗丌丙丕丏丛
	{
		public 丘丌丑专七专七世丈 gameEvent; //Field offset: 0x10

		public 万丘丅丗丌丙丕丏丛() { }

		internal bool 丅上世上东业丞万丏(GameEventData d) { }

	}

	[CompilerGenerated]
	private sealed class 三丗专丙丛丅丆丌丈
	{
		public Nullable<GameEventType> eventType; //Field offset: 0x10
		public string key; //Field offset: 0x18

		public 三丗专丙丛丅丆丌丈() { }

		internal void 丝丈丑三丒丐丐业世(GameEventType type) { }

	}

	[CompilerGenerated]
	private sealed class 上世丂丆丟一上三万
	{
		public string eventId; //Field offset: 0x10

		public 上世丂丆丟一上三万() { }

		internal bool 丏丈丛丘且专丆东世(丘丌丑专七专七世丈 e) { }

	}

	[CompilerGenerated]
	private sealed class 上丟丙丐万七丑世丈
	{
		public string eventId; //Field offset: 0x10

		public 上丟丙丐万七丑世丈() { }

		internal bool 丁专业与与丑丂丝丄(丘丌丑专七专七世丈 e) { }

	}

	[CompilerGenerated]
	private sealed class 下一与丙丒丏万丁三
	{
		public GameEventData eventData; //Field offset: 0x10

		public 下一与丙丒丏万丁三() { }

		internal bool 丕丂丅不丙丈丐丌丒(丘丌丑专七专七世丈 e) { }

	}

	[CompilerGenerated]
	private sealed class 下一丗三七业万万丙
	{
		public int chestId; //Field offset: 0x10
		public Nullable<丑丐三一三专丙专丝> type; //Field offset: 0x14

		public 下一丗三七业万万丙() { }

		internal bool 万与丏丆丆丕丏丐丁(FreeSpin s) { }

		internal bool 丌一丂丁上丗丈丌一(FreeSpin s) { }

	}

	[CompilerGenerated]
	private sealed class 下丆丏丘丑专丆丏丞
	{
		public int chestId; //Field offset: 0x10
		public Nullable<丑丐三一三专丙专丝> type; //Field offset: 0x14

		public 下丆丏丘丑专丆丏丞() { }

		internal bool 世不世专丆丁一丘丏(FreeSpin s) { }

		internal bool 丞业丆丕且丐丅丐丒(FreeSpin s) { }

	}

	[CompilerGenerated]
	private sealed class 下三丅下专丌专丙丟
	{
		public GameEventType type; //Field offset: 0x10

		public 下三丅下专丌专丙丟() { }

		internal bool 丆一丄丗上且丄丟丕(丘丌丑专七专七世丈 e) { }

		internal bool 东且丌三万丕一丝专(丘丌丑专七专七世丈 e) { }

	}

	[CompilerGenerated]
	private sealed class 下丟丐丘丟业丕东业 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public bool isLocal; //Field offset: 0x20
		public 丝上万丗丝万丞丗且 <>4__this; //Field offset: 0x28
		private 丝丐丅业丝丒三丐丅 <>8__1; //Field offset: 0x30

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
		public 下丟丐丘丟业丕东业(int <>1__state) { }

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
	private sealed class 丌世丐丝丕丗东业丒
	{
		public int eventUniqueId; //Field offset: 0x10

		public 丌世丐丝丕丗东业丒() { }

		internal bool 丏丈丛丘且专丆东世(丘丌丑专七专七世丈 e) { }

	}

	[CompilerGenerated]
	private sealed class 丑下专丝一丘丁丝下
	{
		public int gameEventShortId; //Field offset: 0x10

		public 丑下专丝一丘丁丝下() { }

		internal bool 东七专丈业东丛业东(丘丌丑专七专七世丈 e) { }

	}

	[CompilerGenerated]
	private sealed class 丑丏东与与丘业丘丕
	{
		public 丕丂丛与丄丅丞丟丟 id; //Field offset: 0x10

		public 丑丏东与与丘业丘丕() { }

		internal bool 七丑丙丟丑且丐丑且(上丆丆丟丌三与丝业 runEventPayload) { }

		internal bool 丐丂丏丙丄与一上上(上丆丆丟丌三与丝业 runEventPayload) { }

	}

	[CompilerGenerated]
	private sealed class 丑丑丄丁三与丐丆丑
	{
		public GameEventType eventType; //Field offset: 0x10

		public 丑丑丄丁三与丐丆丑() { }

		internal bool 丑丟丙丏上万一世丅(KeyValuePair<String, GameEventType> kv) { }

	}

	[CompilerGenerated]
	private sealed class 丒丏三丐丄万不丄丏
	{
		public string eventId; //Field offset: 0x10

		public 丒丏三丐丄万不丄丏() { }

		internal bool 且丄七丞专一业业专(丘丌丑专七专七世丈 e) { }

	}

	[CompilerGenerated]
	private sealed class 丗丄丟与万专三上且
	{
		public string eventId; //Field offset: 0x10

		public 丗丄丟与万专三上且() { }

		internal bool 丑丟丙丏上万一世丅(string id) { }

	}

	[CompilerGenerated]
	private sealed class 业与万丘丘业丞专丘
	{
		public string eventId; //Field offset: 0x10

		public 业与万丘丘业丞专丘() { }

		internal bool 丈丛丌丒一丕丙且丌(丘丌丑专七专七世丈 e) { }

	}

	[CompilerGenerated]
	private sealed class 丝丂丝丗丑丅丙丑下
	{
		public int id; //Field offset: 0x10

		public 丝丂丝丗丑丅丙丑下() { }

		internal bool 丌且丟丄丆丑丗丈丛(丘丌丑专七专七世丈 e) { }

	}

	[CompilerGenerated]
	private sealed class 丝万丕世丝丐与下丝
	{
		public int eventUniqueId; //Field offset: 0x10

		public 丝万丕世丝丐与下丝() { }

		internal bool 丄一丑丄丄丞丆业不(丘丌丑专七专七世丈 e) { }

	}

	[CompilerGenerated]
	private sealed class 丝丐丅业丝丒三丐丅
	{
		public bool isLocal; //Field offset: 0x10
		public 丝上万丗丝万丞丗且 <>4__this; //Field offset: 0x18

		public 丝丐丅业丝丒三丐丅() { }

		internal void 丁丐丘丅丕业丄丞丕(bool success) { }

	}

	[CompilerGenerated]
	private sealed class 丝丕丑万上一丝丝丟
	{
		public string eventId; //Field offset: 0x10

		public 丝丕丑万上一丝丝丟() { }

		internal bool 万三丟丝下专丒不丈(丘丌丑专七专七世丈 e) { }

	}

	[CompilerGenerated]
	private sealed class 丞业丗下丏一丙与丛
	{
		public GameEventType type; //Field offset: 0x10

		public 丞业丗下丏一丙与丛() { }

		internal bool 丌丆丙世丈丗丂专丂(丘丌丑专七专七世丈 e) { }

	}

	[CompilerGenerated]
	private sealed class 丟丆丐丙丙丂七东丅
	{
		public 丝上万丗丝万丞丗且 <>4__this; //Field offset: 0x10
		public 丘丌丑专七专七世丈 gameEvent; //Field offset: 0x18
		public GameCurrencyData currencyData; //Field offset: 0x20

		public 丟丆丐丙丙丂七东丅() { }

		internal void 丛丙上三丅七丛东丝() { }

	}

	[CompilerGenerated]
	private sealed class 丟专三丛丘万丗丘一 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public long seconds; //Field offset: 0x20
		public 丝上万丗丝万丞丗且 <>4__this; //Field offset: 0x28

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
		public 丟专三丛丘万丗丘一(int <>1__state) { }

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
	private static Action 丕丐三上专丄东丈丝; //Field offset: 0x0
	private const long 丝万上不东丐万丂丕; //Field offset: 0x0
	[CompilerGenerated]
	private static Action 丟丈丕一七世丘丂七; //Field offset: 0x8
	[CompilerGenerated]
	private static Action 三一业东且不与丏丞; //Field offset: 0x10
	[CompilerGenerated]
	private static Action 丌丑丈丗丙丏下丕丙; //Field offset: 0x18
	[CompilerGenerated]
	private static Action 丄丛七丝上丙丛丂丛; //Field offset: 0x20
	[CompilerGenerated]
	private static Action 世丝丛不丝丏业丏丅; //Field offset: 0x28
	[CompilerGenerated]
	private static Action<Int32> 业丂七丈且丌丕东三; //Field offset: 0x30
	private static 丝上万丗丝万丞丗且 丑丝丈下下下丁丗丒; //Field offset: 0x38
	internal static readonly Dictionary<String, GameEventType> 世丏丘丝七丈丑丛丅; //Field offset: 0x40
	internal static readonly Dictionary<String, Int32> 丒丐一一丙丑丄丈不; //Field offset: 0x48
	internal static readonly Dictionary<Int32, String> 业上万业丝且丗丆三; //Field offset: 0x50
	private static 不不丑万世丑丄丕丁 丕丈世丏不不丏丆丘; //Field offset: 0x58
	private static Dictionary<Int32, String> 业丕专丘一丂丅丗丌; //Field offset: 0x60
	[CompilerGenerated]
	private static Action 万与专丗上不上丝丕; //Field offset: 0x68
	private readonly List<Int32> 与丘东丁与丂丙丆丑; //Field offset: 0x10
	private List<丘丌丑专七专七世丈> 丒不一丏丒与丑丛丁; //Field offset: 0x18
	private Dictionary<丕丂丛与丄丅丞丟丟, 丌丙不丐丙且丕三业> 专不丐丂丙丛丟丈丂; //Field offset: 0x20
	private List<GameEventData> 专丘丑专下七丗丟丏; //Field offset: 0x28
	[CompilerGenerated]
	private GameEventDropChanceData <丏三丁东万丕一七丄>k__BackingField; //Field offset: 0x30
	private string 东丟丞与万丏且丗东; //Field offset: 0x38
	private string 丕下丞世七丒丄丅丕; //Field offset: 0x40
	private string 丂丅万丐三丆七丕丗; //Field offset: 0x48
	private 丘丏丂丗丈丟丛丒上<KnownChestsContainer> 丂三世上万不丝丛世; //Field offset: 0x50
	private CancellationTokenSource 且丌上丘丂专丆丂与; //Field offset: 0x58
	private 专丟丝且丅东丈一丂 七丛丌东丑丈丘七丝; //Field offset: 0x60
	private readonly 丄丐七丁专丆丐丗丆<丘丌丑专七专七世丈, 专丟丝且丅东丈一丂> 丕丐丒丒丄丞业世丗; //Field offset: 0x68
	private readonly 三丛丞东丙丆丟专丆<List<Int32>> 丛不七丐丒丂丙上丄; //Field offset: 0x70
	private 三丛丞东丙丆丟专丆<List<String>> 丁与专丑丟不世业且; //Field offset: 0x78
	private 三丛丞东丙丆丟专丆<List<String>> 丘三丘丑丞丈丁丕专; //Field offset: 0x80
	[CompilerGenerated]
	private bool <丛丆世丟下丞专丞丄>k__BackingField; //Field offset: 0x88
	private Coroutine 丌东丒不丄与丟丘丟; //Field offset: 0x90
	private Coroutine 三丙丕丙丌丄丛丆丛; //Field offset: 0x98
	private Coroutine 丐三丙丌七业与三丒; //Field offset: 0xA0
	private 三丛丞东丙丆丟专丆<List<Int32>> 三丁丄丒丗丙东丅丂; //Field offset: 0xA8
	private Dictionary<String, List`1<DroppedItemData>> 丁丂七丁丛丁七专丝; //Field offset: 0xB0
	[CompilerGenerated]
	private Action<丅丘业万丄丆丟丘专> 三专丁丐丙且三三丆; //Field offset: 0xB8

	internal static event Action 丄丛七丝上丙丛丂丛
	{
		[CompilerGenerated]
		internal add { } //Length: 242
		[CompilerGenerated]
		internal remove { } //Length: 242
	}

	internal static event Action 万与专丗上不上丝丕
	{
		[CompilerGenerated]
		internal add { } //Length: 242
		[CompilerGenerated]
		internal remove { } //Length: 242
	}

	internal static event Action 三一业东且不与丏丞
	{
		[CompilerGenerated]
		internal add { } //Length: 242
		[CompilerGenerated]
		internal remove { } //Length: 242
	}

	private event Action<丅丘业万丄丆丟丘专> 三专丁丐丙且三三丆
	{
		[CompilerGenerated]
		private add { } //Length: 186
		[CompilerGenerated]
		private remove { } //Length: 186
	}

	internal static event Action 丌丑丈丗丙丏下丕丙
	{
		[CompilerGenerated]
		internal add { } //Length: 242
		[CompilerGenerated]
		internal remove { } //Length: 242
	}

	private override event Action<丅丘业万丄丆丟丘专> 丏丗丌丘丞丏且丅丑
	{
		private add { } //Length: 186
		private remove { } //Length: 186
	}

	internal static event Action 丕丐三上专丄东丈丝
	{
		[CompilerGenerated]
		internal add { } //Length: 238
		[CompilerGenerated]
		internal remove { } //Length: 238
	}

	internal static event Action 世丝丛不丝丏业丏丅
	{
		[CompilerGenerated]
		internal add { } //Length: 242
		[CompilerGenerated]
		internal remove { } //Length: 242
	}

	internal static event Action<Int32> 业丂七丈且丌丕东三
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	internal static event Action 丟丈丕一七世丘丂七
	{
		[CompilerGenerated]
		internal add { } //Length: 242
		[CompilerGenerated]
		internal remove { } //Length: 242
	}

	private override 丅丘业万丄丆丟丘专 丄且不且丗上一丄丏
	{
		private get { } //Length: 6
	}

	private static bool 丅丘三丗一且丆东世
	{
		private get { } //Length: 3
	}

	internal GameEventDropChanceData 丆丅专丂不丂七上下
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private bool 丆不万丝世世业与丛
	{
		private get { } //Length: 182
	}

	public 丘丌丑专七专七世丈 丆专世世丆万东丄丌
	{
		 get { } //Length: 73
	}

	internal List<GameEventData> 丆业丆丛三丌丙世丞
	{
		internal get { } //Length: 5
	}

	internal static Dictionary<Int32, List`1<Int32>> 丌丂丝下丒丑与丒丞
	{
		internal get { } //Length: 200
	}

	internal static Dictionary<Int32, String> 丌上丈丒且丈丌丁丕
	{
		internal get { } //Length: 64
	}

	public 丘丌丑专七专七世丈 丐丘世丌丂丞丁万丏
	{
		 get { } //Length: 288
	}

	private List<FreeSpin> 丑丏丁丈丄万且丂三
	{
		private get { } //Length: 79
	}

	public 丘丌丑专七专七世丈 丒七丂七丟丒丟业丛
	{
		 get { } //Length: 288
	}

	public static 丝上万丗丝万丞丗且 丒丘丆丒丟丕万东东
	{
		 get { } //Length: 177
	}

	public bool 专且丐丞丝与丁丈七
	{
		 get { } //Length: 187
	}

	public IEnumerable<丘丌丑专七专七世丈> 世专丂丆丏丂丈专下
	{
		 get { } //Length: 273
	}

	public List<丘丌丑专七专七世丈> 业丅下丘下业丑且丈
	{
		 get { } //Length: 58
	}

	public 丘丌丑专七专七世丈 丛世东东丐东丞丝且
	{
		 get { } //Length: 503
	}

	internal bool 东丗七东丁丒丈业七
	{
		internal get { } //Length: 64
	}

	public private bool 丞不万七丕与东东万
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	private static Dictionary<Int32, String> 丞与丅丐万上丑丌专
	{
		private get { } //Length: 772
		private set { } //Length: 444
	}

	private static 丝上万丗丝万丞丗且() { }

	private 丝上万丗丝万丞丗且() { }

	private override 丅丘业万丄丆丟丘专 一丒三且丅丙东丆世() { }

	public bool 一且丝丛下丂业七丌(int 一丐丈万丆丌丁下且, Nullable<丑丐三一三专丙专丝> 专万丁丌且丌万丟丘 = null) { }

	public bool 一丘丕与丏丌丘不丑(int 丄丏且三丘一丛丁丄, int 一丐丈万丆丌丁下且) { }

	public List<丘丌丑专七专七世丈> 丁一丐与丑东不下上() { }

	public 丘丌丑专七专七世丈 丁一丐丞七丄丅丂丒() { }

	internal List<DroppedItemData> 丁丄丕且丝丙丙丏七(Nullable<GameEventType> 丏且丟一丞丁丙丗与) { }

	private override void 丂三丌七下丕丌万三(Action<丅丘业万丄丆丟丘专> 丞丟丟上七丗不下丐) { }

	private void 丂丗丏三丄三丕不专(object 丂且一丙丅丄丆丕下, 一丏丏丈东丒且上丂 三丆专丒丆丙丗丕上) { }

	[CompilerGenerated]
	internal static void 七且丝且万丂丑丟且(Action 丞丟丟上七丗不下丐) { }

	private void 丄丄且丁丌东上丆丒(int 丙丈丗丄丞与丄世丘) { }

	internal void 丄丅丘丂不万丅专且(Nullable<GameEventType> 丏且丟一丞丁丙丗与, List<DroppedItemData> 丌丆东丒万丝业丛丘) { }

	[CompilerGenerated]
	internal static void 丄丒业下丞丆业且东(Action<Int32> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal static void 丄丗不丈丗丗丏专丄(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal static void 丅丅丅丕丌丆三丟丝(Action 丞丟丟上七丗不下丐) { }

	public void 丅万丏丙丛不丑丌万(int 丄丏且三丘一丛丁丄, IEnumerable<Int32> 丆丝丐上与不丈丗丈) { }

	internal bool 丅万东丁且与丙三丅(string 万不丁丅三丒且丗不) { }

	private void 丅下丅丅一世万业丝(string 业丏与且丛丐丑丁丙, bool 丅与丙丐丒丞且上丗) { }

	public 丘丌丑专七专七世丈 丅不丕丐丐丑与丞三() { }

	internal static Dictionary<Int32, String> 丅业专丐丒丟丗下与() { }

	public 丘丌丑专七专七世丈 丆与丗丏下丙丙下丙(int 与一丄丌丁丄专丘丈) { }

	private override void 丆丐丆不一上世三业(Action<丅丘业万丄丆丟丘专> 丞丟丟上七丗不下丐) { }

	private override void 丆专丛丞丈且三专丗(IReadOnlyList<上丆丆丟丌三与丝业> 丆丗丟丅丘丅丕万丂) { }

	public bool 丆世专丙东七丙丗丄(string 与丗且不专丛东丘世) { }

	private static bool 丆丝丙丌丟丐丄丗上() { }

	[CompilerGenerated]
	private void 万丂下丒东上丞丅丑(bool 丞丟丟上七丗不下丐) { }

	private bool 万丕丄下上丒不下七(string 丛丁且不丏丑七丛丁, string 上三丗业丟上丆三丌, out string 丞东丙丄丑丈专丝丆, out int 丑与世丈专不丕丛丞) { }

	private bool 万丕丄下上丒不下七(string 丛丁且不丏丑七丛丁, string 上三丗业丟上丆三丌, out 七丈丂专丐丒丄专东 丐丈丗丗丟丟三丅丌) { }

	public IEnumerable<丘丌丑专七专七世丈> 丈万丅丁丅丟且丌东() { }

	[IteratorStateMachine(typeof(下丟丐丘丟业丕东业))]
	private IEnumerator 丈三业万丒丛与不丁(bool 丅与丙丐丒丞且上丗) { }

	internal bool 丈上丕丆丆下不丒丅(丘丌丑专七专七世丈 丘下丘丘一上丌且丕) { }

	[CompilerGenerated]
	private void 丈且丛丕丘三丌三丌(Action<丅丘业万丄丆丟丘专> 丞丟丟上七丗不下丐) { }

	private List<FreeSpin> 丈丙丛丐业丞丌不世() { }

	internal bool 三丂且丕丞下不不不(丘丌丑专七专七世丈 业不丙丘东丗与丄丁, 上上世丏丟丁丝一三 丏丆一丌专丁丙东丞, int 三世业下与万业丆专 = 1) { }

	[CompilerGenerated]
	private void 三三丐东世业万丟上(Action<丅丘业万丄丆丟丘专> 丞丟丟上七丗不下丐) { }

	public void 三丛丝丒丝丟丏丁丈() { }

	public 丘丌丑专七专七世丈 上丌上丐丒与丞丒丅(List<GameEventType> 丏且丟一丞丁丙丗与, Nullable<Int64> 世丆与世丌丆专丈东 = null) { }

	public 丘丌丑专七专七世丈 上丌上丐丒与丞丒丅(string 上三丗业丟上丆三丌) { }

	public 丘丌丑专七专七世丈 上丌上丐丒与丞丒丅(GameEventType 丏且丟一丞丁丙丗与, Nullable<Int64> 世丆与世丌丆专丈东 = null) { }

	public 丘丌丑专七专七世丈 上丌上丐丒与丞丒丅(int 与一丄丌丁丄专丘丈) { }

	[IteratorStateMachine(typeof(丅丑且丞东丑丕丟一))]
	private IEnumerator 上且丅丟且业丘且一() { }

	public bool 上且且丅丂七丝丕丁() { }

	[CompilerGenerated]
	public bool 上丞丆一业丆上丕丛() { }

	private static void 下丄丂丘丄丝丗下丘(Dictionary<Int32, String> 丞丟丟上七丗不下丐) { }

	private List<丂七丙丟丛东丄丑丑> 丌丏世丐世丕丐一丅(丘丌丑专七专七世丈 丘下丘丘一上丌且丕, GameCurrencyData 三丘下三丕丐七东丆) { }

	public IEnumerable<Int32> 丌丙丄丈丅丗丘丒东(int 丄丏且三丘一丛丁丄) { }

	private void 丌丛不丆丘丄丛丙专(List<GameEventData> 丄丆世世丘上丙丕下) { }

	private bool 丌丝丂丘与一丏七丙(string 丒丈丌丝丗丅丛七丞, out List<GameEventData>& 丕万三丕万一丘丐丆, out GameEventDropChanceData 丌一丕业七丒丑丗丟) { }

	[IteratorStateMachine(typeof(丟专三丛丘万丗丘一))]
	private IEnumerator 不七丂不且东丅丆下(long 丘三丘万丐与丐丂丗) { }

	[CompilerGenerated]
	internal static void 不三世上丗丟丗三世(Action 丞丟丟上七丗不下丐) { }

	public int 不与且丁丑丒丗丌丆(int 一丐丈万丆丌丁下且, Nullable<丑丐三一三专丙专丝> 专万丁丌且丌万丟丘 = null) { }

	internal void 不丗丗世丅万世与与(Nullable<GameEventType> 丏且丟一丞丁丙丗与) { }

	public 丘丌丑专七专七世丈 与丌丑丂丞丐丝专三(string 与丗且不专丛东丘世) { }

	private bool 与丝丄丂丙专丌丒三() { }

	[CompilerGenerated]
	internal static void 与丝万一业世丕丅世(Action 丞丟丟上七丗不下丐) { }

	private void 丏丂丞三下丙丌丛丕() { }

	public void 丏丄且丅丙丞专丄不(int 与一丄丌丁丄专丘丈) { }

	[CompilerGenerated]
	internal static void 丏三专丁丕丏不丁东(Action 丞丟丟上七丗不下丐) { }

	internal static 七丈丂专丐丒丄专东 丏上且与且下丁不丅(int 万万丈丒七丆上丐丕) { }

	private void 丏不丗丏丟丟丁东丅(丘丌丑专七专七世丈 丘下丘丘一上丌且丕, GameCurrencyData 三丘下三丕丐七东丆) { }

	internal bool 丏专与东一丕专丂丒() { }

	public bool 丏丗丁不丐不丗上丒(int 丌丑下三世丘丁专且) { }

	internal void 丏丝丛丑丈丐一三下(string 万不丁丅三丒且丗不) { }

	internal static void 丐丁三丅丅丏丘丁下(string 上三丗业丟上丆三丌, bool 丒丂世丈专丄丕一丑) { }

	private void 丐万上东丝丙丏丙且(GameEventChestData 丄万万丞且且丂丙业) { }

	[CompilerGenerated]
	internal static void 丐丈三丏七丗丐且丐(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal static void 丐三丁东不丆上业丗(Action 丞丟丟上七丗不下丐) { }

	public bool 丐世不丗且丅不世丝(string 上三丗业丟上丆三丌) { }

	public 丘丌丑专七专七世丈 丐世丘与丒万丁丄丌() { }

	[CompilerGenerated]
	internal static void 丐世丟丙下且一三业(Action 丞丟丟上七丗不下丐) { }

	public bool 丐东丏丌一丄丄丈丏(string 上三丗业丟上丆三丌) { }

	public static 丝上万丗丝万丞丗且 丑下与丕一丈丅丁丛() { }

	private void 丒下丅业万不丐丛上(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	public bool 丒不丅业下丕丐七丐(string 上三丗业丟上丆三丌) { }

	public bool 丒丕一丗丑业丑丒丐(int 丌丑下三世丘丁专且) { }

	[IteratorStateMachine(typeof(七丙上丑丛万丐业三))]
	private IEnumerator 专七丒业一三世丂丕() { }

	public void 专与丛东不丟与丑三(int 丌丑下三世丘丁专且) { }

	internal List<GameEventData> 专丒丈万上丐丐丕丅() { }

	private void 专且七丁业专丈下丏(GameEventChestData 丗丙万丒东丑丅丛东, int 丏丛七专三丕丆世一) { }

	public void 专丕一丆丏丟丏丈与(int 一丐丈万丆丌丁下且, 丑丐三一三专丙专丝 专万丁丌且丌万丟丘, int 东不丅丞丞一与丗一, bool 丈丞丒丘一不丒不丕 = true) { }

	private override 不且世丂丂丟丏丄丟 专世丆丑丛丅上不上(丕丂丛与丄丅丞丟丟 上三丗业丟上丆三丌) { }

	internal void 专丘丐丗与不东丛丛(string 万不丁丅三丒且丗不) { }

	internal static 专丟丝且丅东丈一丂 专丘东丌丁专世丆下(丘丌丑专七专七世丈 丘下丘丘一上丌且丕) { }

	public bool 丗丂上丝三丕上丟业(GameEventType 专万丁丌且丌万丟丘) { }

	public void 丗专丂东三丂丛丕三(int 一丐丈万丆丌丁下且, 丑丐三一三专丙专丝 专万丁丌且丌万丟丘, int 东不丅丞丞一与丗一, bool 丈丞丒丘一不丒不丕 = true, 丗下丞上丞丕丒丗丒 丈丏下与丛丑丅丑专 = null) { }

	private void 且万丏七上业丙业专() { }

	internal static bool 且丞丑东丙丑丐万三(string 上三丗业丟上丆三丌) { }

	[CompilerGenerated]
	internal GameEventDropChanceData 且丟丛丄丟丝万丆丂() { }

	public 丘丌丑专七专七世丈 丕丆专七东业与丁丘(string 专丞丂丐七丅丕丄上) { }

	private void 丕丌三世丘世丗丘丁(Nullable<Boolean> 丑丛与与丌丏与世东 = null) { }

	private void 丕丟丒一丅与丘业万(IReadOnlyList<上丆丆丟丌三与丝业> 丆丗丟丅丘丅丕万丂, List<GameEventData> 丐一丕与丒丈一业不) { }

	internal void 世一三丘下丂丂东与(丘丌丑专七专七世丈 丘下丘丘一上丌且丕, GameCurrencyData 三丘下三丕丐七东丆) { }

	private void 世上一不丑丞丁丆三() { }

	internal 专丟丝且丅东丈一丂 世丌丅下丌七丐与不(丘丌丑专七专七世丈 丘下丘丘一上丌且丕) { }

	[CompilerGenerated]
	internal static void 世与丂丅万业七业丟(Action<Int32> 丞丟丟上七丗不下丐) { }

	public LinkedList<丘丌丑专七专七世丈> 世丐业与东与丘与丛(GameEventType 专万丁丌且丌万丟丘) { }

	public List<丘丌丑专七专七世丈> 世丐业与东与丘与丛(List<GameEventType> 与丟丒一且丙下专丐) { }

	private void 丘丈丅七丝丛与下一(List<GameEventData> 丄丆世世丘上丙丕下) { }

	public bool 丘丈丝丘丌下丈丆丕(ref List<丘丌丑专七专七世丈>& 丄丗丈万丆丅丅丏不) { }

	internal bool 丘下丞丟丑业丙丐丙(丘丌丑专七专七世丈 业不丙丘东丗与丄丁, 上上世丏丟丁丝一三 丏丆一丌专丁丙东丞, int 三世业下与万业丆专 = 1, bool 丟丁业三万不业丝上 = false, bool 丌丈下丄业上丆丛丏 = false) { }

	public 丘丌丑专七专七世丈 丘丒万丒且丙且丕与() { }

	internal static IEnumerable<String> 丘丘且世丗且专丂三() { }

	private void 丙丝丞丂丄与丞七一(List<GameEventData> 丄丆世世丘上丙丕下) { }

	private override string 业一丐丂上丁丅丑与(丕丂丛与丄丅丞丟丟 上三丗业丟上丆三丌) { }

	[CompilerGenerated]
	internal static void 业丑丄丆不上丑东七(Action 丞丟丟上七丗不下丐) { }

	private static Dictionary<Int32, String> 丛七不丆丒世丄专东() { }

	public 丘丌丑专七专七世丈 丛丆丕七七丟丁世万(GameEventType 专万丁丌且丌万丟丘) { }

	public bool 丛丙不丑上业丑丕一(GameEventType 丏且丟一丞丁丙丗与, Nullable<Int64> 世丆与世丌丆专丈东 = null) { }

	public 丘丌丑专七专七世丈 丛业丈世业丕东丆丈(string 上三丗业丟上丆三丌) { }

	public 丘丌丑专七专七世丈 丛业丈世业丕东丆丈(GameEventType 专万丁丌且丌万丟丘) { }

	private void 丛东且丂丞业丛丏三() { }

	[CompilerGenerated]
	private void 东丄东丂上丕丟上与(GameEventDropChanceData 丞丟丟上七丗不下丐) { }

	internal static string 东丆丂丙丁丆丅丆世(string 专丞丂丐七丅丕丄上) { }

	internal static string 东丆丂丙丁丆丅丆世(GameEventType 丏且丟一丞丁丙丗与) { }

	private void 东丑与且丒丕丄三丘(GameEventChestData 丄万万丞且且丂丙业) { }

	public bool 东丞丙且与丗丅万下(GameEventType 丏且丟一丞丁丙丗与) { }

	public bool 丝三丐丗世下专丐丟(string 上三丗业丟上丆三丌) { }

	private override 丌丙不丐丙且丕三业 丝上丐丈丂丁丁七丕(丕丂丛与丄丅丞丟丟 上三丗业丟上丆三丌) { }

	internal void 丞丄丈万业下七不丝() { }

	[CompilerGenerated]
	internal static void 丞不丂与丟丈丒且丄(Action 丞丟丟上七丗不下丐) { }

	private void 丞丏丄丆一丁万丗丌(专三业七丟下丟丗丐 丌业三丙东世丕丕丝) { }

	internal bool 丞丘专丆丈丟丞上丝(string 丙丒世丟丂丙七丈丏) { }

	[CompilerGenerated]
	internal static void 丞丛丙丟丟下丐丐丞(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal static void 丞东丌丌丈万丄丂丒(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal static void 丞丞东丐丏不三丌丄(Action 丞丟丟上七丗不下丐) { }

	public int 丟一三且丆三丗上丏(GameEventType 丏且丟一丞丁丙丗与) { }

	internal static Dictionary<Int32, List`1<Int32>> 丟丂丌丂丗专丅丏丘() { }

	private void 丟七东七丅丟丒丅专(GameEventType 且丄丐丄丒丌东丙万, 上上世丏丟丁丝一三 丏丆一丌专丁丙东丞, int 东不丅丞丞一与丗一) { }

	public bool 丟丐不丁丑丈丟丘丘(GameEventType 丏且丟一丞丁丙丗与) { }

	internal bool 丟丐不丁丑丈丟丘丘(int 丟丝万丏丟丑丈丗业) { }

	private void 丟丕且万与七东丛丘() { }

}
