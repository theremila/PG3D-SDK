//Type is in global namespace

public sealed class TournamentController : Singleton<TournamentController>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<Int32, Object>, Int32> <>9__3_0; //Field offset: 0x8
		public static Func<KeyValuePair`2<Int32, Object>, Int32> <>9__3_1; //Field offset: 0x10
		public static Func<KeyValuePair`2<String, Object>, Int32> <>9__3_2; //Field offset: 0x18
		public static Func<KeyValuePair`2<String, Object>, Int32> <>9__3_3; //Field offset: 0x20
		public static Func<KeyValuePair`2<Int32, Int32>, Int32> <>9__3_4; //Field offset: 0x28
		public static Func<KeyValuePair`2<Int32, Int32>, Int32> <>9__3_5; //Field offset: 0x30
		public static Func<Object, 丂七丙丟丛东丄丑丑> <>9__134_0; //Field offset: 0x38

		private static <>c() { }

		public <>c() { }

		internal void 一七丝一丑丄丌丈上() { }

		internal int 丁丁丆丆丏丌丅且丑(KeyValuePair<String, Object> x) { }

		internal int 丂丌丌丆世东丏下丑(KeyValuePair<String, Object> x) { }

		internal int 丄东丛下丂上丛七丌(KeyValuePair<Int32, Object> x) { }

		internal void 丆七丑丅专丄丁丒业() { }

		internal int 丈丈上专与三丈下东(KeyValuePair<Int32, Object> x) { }

		internal int 三业不一一丗一丝丘(KeyValuePair<Int32, Int32> x) { }

		internal int 不丄丑丝且七丌丕丙(KeyValuePair<Int32, Int32> x) { }

		internal 丂七丙丟丛东丄丑丑 不且丞丏丄丒丄丑不(object x) { }

		internal void 丏丗丞专专七丗丅丄(TournamentReward <p0>) { }

		internal void 世三丁丁丌业不业丞() { }

	}

	[CompilerGenerated]
	private sealed class 丂与下一丆东且丗业 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TournamentController <>4__this; //Field offset: 0x20
		public int addedRandomSeconds; //Field offset: 0x28
		private bool <hasTimeLeft>5__2; //Field offset: 0x2C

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
		public 丂与下一丆东且丗业(int <>1__state) { }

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

	public class 丆丞且东丅专业丝不
	{
		public int 不万上丂七上丌丏丛; //Field offset: 0x10
		public int 丟丅丂丟丐三丐丝七; //Field offset: 0x14
		public int 专丛万丞丙丝东且不; //Field offset: 0x18
		public List<OfferItem> 丈丒丅七丑三丟丐丕; //Field offset: 0x20
		public List<OfferItem> 万丒东丑丘丞丁东且; //Field offset: 0x28
		public int 世上丘丒世丁丑丘丄; //Field offset: 0x30
		public string 下万七与与丁丑一丐; //Field offset: 0x38
		public int 丈世丕与业丅丂丝丂; //Field offset: 0x40
		public int 丏业一七丂七丛下万; //Field offset: 0x44
		public int 三三三丛丒丂丙丟丒; //Field offset: 0x48
		public int 丂七丐七专丂丑丙丒; //Field offset: 0x4C

		public 丆丞且东丅专业丝不() { }

		internal OfferItem 丅业丅丅丈丑丒丅丙() { }

		internal OfferItem 与丕丕东丑三与业七() { }

		internal List<丂七丙丟丛东丄丑丑> 丗丛七上且东丟上丈() { }

		private OfferItem 丟专万丘七丝丛丝丆(List<OfferItem> 下专万丞丌丘不不丂) { }

	}

	[CompilerGenerated]
	private sealed class 万丙下丏丝丒丙丏丄 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TournamentController <>4__this; //Field offset: 0x20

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
		public 万丙下丏丝丒丙丏丄(int <>1__state) { }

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

	public enum 丌且丑七丟万丘世丘 : int
	{
		WaitingForStart = 0,
		InProgress = 1,
		Disabled = 2,
		RegistrationClosed = 3,
	}

	[CompilerGenerated]
	private sealed class 丏丗东与丅与丗三业
	{
		public RatingLeague league; //Field offset: 0x10

		public 丏丗东与丅与丗三业() { }

		internal bool 下丅丈上丗丒丌不丏(丝丁一世丅丙万万世 s) { }

	}

	[CompilerGenerated]
	private sealed class 丒丁上丕下丘丕丅七
	{
		public int myLeague; //Field offset: 0x10

		public 丒丁上丕下丘丕丅七() { }

		internal bool 且一丟丏丅且一七丒(丙丂丂东万业丁丑东 r) { }

	}

	[CompilerGenerated]
	private sealed class 丗丌一万万丞业丟丈 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TournamentController <>4__this; //Field offset: 0x20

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
		public 丗丌一万万丞业丟丈(int <>1__state) { }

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
	private sealed class 且丗三一丌丒丙业丞 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TournamentController <>4__this; //Field offset: 0x20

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
		public 且丗三一丌丒丙业丞(int <>1__state) { }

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

	private class 丙丂丂东万业丁丑东
	{
		public int 上丑丗专三丒丌丒且; //Field offset: 0x10
		public 丆丞且东丅专业丝不 且上业万业丛丙三丏; //Field offset: 0x18
		public RatingLeague 专丏不专丅世丙丂丘; //Field offset: 0x20
		public 丆丞且东丅专业丝不 丈丒不上且业丐业丁; //Field offset: 0x28
		public int 丗丅三东丟世一丂不; //Field offset: 0x30
		public int 丐且丄业丏丛丈丛世; //Field offset: 0x34
		public 丆丞且东丅专业丝不 丂丏业丁上丑不一七; //Field offset: 0x38
		public int 丙丁丈万万丅下丑丝; //Field offset: 0x40

		public 丙丂丂东万业丁丑东() { }

	}

	internal const string 一东万一丐七丙丆丕; //Field offset: 0x0
	internal const string 丆丛丄丅丝丟东丁丝; //Field offset: 0x0
	internal const string 上丟世丆业不与且丌; //Field offset: 0x0
	internal const string 丞丅丒丈丁世专丄三; //Field offset: 0x0
	internal const string 上丈东丅且丁丆专丒; //Field offset: 0x0
	internal const string 丌上丑东丑三丕丛丐; //Field offset: 0x0
	private const string 丁丒世三东丛丑东丅; //Field offset: 0x0
	internal const string 专世丁丙丌丐丕一丂; //Field offset: 0x0
	private static 丙丗丈与东不丗下万 丂丒丁丘丕丗上丕不; //Field offset: 0x0
	private static 丙丗丈与东不丗下万 专丑丟七丅丝不丟专; //Field offset: 0x8
	private static 丙丗丈与东不丗下万 丒丌丒丘一世丛下丌; //Field offset: 0x10
	private static bool 丕丙丈丞丙丗丛丟丌; //Field offset: 0x18
	[CompilerGenerated]
	private static int <丁且丛丈一丒丑三丒>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private static Action 丐与丗丞丐七万丟丝; //Field offset: 0x20
	[CompilerGenerated]
	private static Action 七丘三丁东丒一丌丏; //Field offset: 0x28
	[CompilerGenerated]
	private static Action 万丗丆丞且上丘丈丑; //Field offset: 0x30
	[CompilerGenerated]
	private static Action<TournamentReward> 丅丒东丁业不丙三一; //Field offset: 0x38
	private 且丌专丗七丈专万不 丗与一不丕丂一三丂; //Field offset: 0x20
	[CompilerGenerated]
	private 丆丞且东丅专业丝不 <丒丐丟丞丂丙且丟丟>k__BackingField; //Field offset: 0x28
	private string 万丘丐丞丕丏不下丑; //Field offset: 0x30
	private Coroutine 下世丒丞丑七丝下丏; //Field offset: 0x38
	private TournamentReward 丅丑丝下丑专丅三丘; //Field offset: 0x40
	private 三丐世丑丐丗世丂丒 三不业丗上丄丐丘业; //Field offset: 0x48
	private Coroutine 业专丙与丆丄万丕三; //Field offset: 0x50
	private int 上不丑七丙丒东丈七; //Field offset: 0x58
	private bool 且且下东丅丕与丙丙; //Field offset: 0x5C
	private 丌且丑七丟万丘世丘 丘丄丂丘下丝丑世且; //Field offset: 0x60
	[CompilerGenerated]
	private int <丒丘丟三丒丝丈丝丂>k__BackingField; //Field offset: 0x64
	[CompilerGenerated]
	private int <七且且世丟且上世丘>k__BackingField; //Field offset: 0x68
	internal long 丛丒丟丌丒丈上丛丙; //Field offset: 0x70
	[CompilerGenerated]
	private TournamentLeaderboard <丈一丞丞下丙与丁丐>k__BackingField; //Field offset: 0x78

	internal static event Action 七丘三丁东丒一丌丏
	{
		[CompilerGenerated]
		internal add { } //Length: 242
		[CompilerGenerated]
		internal remove { } //Length: 242
	}

	internal static event Action<TournamentReward> 丅丒东丁业不丙三一
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	internal static event Action 万丗丆丞且上丘丈丑
	{
		[CompilerGenerated]
		internal add { } //Length: 242
		[CompilerGenerated]
		internal remove { } //Length: 242
	}

	internal static event Action 丐与丗丞丐七万丟丝
	{
		[CompilerGenerated]
		internal add { } //Length: 242
		[CompilerGenerated]
		internal remove { } //Length: 242
	}

	internal TournamentLeaderboard 丂下丆业丟且与专丈
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal static bool 七丕丌万丟万世丛丞
	{
		internal get { } //Length: 208
	}

	internal static int 丆丌丕丗丈丘丘专万
	{
		internal get { } //Length: 112
		internal set { } //Length: 128
	}

	internal int 丆丘丗丆丂东丈下丝
	{
		[CompilerGenerated]
		internal get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal static int 三丞丆不上丝丆丄丘
	{
		internal get { } //Length: 112
		internal set { } //Length: 128
	}

	internal bool 上与丁不万丕丈世丂
	{
		internal get { } //Length: 9
	}

	internal static bool 下丅丗专万丟业业丑
	{
		internal get { } //Length: 79
	}

	internal static bool 与丏丈下业丂且不丙
	{
		internal get { } //Length: 117
		private set { } //Length: 119
	}

	internal 丁丕三丟业丟七专不 与世丝一丁丁丙且丄
	{
		internal get { } //Length: 23
	}

	internal 丆丞且东丅专业丝不 专丏丛下丛东丄一丝
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	internal TournamentReward 且丆丘丂上且丏丆丈
	{
		internal get { } //Length: 5
	}

	internal 且丌专丗七丈专万不 且丌专丗七丈专万不
	{
		internal get { } //Length: 5
	}

	internal static bool 丕东七业丘七业丑丕
	{
		internal get { } //Length: 79
		private set { } //Length: 84
	}

	internal int 丘丕一世业与七丕丛
	{
		internal get { } //Length: 124
	}

	internal 丌且丑七丟万丘世丘 丘世丆与丏丛一丑万
	{
		internal get { } //Length: 4
		private set { } //Length: 119
	}

	internal int 业丛且丂万丏丑丅丕
	{
		internal get { } //Length: 13
	}

	internal int 丝业东丙丙与三丙丂
	{
		[CompilerGenerated]
		internal get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal static int 丞丌丕丑一丞丈业与
	{
		[CompilerGenerated]
		internal get { } //Length: 78
		[CompilerGenerated]
		private set { } //Length: 83
	}

	internal string 丞丗丞且一丌丗丛一
	{
		internal get { } //Length: 57
		private set { } //Length: 204
	}

	private static TournamentController() { }

	public TournamentController() { }

	protected virtual void Awake() { }

	private void OnDestroy() { }

	internal static void Reset() { }

	private void Update() { }

	internal void 一丁丆与丟上专上丑() { }

	private void 一七丘下丐丐丘丝丈() { }

	internal int 一丐丆丁丑丙丅丅万(RatingLeague 专丏不专丅世丙丂丘) { }

	private void 一且丙七丗丗丝且丝(丌且丑七丟万丘世丘 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private void 一丙与世上丏一专丂(int 丞丟丟上七丗不下丐) { }

	private void 丁丂丈丏丈丛丌三三(string 丄丝专世丝三与丗丌) { }

	internal int 丁丄丑丈丞丄丒丄世() { }

	private void 丁丏丌不丁丏丁丘丏() { }

	private static TournamentReward 丁专丕丒七丝专丝万(Dictionary<String, Object> 三丒与丐丛世丂不不) { }

	internal static bool 丁丗丕下且丄丗万丛() { }

	[CompilerGenerated]
	internal int 丂丛且世丌丟丟丂丙() { }

	[CompilerGenerated]
	private static void 七七上丞丞一下业且(int 丞丟丟上七丗不下丐) { }

	internal static void 七丅丁与丞丐丐与丏(bool 世下丕丟万丞丛世东) { }

	private void 七丛不丕万下丛丛丂(RatingLeague 专丏不专丅世丙丂丘) { }

	[IteratorStateMachine(typeof(丂与下一丆东且丗业))]
	private IEnumerator 丄丈三且与丕丁且丐(int 丆下一丐丏丛三丘且) { }

	private static bool 丄丟东丝丛世世世业() { }

	private static Dictionary<Int32, Int32> 丅丝专丐丆与东丙丆() { }

	internal 且丌专丗七丈专万不 丆一专与丙上丑七万() { }

	internal void 丆丙丂丒万丒七丝丗(TournamentReward 丐丄丗丑丗丁丆万丁) { }

	[IteratorStateMachine(typeof(且丗三一丌丒丙业丞))]
	private IEnumerator 万丏丆且丛万丟丈丏() { }

	internal static bool 万世业下丑世下业东() { }

	internal static void 万丝专丕三丟丘丅丅(int 丞丟丟上七丗不下丐) { }

	[IteratorStateMachine(typeof(万丙下丏丝丒丙丏丄))]
	private IEnumerator 丈丂丗丙丆丘万下三() { }

	internal static bool 丈七且万一丆丏专且(RatingLeague 专丏不专丅世丙丂丘) { }

	private void 丈且七丘丙丙丅丞丏() { }

	[CompilerGenerated]
	internal static void 三丒下且丘下丑丗万(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal static void 上丝丙一世丄七丆东(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal void 上丟三三七丙且丌丒(丆丞且东丅专业丝不 丞丟丟上七丗不下丐) { }

	private static void 下丅丄丄丕业丒丘丘(TournamentReward 东且丐丕丄万丛世一) { }

	internal void 下三世丕丄世世世丄() { }

	[CompilerGenerated]
	internal TournamentLeaderboard 下丐丕丂丗丙丐丄丄() { }

	private static 丆丞且东丅专业丝不 下丑丄丈丗丞丆丟丄(int 丞业丆丘丂丞丄丕丐, int 丄丆业丘丑上丒专东, int 丟丂专丈丆下七丈丌, List<丙丂丂东万业丁丑东> 丈丑世丟七丟丛丈丟) { }

	[CompilerGenerated]
	internal 丆丞且东丅专业丝不 下世东丙丛丘丗业丝() { }

	internal static RatingLeague 下丘下丞七上丘丛业(RatingLeague 专丏不专丅世丙丂丘) { }

	internal static void 丌丈丐丙丟世万丄丏(TournamentReward 丐丄丗丑丗丁丆万丁) { }

	internal int 丌上丂丁上丁丑丗三() { }

	internal static int 丌丌且丟丞丈丟上丘() { }

	internal static ConfigId 丌丏专不丑丘丆世业(bool 丏丟丟丏丟专丒丁专) { }

	[CompilerGenerated]
	internal static int 丌丙与丕丞丂一丈且() { }

	internal void 丌业不丝专上丁丐丐() { }

	private void 与丌丈丝专丒丅业业() { }

	private static bool 与丐丑丄丙且丄且下(Dictionary<String, Object> 上七丝丑丛丟不东丌, string 丑丌丑丘下万万丁与, string 丐与丟三丈丌丅七业, string 丗丑不世丈上与丟东, out int 丛万七七万与丌上丅) { }

	[CompilerGenerated]
	internal static void 与世丝上七丅丂万七(Action<TournamentReward> 丞丟丟上七丗不下丐) { }

	internal static void 与丟丘丌丛丅世专下() { }

	private void 丏丂丞三下丙丌丛丕(object 丂且一丙丅丄丆丕下, 一丏丏丈东丒且上丂 三丆专丒丆丙丗丕上) { }

	[CompilerGenerated]
	internal static void 丏业世丄上丂丐七丙(Action 丞丟丟上七丗不下丐) { }

	private static bool 丏东丌丗不与万丙万(Dictionary<String, Object> 上七丝丑丛丟不东丌, string 丑丌丑丘下万万丁与, string 丐与丟三丈丌丅七业, string 丗丑不世丈上与丟东, out string 丛万七七万与丌上丅) { }

	[CompilerGenerated]
	internal static void 丐七且东七七丒丌丈(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private void 丐丏丈丄东丒丑丝东(int 丞丟丟上七丗不下丐) { }

	internal bool 丐丒丗专专专世丆丑() { }

	internal void 丐丟丘不丐不丞丅专() { }

	private void 丑七丐丟丑丗丏七丟(string 丞丟丟上七丗不下丐) { }

	private void 丑丆且下丌上与万丌() { }

	private static void 丑丌丟丘丕丗专且丄() { }

	private void 丑且丗丄丒专丘一不() { }

	[CompilerGenerated]
	private void 丒东下丏万丌丗丛丒(TournamentLeaderboard 丞丟丟上七丗不下丐) { }

	private void 专世丕丗丟丙丂丕丟() { }

	internal static bool 丗丑一丆丁且不丕丆() { }

	internal static bool 且丂丝丞下丂七丟上() { }

	[IteratorStateMachine(typeof(丗丌一万万丞业丟丈))]
	private IEnumerator 且与业丒万丈一一一() { }

	private void 且丑丑丂上丌业丈且() { }

	private bool 且丕不丆且业丝上七(string 万丟丛世丑丅且丂三) { }

	private static List<丙丂丂东万业丁丑东> 且丟一丑丘一专丛丌(Dictionary<String, Object> 丑上丄丆世业七丛丞) { }

	internal 丁丕三丟业丟七专不 丕丅丙一三丄丕三丕() { }

	internal TournamentReward 丕三丗丕专丌业一上() { }

	private void 丕与三丂丏且与丆专() { }

	internal static bool 丕与丑丕七丐丙三东() { }

	private static void 丕世丁专一上丕东丝(bool 丞丟丟上七丗不下丐) { }

	private void 丕丞万七一丆丞丌三() { }

	private void 世丄丈丟丟丘丈丌业() { }

	private void 丘丌丗专丑业且万丈(object 丂且一丙丅丄丆丕下, 一丏丏丈东丒且上丂 三丆专丒丆丙丗丕上) { }

	internal static int 丘且且丒丝丈且丕丌(RatingLeague 专丏不专丅世丙丂丘) { }

	private void 丘丙丑且丛一万丕世() { }

	internal static List<TournamentPlayer> 丘丝七丏丅丄丙丒下() { }

	internal static int 丘丝上丙丂丒不丒丏() { }

	private static void 丙一世世丏丄一万且(bool 丞丟丟上七丗不下丐) { }

	internal static void 丙七上丌丝且丗一丈() { }

	private static bool 丙上丂丆丝丝丏下且(Dictionary<String, Object> 上七丝丑丛丟不东丌, string 丑丌丑丘下万万丁与, string 丐与丟三丈丌丅七业, string 丗丑不世丈上与丟东, out bool 丛万七七万与丌上丅) { }

	internal static void 业丙万与丅丗丗丄丏(int 丞丟丟上七丗不下丐) { }

	private static string 业丟不丐丆丕丌业丙(string 上不丅丏丛丙与业丞) { }

	[CompilerGenerated]
	internal static void 丛丁丕七丑丝丘七且(Action 丞丟丟上七丗不下丐) { }

	internal static void 丛七丞丕丘东丛丐专() { }

	internal string 丛丈丏丕丐专三东一() { }

	private void 丛丝丆丐丈丂丑丂专() { }

	private void 东七世丘丆东丁万下() { }

	internal 丌且丑七丟万丘世丘 东丏三丛丒万七三丝() { }

	[CompilerGenerated]
	internal static void 东丏丙丌万丒丟丄丗(Action<TournamentReward> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal int 东专丞七与丌丗丈东() { }

	internal static int 丝丐丄丈丅丘丟丝丗(RatingLeague 专丏不专丅世丙丂丘) { }

	internal void 丞三与丙不丗七不丛() { }

	internal static void 丞丙七丂丑丗丐丈丟(RatingLeague 专丏不专丅世丙丂丘, int 丆丂丂七与丂专丈专) { }

	internal void 丟上七丅七三丕七丅() { }

	[CompilerGenerated]
	internal static void 丟且丙丕专与世丂丏(Action 丞丟丟上七丗不下丐) { }

	private void 丟丕东丐丒丝东丌七() { }

}
