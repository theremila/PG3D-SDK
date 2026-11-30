//Type is in global namespace

internal class GameConnect : VTableHolder
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<不丕丏丞世七东丁丘, Int32> <>9__200_0; //Field offset: 0x8
		public static Func<SceneInfo, Int32> <>9__276_0; //Field offset: 0x10
		public static Func<SceneInfo, Int32> <>9__276_1; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal int 丁东丈与专丅丝万丟(不丕丏丞世七东丁丘 m) { }

		internal int 丐七丝丅丘丙丄丑与(SceneInfo si) { }

		internal int 丝丗三丒丌丗业丘与(SceneInfo si) { }

		internal void 丝丙世丘与丁丛万丞(业与东丞七丛万且丝 _) { }

	}

	public enum 丁不丘丏不丘专一丑 : int
	{
		other = 0,
		user_choice = 1,
		random = 2,
		random_forced = 3,
	}

	public struct 丅业世丘丘丁丈丟丆
	{
		private static readonly 丅业世丘丘丁丈丟丆 丈丅丗下不丆丟专丁; //Field offset: 0x0
		internal bool 七丛丟丈与上且丘丙; //Field offset: 0x0
		internal string 丕与丟丟丗丙专丆丕; //Field offset: 0x8
		internal string 与且且上七业丕丟与; //Field offset: 0x10

		internal static 丅业世丘丘丁丈丟丆 一丗下丁世丗业上丈
		{
			internal get { } //Length: 100
		}

		private static 丅业世丘丘丁丈丟丆() { }

		internal 丅业世丘丘丁丈丟丆(string 一下丟丝丂下上丐丞) { }

		internal static 丅业世丘丘丁丈丟丆 丗三丈七丅丂丒一丕() { }

	}

	[CompilerGenerated]
	private sealed class 丆业丝丟丏丌丟丏丘 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public SceneInfo scInfo; //Field offset: 0x20
		public GameConnect <>4__this; //Field offset: 0x28
		private 专丟丝且丅东丈一丂 <monitor>5__2; //Field offset: 0x30
		private long <lastBytes>5__3; //Field offset: 0x38
		private float <lastProgressAt>5__4; //Field offset: 0x40
		private float <nextSampleAt>5__5; //Field offset: 0x44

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
		public 丆业丝丟丏丌丟丏丘(int <>1__state) { }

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

	private enum 万世丅丞丗丈丅七丑 : int
	{
		appVersion = 0,
		protocol = 1,
		myPlatformConnect = 2,
		gameVersion = 3,
		gameMode = 4,
		map = 5,
		roomProperty = 6,
		customRules = 7,
		inMatchmaking = 8,
		testServer = 9,
		rawPassword = 10,
	}

	public enum 三丏丌丄丕业与丈丆 : int
	{
		connect_scene = 0,
		quick_match = 1,
	}

	[CompilerGenerated]
	private sealed class 不一业东上且丅丌丁
	{
		public 业与东丞七丛万且丝 mode; //Field offset: 0x10

		public 不一业东上且丅丌丁() { }

		internal bool 丄世不业丛丗丘丏上(SceneInfo map) { }

	}

	internal enum 与丏上丈丑不上且丄 : int
	{
		ios = 1,
		realios = 2,
		custom = 3,
	}

	internal sealed class 丗丘丏专丆丛丙丙丅 : MulticastDelegate
	{

		public 丗丘丏专丆丛丙丙丅(object 业丌丑业下丑丄丑丛, IntPtr 东专丝丛下下专丁丗) { }

		public override IAsyncResult BeginInvoke(int 下丕丕下丕丌丑丂丝, AsyncCallback 丑一丁丒丈丂丕丛丘, object 业丌丑业下丑丄丑丛) { }

		public override void EndInvoke(IAsyncResult 丐丈丗丗丟丟三丅丌) { }

		public override void Invoke(int 下丕丕下丕丌丑丂丝) { }

	}

	internal enum 且万丘丏丕丂世丌丒 : int
	{
		Old = 1,
		Rating = 2,
		Buff = 3,
	}

	internal static 业与东丞七丛万且丝[] 东丗丞丘与世丐丞下; //Field offset: 0x0
	internal const string 丆丒丑上下且下东丛; //Field offset: 0x0
	internal const string 丄丝丛丁与丂丆与丟; //Field offset: 0x0
	internal const string 业丌丂丁七丌丁下上; //Field offset: 0x0
	internal const string 世丛下下丕丘三丛下; //Field offset: 0x0
	internal const string 丁丙丆丛不丗世丆世; //Field offset: 0x0
	internal const string 与丄丏七万丐丆丝丁; //Field offset: 0x0
	internal const string 丗下不丗丞丝丞丕丈; //Field offset: 0x0
	private const float 七七丆丁丗且下世丑; //Field offset: 0x0
	private const float 与丝丅万丌丄丏一七; //Field offset: 0x0
	internal const string 丟丐丒下三万丘下丂; //Field offset: 0x0
	internal const string 且世一不丛丈丈业丐; //Field offset: 0x0
	internal const string 丐且丁丆丁丆丈丞丞; //Field offset: 0x0
	internal const int 专下丅万一丙不专丏; //Field offset: 0x0
	internal static 业与东丞七丛万且丝[] 丛丂丈一且一丅三丕; //Field offset: 0x8
	[CompilerGenerated]
	private static EventHandler 丑东丕一丏丌东万东; //Field offset: 0x10
	internal static readonly String[] 丕丝丕丄且业丘专丕; //Field offset: 0x18
	internal static 丁不丘丏不丘专一丑 丄不世丅下丄下不丑; //Field offset: 0x20
	internal static 三丏丌丄丕业与丈丆 丞与丄丘丈丟丁丌丏; //Field offset: 0x24
	private static readonly IDictionary<Int32, String> 不与丅丅七丑丆丅丂; //Field offset: 0x28
	private static readonly IDictionary<Int32, String> 丕丘与七且与丅丝丘; //Field offset: 0x30
	internal static readonly IDictionary<Int32, String> 三丑丝与丞丄专下下; //Field offset: 0x38
	internal static readonly IDictionary<Int32, String> 丐丛下丒专万不世丈; //Field offset: 0x40
	private static 业与东丞七丛万且丝 三丏且丂丈且丌丛丐; //Field offset: 0x48
	public static Action<业与东丞七丛万且丝> OnGameModeChanged; //Field offset: 0x50
	internal static bool 专丙丆丞专丄七上业; //Field offset: 0x58
	internal static List<且丕丝不丐七一一丂> 丈丆东与一丅七业业; //Field offset: 0x60
	internal static bool 丞丒上业丂丗一业丙; //Field offset: 0x68
	internal static bool 丗丑三丙丗不丕丌万; //Field offset: 0x69
	internal static bool 丘丕丂丂丝上与丌丈; //Field offset: 0x6A
	internal static 上业七东一丘丞丄丄 世下丌丅七与一丝不; //Field offset: 0x6C
	internal static bool 不丝丐丂万丘丟丞七; //Field offset: 0x70
	internal static 丂丐丒专丗不丛不不 丄东东专丄丑丞业丛; //Field offset: 0x78
	internal static readonly string 丁七丆丗不且丌与丆; //Field offset: 0x80
	internal static 与丏上丈丑不上且丄 丒丒丐丁丙丑丄丕丛; //Field offset: 0x88
	internal static int 不丏丕万丄丌东万丝; //Field offset: 0x8C
	internal static string 丑丗丝丑业丞丐丌丈; //Field offset: 0x90
	internal static readonly string 丄丝一丆且丂丟三丟; //Field offset: 0x98
	internal static readonly string 丒丟丒丏丛一与丅上; //Field offset: 0xA0
	internal static readonly string 丗丞丝丌上丆且东不; //Field offset: 0xA8
	internal static readonly string 丏东丒专丗一丞丗丁; //Field offset: 0xB0
	internal static readonly string 世业丑丒业丏丘丅万; //Field offset: 0xB8
	internal static readonly string 下业丆丅丛世丟丕下; //Field offset: 0xC0
	internal static readonly string 丕丆丈丐东专丅下丘; //Field offset: 0xC8
	internal static readonly string 丕不丙丑丟且丗上丁; //Field offset: 0xD0
	internal static readonly string 七丅丅三一三不丞丛; //Field offset: 0xD8
	internal static readonly string 万七万下丂万东丅丂; //Field offset: 0xE0
	internal static readonly string 丁丁东丝丅丙与丕丁; //Field offset: 0xE8
	internal static readonly string 三丕丈三一丙世丏丙; //Field offset: 0xF0
	internal static readonly string 丄丑丘丆且三丟丐万; //Field offset: 0xF8
	internal static readonly string 三丝丐丏丁丑七且丆; //Field offset: 0x100
	internal static readonly string 丈丐专丆丘东丑丕丗; //Field offset: 0x108
	internal static readonly string 丏不专丂丗丈一一七; //Field offset: 0x110
	internal static readonly string 丙丐上丛丒丌丄丂七; //Field offset: 0x118
	internal static string 七丘七丑世丂东七下; //Field offset: 0x120
	internal static readonly string 丏丏丟丟丆丕丝业丑; //Field offset: 0x128
	internal static readonly string 专丏七丙万东丛丞丒; //Field offset: 0x130
	internal static readonly string 丝丁丌与丑丗世万丟; //Field offset: 0x138
	internal static double 丞业世丅上丆一丒万; //Field offset: 0x140
	internal static readonly string 一且专七且丘丑丆丅; //Field offset: 0x148
	internal static readonly string 丑下丆业丄丑丕世丙; //Field offset: 0x150
	internal static readonly string 且且万丑业丟丗丙丛; //Field offset: 0x158
	internal static readonly string 东丞丌且丂丐丗丐万; //Field offset: 0x160
	internal static readonly string 东丑丒丐不丆丂且丐; //Field offset: 0x168
	internal static readonly string 丂丙丆丄丆丆丞丂丌; //Field offset: 0x170
	internal static readonly string 丑丂下丑上丙丄下丂; //Field offset: 0x178
	internal static readonly string 下业上业丂丛上下丌; //Field offset: 0x180
	internal static readonly string 专丗不丑丝丑丛丒丁; //Field offset: 0x188
	internal static readonly string 世丙东丟与三业与丌; //Field offset: 0x190
	internal static readonly string 丗丝丞丒一丘丗丑丅; //Field offset: 0x198
	internal static readonly string 丝万丙丏七丕丂丕丆; //Field offset: 0x1A0
	internal static readonly string 且丁三丘不丞丂丑丒; //Field offset: 0x1A8
	internal static readonly string 丕丈丏丐不东丗丙丕; //Field offset: 0x1B0
	internal static readonly string 七丈专丛丌丞上业丗; //Field offset: 0x1B8
	internal static readonly string 不丕与且万丗东丞东; //Field offset: 0x1C0
	internal static readonly string 东七且世丏万下丝丘; //Field offset: 0x1C8
	internal static readonly string 一与丞七丙上七与与; //Field offset: 0x1D0
	internal static readonly string 丟丙丑丟丐世丗丛且; //Field offset: 0x1D8
	internal static readonly string 丟万丝七丛丁丁丌丝; //Field offset: 0x1E0
	internal static readonly string 万业丝丝丘丁丘不丑; //Field offset: 0x1E8
	internal static readonly string 不万丆业丛上丙丕丐; //Field offset: 0x1F0
	internal static readonly string 万丘丞一专上与世丟; //Field offset: 0x1F8
	internal static readonly string 丕丕丕与与丙下下丂; //Field offset: 0x200
	internal static readonly string 丛与丒上丅丟丌不专; //Field offset: 0x208
	internal static readonly string 专丅东丕三一丆与丁; //Field offset: 0x210
	internal static readonly string 丌丅万丆丗丌丁丂下; //Field offset: 0x218
	internal static readonly string 丐丞丝丕专丟丐丟丗; //Field offset: 0x220
	internal static readonly string 东丗丂万丑丕丈丌丛; //Field offset: 0x228
	internal static readonly string 与三下上丈丑专不丈; //Field offset: 0x230
	internal static readonly string 丛上丒世丈七万丒丏; //Field offset: 0x238
	internal static readonly string 丅丑丏与业丛丝丆丘; //Field offset: 0x240
	internal static readonly string 三万丂丕丑业东丐上; //Field offset: 0x248
	internal static readonly string 丁丘丑丄东且且丄与; //Field offset: 0x250
	internal static readonly string 丗上一上七丒万丕万; //Field offset: 0x258
	internal static readonly string 丂丟丐东丗丅不丅丛; //Field offset: 0x260
	internal static readonly string 丘世万丞丁丝丕与上; //Field offset: 0x268
	internal static readonly string 与世丘丅丟丐丛与丟; //Field offset: 0x270
	internal static readonly string 丌三丙与且丝丈丗下; //Field offset: 0x278
	internal static readonly string 与万三丛下不业丂丞; //Field offset: 0x280
	private static readonly string 丘丄不丗丙业丝三丗; //Field offset: 0x288
	internal static readonly string 丅专丕上丏与丌丌下; //Field offset: 0x290
	internal static readonly string 丆三丄丐丏丄丘东丛; //Field offset: 0x298
	internal static readonly string 三丗丘与丝七东下丟; //Field offset: 0x2A0
	internal static readonly string 上且业丂丛东丗业丑; //Field offset: 0x2A8
	internal static readonly string 丈下丑丐丌丅丒丝丅; //Field offset: 0x2B0
	internal static readonly string 下丏且东专丟丏丞丂; //Field offset: 0x2B8
	internal static readonly string 丁丁丁丒丆丐且世七; //Field offset: 0x2C0
	internal static readonly string 三丛上专万丄丌业丐; //Field offset: 0x2C8
	internal static readonly string 丗丛三七丕不七丘上; //Field offset: 0x2D0
	internal static readonly string 丂丟上且且三丑万业; //Field offset: 0x2D8
	internal static readonly string 且丞丕丌下七丏丞丙; //Field offset: 0x2E0
	internal static readonly string 东上丏不与丞七三上; //Field offset: 0x2E8
	internal static readonly string 丁丙丂三丄丂三丆丅; //Field offset: 0x2F0
	internal static readonly string 丘三业一丄丌上下丕; //Field offset: 0x2F8
	internal static readonly string 丁丌丅七丁三丆七丗; //Field offset: 0x300
	internal static readonly string 丗丗下东丕丌专不丗; //Field offset: 0x308
	internal static readonly string 丘丁丒丑三且丂丛丆; //Field offset: 0x310
	internal static readonly string 且七丛七丞丛不丕业; //Field offset: 0x318
	internal static readonly string 丛丌丗且丟业丆三丄; //Field offset: 0x320
	internal static readonly string 丞三丐丆且丄专丝丕; //Field offset: 0x328
	internal static readonly string 丛丝专世丐一丅三七; //Field offset: 0x330
	internal static readonly string 丁丌万丁下业丗与不; //Field offset: 0x338
	internal static readonly string 万丅三丁丄丝丛上丕; //Field offset: 0x340
	internal static readonly string 三万业东丛丌东七丏; //Field offset: 0x348
	internal static readonly string 世且丟丕东上丝丐丌; //Field offset: 0x350
	internal static readonly string 丂丝丁一世丁不丂丞; //Field offset: 0x358
	internal static readonly string 三丌丆丏丌万丅丒且; //Field offset: 0x360
	internal static readonly string 七丐丘东丘丏专上丒; //Field offset: 0x368
	internal static readonly string 丈专世上上丒丆专与; //Field offset: 0x370
	internal static readonly string 业丌与七丄丁丂丅不; //Field offset: 0x378
	internal static readonly string 丟且业丕一丕丛一丁; //Field offset: 0x380
	internal static string 业丘一且与下丈丐丗; //Field offset: 0x388
	internal static readonly string 一丈不丒与东业丑专; //Field offset: 0x390
	internal static readonly string 东丏丞丘丆丑丛一丝; //Field offset: 0x398
	internal static readonly string 不世丑三丅丑丘丕丘; //Field offset: 0x3A0
	internal static string 三丄丛丁且世上丐业; //Field offset: 0x3A8
	internal static bool 丒不专丗且三丗丏专; //Field offset: 0x3B0
	internal static string 且专丏三丈三丙丐丕; //Field offset: 0x3B8
	internal static string 丒下丙丐丝丌丏丛丌; //Field offset: 0x3C0
	internal static 丗丘丏专丆丛丙丙丅 丂丏丂丛丆丛不丛不; //Field offset: 0x3C8
	internal static 丗丘丏专丆丛丙丙丅 与丅上且三与丅东丐; //Field offset: 0x3D0
	internal static Action 丟上丕与万七一丈丛; //Field offset: 0x3D8
	internal static Action 东丄与丐七丛丙丑东; //Field offset: 0x3E0
	internal static Action<String> 三丕万下三丑七丙与; //Field offset: 0x3E8
	internal static Action 不世上一丑丅不丝丂; //Field offset: 0x3F0
	internal static Action 丐丁业丆丈丛丏丕三; //Field offset: 0x3F8
	internal static Action<Boolean> 专丞且丆三丘东七丞; //Field offset: 0x400
	internal static Action 与丕七一丛丙丛一与; //Field offset: 0x408
	internal static Action 丈丐丅一七丌丕万与; //Field offset: 0x410
	internal static Action<丆与丘万丌丒丒丌丁> 业东丌专一丏世丈丁; //Field offset: 0x418
	internal static Action<丆与丘万丌丒丒丌丁> 丅丘丂丐丈上七三丙; //Field offset: 0x420
	internal static Action<String> 一丒与丅丌世丌丄世; //Field offset: 0x428
	internal static Action<丆与丘万丌丒丒丌丁> 丒丆业丏丈丘丅丐丟; //Field offset: 0x430
	internal static Action<Object[]> 丝不下七七丂丞丗世; //Field offset: 0x438
	internal static Action<Hashtable> 丅丘丑丙丐丌七丄且; //Field offset: 0x440
	internal static Action 丌丒丟业且丈下丕丝; //Field offset: 0x448
	internal static Action 且万丗世丗七专与且; //Field offset: 0x450
	private static GameConnect 丑丝丈下下下丁丗丒; //Field offset: 0x458
	internal static int 一丅且业丂下专丅丘; //Field offset: 0x460
	internal static string 丆丈上下三丗丕下业; //Field offset: 0x468
	private static readonly Version 丛丛丆三丘丐丒丒丒; //Field offset: 0x470
	internal static int 丈业丐丛不丙且丙丒; //Field offset: 0x478
	private static bool 丌丒与丆丑丕万丒丁; //Field offset: 0x47C
	private static 丁丕三丟业丟七专不 丄丘上丙丈且丘专丁; //Field offset: 0x480
	internal static bool 丗丛丘丏丐一丒丏七; //Field offset: 0x488
	internal static bool 丕丄丙上与丙东与丛; //Field offset: 0x489
	private bool 世丌丟万东丄丗丐丗; //Field offset: 0x30
	private bool 丁丟丌丈丟丏丂专一; //Field offset: 0x31
	private int 一丞七东三世丅不丒; //Field offset: 0x34
	private SceneInfo 丌丟丘丛万丗丈丝丑; //Field offset: 0x38
	private 丂丐丒专丗不丛不不 丄丅且与丈丆丕丌丗; //Field offset: 0x40
	private bool 丄丏一下丞丄丏专东; //Field offset: 0x48
	private String[] 丏丛业与且丙丞丏专; //Field offset: 0x50
	private bool 丐万下丅三丛丞丞丐; //Field offset: 0x58
	private bool 丆丄万丑丁丐丕丂丂; //Field offset: 0x59
	private bool 丙与上丐丂万丕丁不; //Field offset: 0x5A
	private string 万上丛丌丛世丅丏丐; //Field offset: 0x60
	private Int32[] 丄下且丄丙丈与万丂; //Field offset: 0x68
	private Coroutine 丂下丒丘丝丌丛丝丒; //Field offset: 0x70

	internal static event EventHandler 丑东丕一丏丌东万东
	{
		[CompilerGenerated]
		internal add { } //Length: 242
		[CompilerGenerated]
		internal remove { } //Length: 242
	}

	internal static bool 一丄丛不丄与与丁丛
	{
		internal get { } //Length: 398
	}

	internal static bool 一丆下业丕丄三上不
	{
		internal get { } //Length: 128
	}

	internal static bool 一丌丅专七丟一下丑
	{
		internal get { } //Length: 128
	}

	internal static bool 一丌丐丛丄丐丑丙上
	{
		internal get { } //Length: 176
	}

	internal static bool 丁丈丙一下下且丒与
	{
		internal get { } //Length: 471
	}

	internal static bool 丁上一上丙丝丛上与
	{
		internal get { } //Length: 171
	}

	internal static bool 丁丗丅丆丗东专丙七
	{
		internal get { } //Length: 48
	}

	internal static IDictionary<Int32, String> 丂丅七丅丌专丟丌丏
	{
		internal get { } //Length: 151
	}

	internal static bool 丂世丂下一丕丟丟不
	{
		internal get { } //Length: 118
	}

	internal static bool 丂丛丄丕且丙丘丕世
	{
		internal get { } //Length: 225
	}

	internal static bool 七丆不一业与丝丑丕
	{
		internal get { } //Length: 128
	}

	internal static bool 七丟万丄丞丒世丄丛
	{
		internal get { } //Length: 176
	}

	internal static 三丏丌丄丕业与丈丆 丄丐东丛与世丏丌丅
	{
		internal get { } //Length: 78
		internal set { } //Length: 83
	}

	internal static bool 丅与万上不上丌丒丏
	{
		internal get { } //Length: 128
	}

	internal static bool 丅世丌丝上丘丙丕丕
	{
		internal get { } //Length: 109
	}

	internal static bool 丆与与东一且丈丟万
	{
		internal get { } //Length: 128
	}

	internal static bool 丆丞丌专东一三且丛
	{
		internal get { } //Length: 118
	}

	internal static bool 万东一丗一丝且丄丞
	{
		internal get { } //Length: 128
	}

	internal static bool 丈东与专一丆丅丆丁
	{
		internal get { } //Length: 176
	}

	internal static bool 三丌与下不丅丏与丛
	{
		internal get { } //Length: 1802
	}

	internal static bool 三与丐一丗丂万丂且
	{
		internal get { } //Length: 250
	}

	internal static bool 下一丂丆不丟与丌世
	{
		internal get { } //Length: 128
	}

	internal static GameConnect 下万丝丛业丁一丕丁
	{
		internal get { } //Length: 533
	}

	private static bool 不丅丈丐不业丝丆且
	{
		private get { } //Length: 325
	}

	internal static bool 与上丏丑丆与丙三不
	{
		internal get { } //Length: 128
	}

	internal static 业与东丞七丛万且丝 与下丝专丒上丅业丙
	{
		internal get { } //Length: 78
		internal set { } //Length: 71
	}

	internal static bool 与与世丂七丗丘世万
	{
		internal get { } //Length: 305
	}

	internal static bool 与丑东丑丙丛丝丁丑
	{
		internal get { } //Length: 223
	}

	internal static bool 丐丈丂专丆丙丘丞丒
	{
		internal get { } //Length: 176
	}

	internal static bool 丐丕丞丒丅世丅丂丛
	{
		internal get { } //Length: 128
	}

	internal static bool 丐世丒丟丙且不不且
	{
		internal get { } //Length: 176
	}

	internal static bool 丐丙东丟丝丄三丙不
	{
		internal get { } //Length: 128
	}

	internal static bool 丑丂丌七不丄丏丞丕
	{
		internal get { } //Length: 128
	}

	internal static bool 丑下专丒世丆丟丏丏
	{
		internal get { } //Length: 176
	}

	internal static bool 丑丗业一下丆丏丏丙
	{
		internal get { } //Length: 128
	}

	internal static bool 丒丄丄丝七与一丗丝
	{
		internal get { } //Length: 230
	}

	internal static bool 专丅丈业下丈丅七丕
	{
		internal get { } //Length: 128
	}

	internal static bool 专万丘世丁丁丞丞与
	{
		internal get { } //Length: 128
	}

	internal static bool 专且丞丕丂丛不丏丘
	{
		internal get { } //Length: 176
	}

	internal static bool 丗丐丒丟丏世丟三专
	{
		internal get { } //Length: 225
	}

	internal static 丁不丘丏不丘专一丑 丗世丛与丟丌丑与不
	{
		internal get { } //Length: 78
		internal set { } //Length: 83
	}

	internal static bool 丗丘下丘丘丗丆与上
	{
		internal get { } //Length: 128
	}

	internal static int 且业丕不与丒不业三
	{
		internal get { } //Length: 85
		internal set { } //Length: 148
	}

	internal static bool 丕一丟丄丛丁丌丈三
	{
		internal get { } //Length: 128
	}

	internal static bool 丕丕丅丑东世丘业丝
	{
		internal get { } //Length: 128
	}

	internal static bool 世丁不一与业丑丑丁
	{
		internal get { } //Length: 176
		internal set { } //Length: 128
	}

	internal static bool 丘七丒专丗三丛丙丝
	{
		internal get { } //Length: 1257
	}

	internal static bool 丘丌丂下七丐丆丗丕
	{
		internal get { } //Length: 128
	}

	private static bool 丘丑专业丄丟世世丗
	{
		private get { } //Length: 3
	}

	internal static bool 丘丑丟丑万丕丂专丄
	{
		internal get { } //Length: 131
	}

	internal static bool 丘丕丄万万丄丕丅丕
	{
		internal get { } //Length: 128
	}

	internal static bool 丙与丐丞一下丂世丐
	{
		internal get { } //Length: 128
	}

	internal static bool 丙丕下且丌丌不业丟
	{
		internal get { } //Length: 176
	}

	internal static bool 业万三丅丐丂丏丘不
	{
		internal get { } //Length: 176
	}

	internal static bool 业丈丕丌丕七丁不丌
	{
		internal get { } //Length: 128
	}

	internal static bool 业丙下一且丘丒丗丌
	{
		internal get { } //Length: 128
	}

	internal static bool 丛丁丆丈丑丄不丝丂
	{
		internal get { } //Length: 128
	}

	internal static bool 丛丅丂三丕丘丛上丝
	{
		internal get { } //Length: 496
	}

	internal static bool 丛世丑东丞一丟且丐
	{
		internal get { } //Length: 176
	}

	internal static bool 东万下丄业丘丂不丆
	{
		internal get { } //Length: 128
	}

	internal static bool 东丟丒丁丝三世一一
	{
		internal get { } //Length: 128
	}

	internal static bool 丝且丂丛丞丙丗不丒
	{
		internal get { } //Length: 128
	}

	internal static bool 丝业丝丅丘丆丑丞丅
	{
		internal get { } //Length: 128
	}

	internal static bool 丞丗丕上丕丐世丞丐
	{
		internal get { } //Length: 564
	}

	internal static bool 丞丘丏万且与东丏专
	{
		internal get { } //Length: 176
	}

	private static GameConnect() { }

	internal GameConnect() { }

	private void Awake() { }

	public void JoinToRandomRoom(业与东丞七丛万且丝 丝丁业丂与丏丅丙丝, SceneInfo 与丙丄丄万专丈丄丅, String[] 丐丂丄丌丟丌专丗丈 = null, bool 丆丅世世丅上丘下下 = false, 丂丐丒专丗不丛不不 丟丙丗三丝业上丕丏 = null, bool 丒丐丏丙与丞丗丗丞 = false) { }

	public void JoinToRandomSiegeRoom(string 丕丘丕丌世丄丄三丙, String[] 丐丂丄丌丟丌专丗丈 = null, bool 丆丅世世丅上丘下下 = false) { }

	private void OnConnectedToMaster() { }

	private void OnConnectedToPhoton() { }

	private void OnConnectionFail(DisconnectCause 下丕丕下丕丌丑丂丝) { }

	private void OnCreatedRoom() { }

	private void OnCustomAuthenticationFailed(string 丅不丁丝丆丞三丄丂) { }

	private void OnCustomAuthenticationResponse(Dictionary<String, Object> 丛丗一七下业上丄丞) { }

	private void OnDestroy() { }

	private void OnDisconnectedFromPhoton() { }

	private void OnFailedToConnectToPhoton(DisconnectCause 下丕丕下丕丌丑丂丝) { }

	private void OnJoinedLobby() { }

	private void OnJoinedRoom() { }

	private void OnLeftRoom() { }

	public void OnMasterClientSwitched(丆与丘万丌丒丒丌丁 丝丆丈丌丟丄丑下丌) { }

	private void OnPhotonCreateRoomFailed(Object[] 丆丗丂丈丝丗丟丕且) { }

	private void OnPhotonCustomRoomPropertiesChanged(Hashtable 世上丅且且一世丄上) { }

	private void OnPhotonJoinRoomFailed(Object[] 丆丗丂丈丝丗丟丕且) { }

	public void OnPhotonPlayerConnected(丆与丘万丌丒丒丌丁 丝丆丈丌丟丄丑下丌) { }

	public void OnPhotonPlayerDisconnected(丆与丘万丌丒丒丌丁 丝丆丈丌丟丄丑下丌) { }

	public void OnPhotonPlayerPropertiesChanged(Object[] 万业东上丆丛不三丙) { }

	private void OnPhotonRandomJoinFailed(Object[] 丆丗丂丈丝丗丟丕且) { }

	private void OnReceivedRoomListUpdate() { }

	public void SetGameConnectProperty(string 丝丌七丘丛东丏世丕) { }

	internal static void 丁丏丞丏丁丞丏丈丅(丁不丘丏不丘专一丑 丞丟丟上七丗不下丐) { }

	internal static bool 丁丘七与万与世丂下() { }

	internal static bool 丁丟丙下丂丞与丛东() { }

	private static string 丂丗与世专七丙丕专() { }

	internal static IDictionary<Int32, String> 丂东三丂丄丂丙世丞() { }

	private static bool 七丄七与丘丝上丙丞() { }

	private static int 七下专丞丁世专且丝(int 东丂三丑不东一丛丙) { }

	internal static void 七丌业丟七丁丘丂丛(int 丞丟丟上七丗不下丐) { }

	internal static void 七世丟与丕丐丏一专(string 丛丙丐下三三三丝丗, bool 下丗丗丒丘世丘丛丞, bool 丝丒丑丒与三且丗丟, int 下丄丏丑丒丗世丕万, Hashtable 三专下丆丏丛万丛丒, String[] 丗丒世丂丟丞丑丕丝, bool 丏丅丂世且东下东与, 丅业世丘丘丁丈丟丆 一下丟丝丂下上丐丞, bool 丘世丌丞丒丅丌丁丕 = true, String[] 丐丂丄丌丟丌专丗丈 = null, bool 三七三下下丂丆专上 = false) { }

	internal static bool 七丘丑丆下丟丂丞丑() { }

	internal static bool 丄万一丝丝丈丛丒丁() { }

	internal static int 丄三丏且丅丁丕不丛() { }

	internal static bool 丄与业丝丑丌丌丈专(bool 丘七丙七丕下丈七万, bool 万上丙专丈世丙上三) { }

	internal static bool 丄丒丛上丐丛与上丄() { }

	internal static bool 丄东丙专且丐且丁丝() { }

	internal static bool 丆七丗丝一丒世下丛() { }

	internal static bool 丆业丝业丙丏丁丂丐(业与东丞七丛万且丝 丝丁业丂与丏丅丙丝) { }

	internal static 丁不丘丏不丘专一丑 丆东丒世世与丑丅丌() { }

	internal static bool 万丄东七丛丁丑丟丝() { }

	internal static bool 万上丝不不丄下丗业() { }

	internal static bool 万丐与丛下丌三东三(bool 万上丙专丈世丙上三, 丂丐丒专丗不丛不不 丟丙丗三丝业上丕丏, bool 丒丐丏丙与丞丗丗丞) { }

	internal static bool 万丐与丛下丌三东三(int 丝下丙丁丒下丛下丁, bool 万上丙专丈世丙上三, 丂丐丒专丗不丛不不 丟丙丗三丝业上丕丏, bool 丒丐丏丙与丞丗丗丞, bool 万丏丘上下丑丆下丅 = false) { }

	internal static void 万专丟丏与世东丗丒(三丏丌丄丕业与丈丆 丞丟丟上七丗不下丐) { }

	internal static bool 万丘丞万且丛丏丗丘() { }

	internal static bool 万丞万丙丌一丝丗丌() { }

	private static void 丈丂丗丙丆丘万下三() { }

	internal static bool 丈丅一万一丟丙七丈() { }

	internal static bool 丈丑丌丘三专与丙三() { }

	internal static bool 丈丘一丏丂丏丁丂丙() { }

	internal static void 丈丛丑丅丟丄丒丟丛(业与东丞七丛万且丝 万丝业丞东丝丑丝业) { }

	internal static bool 丈丛世七丞丄丌丆丗() { }

	internal static bool 三丂丕不丐丝丁丝丂() { }

	internal static bool 三丌丈业且世丏三且() { }

	private static bool 三丐且丕上丈丙丞丕() { }

	internal static 且丕丝不丐七一一丂 三丑下丂丝专丕丑丝(ModificatorType 专万丁丌且丌万丟丘) { }

	private static string 三丒东丞丛业不下上(Int32[] 丞丄东与丈丅丝三丝, 业与东丞七丛万且丝 与下丝专丒上丅业丙, int 丘丝业丂丈且丕万丅, bool 丆丅世世丅上丘下下 = false, 丂丐丒专丗不丛不不 丟丙丗三丝业上丕丏 = null, int 丄七世丗丞世丏专世 = 0) { }

	internal static bool 上丂七丌与世七丑丂(业与东丞七丛万且丝 丝丁业丂与丏丅丙丝) { }

	internal static void 上东下丁丆丏丅丄丟() { }

	[CompilerGenerated]
	internal static void 下下三丏世丑与丛与(EventHandler 丞丟丟上七丗不下丐) { }

	internal static bool 下丌丄丕东丅丄丈七() { }

	internal static bool 下丙丑七丏三且丌丐() { }

	internal static bool 丌丕丌业万丄丅一世() { }

	internal static bool 丌丕丗万丌丗一丐丝() { }

	internal static bool 不三三与一丌专丟丁() { }

	internal static int 不丌丒业专不世一丆() { }

	internal static 业与东丞七丛万且丝 不丕丁丄丐一丕丂世() { }

	internal static bool 不丝三且丆丛下不丏() { }

	internal static bool 不丝专世专丞业丌一() { }

	internal static void 与七丑丒丙丌丌世丈() { }

	private static SceneInfo 与丐东丒丄东丞丁丏(业与东丞七丛万且丝 丝丁业丂与丏丅丙丝, 丂丐丒专丗不丛不不 丟丙丗三丝业上丕丏) { }

	internal void 与丑丗丙丐丛世丏万() { }

	internal static bool 与丒丟丞丐且七丞丌() { }

	internal static bool 与丛专一与丞丏丒丌() { }

	internal static int 与东丕专不上丟丝万() { }

	internal static bool 丏丗不丙丟专丑丒一() { }

	internal static bool 丏世世丄丞丗丄丕丒() { }

	internal static bool 丏丘且业上丅丒丟丏(业与东丞七丛万且丝 与下丝专丒上丅业丙, ref List<SceneInfo>& 丄丗丈万丆丅丅丏不, bool 丒丘丂七丌丘丆上上 = false) { }

	internal static bool 丐丘丑专丒不丅丟上() { }

	internal static int 丐丞丟丈丕丛丑专丐(业与东丞七丛万且丝 丝丁业丂与丏丅丙丝, int 东丂三丑不东一丛丙 = -1) { }

	internal static bool 丑业丕丂丘丗上丘丆() { }

	internal static GameConnect 丑丝丗三丁丆上一上() { }

	internal static bool 丑丝世七七丈丂与世(int 丝下丙丁丒下丛下丁) { }

	internal static bool 丒丈丏丙丄七一丏丞() { }

	private static void 丒下丒下上丙专丙七(Int32[] 丞丄东与丈丅丝三丝, 业与东丞七丛万且丝 与下丝专丒上丅业丙, int 丘丝业丂丈且丕万丅, bool 丂与与丞不且三上丘 = true, String[] 丐丂丄丌丟丌专丗丈 = null, bool 丆丅世世丅上丘下下 = false, 丂丐丒专丗不丛不不 丟丙丗三丝业上丕丏 = null, bool 丒丐丏丙与丞丗丗丞 = false) { }

	internal static void 丒且与丈七丞且上丁(bool 丞丟丟上七丗不下丐) { }

	internal static bool 丒东丞世七丐万万丘() { }

	internal static bool 丒丟业七东丟丗丑专() { }

	[IteratorStateMachine(typeof(丆业丝丟丏丌丟丏丘))]
	private IEnumerator 丒丟丛丕丁丏丞丑万(SceneInfo 丝丂丌丆丟七七丈三) { }

	internal static bool 专丗上丞不丒上丘且() { }

	private void 专且丈丏三丌丘下万() { }

	internal static bool 丗丂丒且三一丒上一() { }

	internal static bool 丗丆不丆丅丂丂丅丒(业与东丞七丛万且丝 丝丁业丂与丏丅丙丝, SceneInfo 与丙丄丄万专丈丄丅 = null) { }

	internal static bool 丗丆不丆丅丂丂丅丒(业与东丞七丛万且丝 丝丁业丂与丏丅丙丝, int 上丑不下丒三丁丐丂 = -1) { }

	internal static bool 丗丈丏丒丞丏丒业丌() { }

	internal static bool 丗三丛丕世丆丝丟丆() { }

	internal static SceneInfo 丗且丑万业丗万世丝(业与东丞七丛万且丝 丝丁业丂与丏丅丙丝) { }

	internal static bool 丗丞丑与丄丂丈专上() { }

	internal static bool 丗丞丑与丄丂丈专上(业与东丞七丛万且丝 丝丁业丂与丏丅丙丝) { }

	internal static bool 且丄三丌万万三丛下() { }

	internal static bool 且丅世丞丟与丅丏业() { }

	internal static bool 且丐一丛与丑丑与下() { }

	internal static int 且丟万且专丗下丝丙() { }

	internal static bool 丕丁丟业与丝丙丒丟() { }

	internal static bool 丕下丆丂万丂与七丝() { }

	internal static bool 丕下丛下丏丘丘世与() { }

	internal static void 丕与丗与丏丙丝丈丄(string 丛丙丐下三三三丝丗, int 丄丂丕丘东东丟丛丕, int 且丌丝丄万且丂万且, int 丅丅丗且专丏三丑丘, 丅业世丘丘丁丈丟丆 一下丟丝丂下上丐丞, 业与东丞七丛万且丝 与下丝专丒上丅业丙, bool 丏丅丂世且东下东与 = false, bool 丑丏丝业丈丂一丙上 = true, String[] 丐丂丄丌丟丌专丗丈 = null, 丂丐丒专丗不丛不不 丟丙丗三丝业上丕丏 = null, int 东丗丝丛七东丑七丌 = 0, int 丟丏丛东丘丘业与不 = 1, string 丄不业丏万丅丒丌丏 = "", string 三一丌万丙丞丒丟丈 = "") { }

	internal static void 丕与丗与丏丙丝丈丄(string 丛丙丐下三三三丝丗, int 且丌丝丄万且丂万且, 业与东丞七丛万且丝 与下丝专丒上丅业丙, bool 丏丅丂世且东下东与 = false, bool 丑丏丝业丈丂一丙上 = true, int 东丗丝丛七东丑七丌 = 0, 丂丐丒专丗不丛不不 丟丙丗三丝业上丕丏 = null, String[] 丐丂丄丌丟丌专丗丈 = null, int 丟丏丛东丘丘业与不 = 1, string 丄不业丏万丅丒丌丏 = "", string 三一丌万丙丞丒丟丈 = "") { }

	internal static void 丕丒不丞丘丞丟一丄(业与东丞七丛万且丝 丞丟丟上七丗不下丐) { }

	internal static bool 丕丗丅丗丂丛世丅下(float 七丅丘丁下上丗上三, bool 丛丅丈丛专业丅丝丝) { }

	internal static bool 丕世专专万万专东丛() { }

	internal static 三丏丌丄丕业与丈丆 世丈丟丝丂不七丂丕() { }

	internal static bool 世三丐丒丛丗丆丗三() { }

	internal static int 世下丘万丂丌丝东世(业与东丞七丛万且丝 丝丁业丂与丏丅丙丝, bool 丌丏丁丌丛不万丁且 = false) { }

	internal static bool 世丛且专丗三丈丂丂() { }

	internal static bool 丘与丕丁东专万一世() { }

	internal static bool 丘丘丘丑七丅丁下丈(业与东丞七丛万且丝 丝丁业丂与丏丅丙丝) { }

	internal static int 丘丞万丆丘丁世丛丆(int 东丂三丑不东一丛丙 = -1, bool 丁上一上丙丝丛上与 = false) { }

	internal static bool 丘丞世丈丒上万万丝() { }

	private static int 丙丌丕万丝丝业七不(int 东丂三丑不东一丛丙) { }

	internal static bool 丙丒丞下丝丈丞下万() { }

	internal static int 丙东丈丛丌丞丞且丐(业与东丞七丛万且丝 丝丁业丂与丏丅丙丝) { }

	internal static SceneInfo[] 丙丝丝丒万业丄丆丆(业与东丞七丛万且丝 与下丝专丒上丅业丙) { }

	[CompilerGenerated]
	internal static void 业七丁且丙丒不专且(EventHandler 丞丟丟上七丗不下丐) { }

	internal static bool 业丘专与三与东丑丁() { }

	internal static bool 业丛丐万丅下万七与() { }

	private static string 丛丙丑丁三丆丑三三(Int32[] 三一丘丅万下丗七且) { }

	internal static int 丛丛不丂丅丗三业上(int 丈东丙上丐丏丈丞丒) { }

	internal static bool 东七一专专丄下丑丗() { }

	internal static bool 东专不丝丝上一丐且() { }

	internal static bool 东东丘与丙三丅丒不() { }

	private static string 丝丂一东业丂丞丈丌(bool 丘七丙七丕下丈七万) { }

	private static string 丝丈丂丌丞丘业世世(专丟丝且丅东丈一丂 丝丆丒丝丁丕七三专) { }

	internal static bool 丝不丑七万丑东不丙() { }

	internal static void 丝丏专丁丄七万下丙(int 丄丂丕丘东东丟丛丕, string 丛丙丐下三三三丝丗 = "", bool 丏丅丂世且东下东与 = false) { }

	internal static bool 丝世丟丂丐丏丞三丁() { }

	internal static bool 丝东丛丆丙丄丄丕丌() { }

	internal static bool 丝丟七与丙且东专世() { }

	internal static Int32[] 丝丟且不丈丂丝丐世(业与东丞七丛万且丝 与下丝专丒上丅业丙) { }

	internal static void 丞三丝丆七不下专丛(SceneInfo 与丙丄丄万专丈丄丅 = null, 丂丐丒专丗不丛不不 丟丙丗三丝业上丕丏 = null) { }

	private static int 丞丏丌东与丏丙专丑(专丟丝且丅东丈一丂 丝丆丒丝丁丕七三专) { }

	internal static bool 丞丐丐丙丈丗丗丘世() { }

	internal static SceneInfo 丞丑丝丌丑七专丒专(业与东丞七丛万且丝 丝丁业丂与丏丅丙丝) { }

	private static void 丟丁七丞且七七七丏(string 丕丘丕丌世丄丄三丙, bool 丒一丏丌一专丐丅上, bool 东且不丁丟上丐不专, String[] 丐丂丄丌丟丌专丗丈 = null, bool 丆丅世世丅上丘下下 = false) { }

	internal static bool 丟上丈丄丟丌丝丐丆() { }

	internal static void 丟丗下丘丏丄七丝丆(Dictionary<业与东丞七丛万且丝, 不丕丏丞世七东丁丘[]> 丕丄丗丞与丘万一万) { }

	internal bool 丟丗丞万丝丗且丏丆() { }

	internal static bool 丟丕上丟专丆丝不下(业与东丞七丛万且丝 丝丁业丂与丏丅丙丝) { }

}
