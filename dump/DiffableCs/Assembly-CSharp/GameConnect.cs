//Type is in global namespace

internal class GameConnect : VTableHolder
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<丒下一世丗丕与丅万, Int32> <>9__200_0; //Field offset: 0x8
		public static Func<SceneInfo, Int32> <>9__276_0; //Field offset: 0x10
		public static Func<SceneInfo, Int32> <>9__276_1; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal int 丈丄东一专丟丘丗丏(丒下一世丗丕与丅万 m) { }

		internal void 丐下下上丙下万丐丑(与丁东一丛丕不丄丞 _) { }

		internal int 丑三不三丞三丐与丂(SceneInfo si) { }

		internal int 丙丈丆且七丅专丌丂(SceneInfo si) { }

	}

	[CompilerGenerated]
	private sealed class 丄业丁丆丑且且丂丐 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public SceneInfo scInfo; //Field offset: 0x20
		public GameConnect <>4__this; //Field offset: 0x28
		private 丝丁丐世上丟下丁丙 <monitor>5__2; //Field offset: 0x30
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
		public 丄业丁丆丑且且丂丐(int <>1__state) { }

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

	private enum 丈业丌丒一七丌与丒 : int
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

	internal enum 不丒专与丛丆三一下 : int
	{
		Old = 1,
		Rating = 2,
		Buff = 3,
	}

	public enum 丑且丝丄丘丆世丒与 : int
	{
		other = 0,
		user_choice = 1,
		random = 2,
		random_forced = 3,
	}

	internal sealed class 业丝丝丘丂不丑东丅 : MulticastDelegate
	{

		public 业丝丝丘丂不丑东丅(object 万东丕丁不丆丟丌一, IntPtr 丆不丕丝丆丏丄上丟) { }

		public override IAsyncResult BeginInvoke(int 丟一且丗丂丙丝东丂, AsyncCallback 东七下丆且丗东丏丞, object 万东丕丁不丆丟丌一) { }

		public override void EndInvoke(IAsyncResult 丛丁丐丈不下丑丈丈) { }

		public override void Invoke(int 丟一且丗丂丙丝东丂) { }

	}

	internal enum 东三三上业不七丅丌 : int
	{
		ios = 1,
		realios = 2,
		custom = 3,
	}

	public struct 东丒丈丏上上丈业丙
	{
		private static readonly 东丒丈丏上上丈业丙 上丁上与丈上东丞丆; //Field offset: 0x0
		internal bool 丏丏丅丙上丝丆与丐; //Field offset: 0x0
		internal string 与一丐丗丟业七业且; //Field offset: 0x8
		internal string 专丝不丈世丏丅丏丅; //Field offset: 0x10

		internal static 东丒丈丏上上丈业丙 七丈世万丑专丏丕丛
		{
			internal get { } //Length: 100
		}

		private static 东丒丈丏上上丈业丙() { }

		internal 东丒丈丏上上丈业丙(string 专丝丆丁丈不丁丝三) { }

		internal static 东丒丈丏上上丈业丙 丝东丕丙丗丟东丝丛() { }

	}

	public enum 丟丂丑与丞一万丗丄 : int
	{
		connect_scene = 0,
		quick_match = 1,
	}

	[CompilerGenerated]
	private sealed class 丟丙七业上不丕三万
	{
		public 与丁东一丛丕不丄丞 mode; //Field offset: 0x10

		public 丟丙七业上不丕三万() { }

		internal bool 丘丏东不丁下三七丕(SceneInfo map) { }

	}

	internal static 与丁东一丛丕不丄丞[] 丛丄丄丐专丐丝世丝; //Field offset: 0x0
	internal const string 丘丟七丈七丙丐丄东; //Field offset: 0x0
	internal const string 东丑丝丈万丌万三万; //Field offset: 0x0
	internal const string 上丑丈丗丂丅与丙上; //Field offset: 0x0
	internal const string 丅丑不丌三丑不丒业; //Field offset: 0x0
	internal const string 丗下东业丈丗七业业; //Field offset: 0x0
	internal const string 丝丁上丙丝丁丝丌丒; //Field offset: 0x0
	internal const string 丒丕下丝丌丂万丟丅; //Field offset: 0x0
	private const float 丒丄丏东丏七丝三丗; //Field offset: 0x0
	private const float 丄一不丕丛专丁一丆; //Field offset: 0x0
	internal const string 丐且丐丏丐下丐一一; //Field offset: 0x0
	internal const string 丈上丈丕七丌丌世丄; //Field offset: 0x0
	internal const string 丄专丑丞丁丛丙丆丞; //Field offset: 0x0
	internal const int 丟丑丌下丄丒丈且丈; //Field offset: 0x0
	internal static 与丁东一丛丕不丄丞[] 丟丅丅业丒且东丕丘; //Field offset: 0x8
	[CompilerGenerated]
	private static EventHandler 丝下七专与丒上丈与; //Field offset: 0x10
	internal static readonly String[] 丗丑万丂丂丞下丗丟; //Field offset: 0x18
	internal static 丑且丝丄丘丆世丒与 丑下丄丁不丘丒七丈; //Field offset: 0x20
	internal static 丟丂丑与丞一万丗丄 丛三专一下丟丏丛丕; //Field offset: 0x24
	private static readonly IDictionary<Int32, String> 丄不不丒丑一丏丐丅; //Field offset: 0x28
	private static readonly IDictionary<Int32, String> 丙七世三丒不丅丌东; //Field offset: 0x30
	internal static readonly IDictionary<Int32, String> 丛业丝丕丂东丐七丆; //Field offset: 0x38
	internal static readonly IDictionary<Int32, String> 丌丕丘七丕下丑丏丞; //Field offset: 0x40
	private static 与丁东一丛丕不丄丞 丝丛丞丗丁丞丕与东; //Field offset: 0x48
	public static Action<与丁东一丛丕不丄丞> OnGameModeChanged; //Field offset: 0x50
	internal static bool 丈丗三业丄丂丗专丄; //Field offset: 0x58
	internal static List<三丞丙丒丐丐丛世一> 丐丕一丗上丛丈丄东; //Field offset: 0x60
	internal static bool 一丁一丂丄丂与七丕; //Field offset: 0x68
	internal static bool 丂丄且丅世与七丙丒; //Field offset: 0x69
	internal static bool 丆专丅丁丞丐丝上业; //Field offset: 0x6A
	internal static 丙东三丙丁七丂专丏 万丕丘与丂丑丐丞世; //Field offset: 0x6C
	internal static bool 与丅七丙上三丕丑丌; //Field offset: 0x70
	internal static 世不上丒丈丅三丄丛 与丙上丈丝丟丁丌与; //Field offset: 0x78
	internal static readonly string 丐丅业丟三丙不丅不; //Field offset: 0x80
	internal static 东三三上业不七丅丌 下三与一丞业业丞且; //Field offset: 0x88
	internal static int 丆丕丟下一东丄世丑; //Field offset: 0x8C
	internal static string 丛丕丙一不丏丅万丝; //Field offset: 0x90
	internal static readonly string 且丈七三丗东丌丏丕; //Field offset: 0x98
	internal static readonly string 丄不丒丂一丐一丆丗; //Field offset: 0xA0
	internal static readonly string 业丒丑七丅三丟丄丛; //Field offset: 0xA8
	internal static readonly string 丒丛下丂丑丕专丝丟; //Field offset: 0xB0
	internal static readonly string 丝三七与一丁业丂丈; //Field offset: 0xB8
	internal static readonly string 且丌三丏且一丒丌专; //Field offset: 0xC0
	internal static readonly string 丗且专与丅丄专丒下; //Field offset: 0xC8
	internal static readonly string 万下七丞丕世丕丄丈; //Field offset: 0xD0
	internal static readonly string 丒上与万下丐丘丂丙; //Field offset: 0xD8
	internal static readonly string 丙丐七丌丝丛上万丁; //Field offset: 0xE0
	internal static readonly string 丆丑丑专丌丗东丌专; //Field offset: 0xE8
	internal static readonly string 东东丁一丑世丛东丑; //Field offset: 0xF0
	internal static readonly string 七丒丐业与丑丈上丅; //Field offset: 0xF8
	internal static readonly string 丌丂丄丁丁万丗专上; //Field offset: 0x100
	internal static readonly string 丘丈丌丈丒万丝专东; //Field offset: 0x108
	internal static readonly string 丄丒丞不不丆丄丞业; //Field offset: 0x110
	internal static readonly string 且不丘丝丂七丙丙丛; //Field offset: 0x118
	internal static string 丝丝丏丕丅丐三丄丅; //Field offset: 0x120
	internal static readonly string 不东与丛世丕丗丒丏; //Field offset: 0x128
	internal static readonly string 丗且丄不七丄丂丗下; //Field offset: 0x130
	internal static readonly string 丐七下丈丑丈丌丄丙; //Field offset: 0x138
	internal static double 一不丄七下丕三丌业; //Field offset: 0x140
	internal static readonly string 丏万丑万丕丄丂丆丐; //Field offset: 0x148
	internal static readonly string 丂丄丛丐世丗丆丐丒; //Field offset: 0x150
	internal static readonly string 丂丞丕不丄三不下丄; //Field offset: 0x158
	internal static readonly string 丒七七丆丗丐丛万丝; //Field offset: 0x160
	internal static readonly string 丌不丂丁丗丝丛东与; //Field offset: 0x168
	internal static readonly string 业三下东世与丝东且; //Field offset: 0x170
	internal static readonly string 丝丄丏丈丗丁丑三下; //Field offset: 0x178
	internal static readonly string 万丕丂东丞丐丆丆下; //Field offset: 0x180
	internal static readonly string 丌七下一丈下业丏三; //Field offset: 0x188
	internal static readonly string 丄丑丗丗世丐三丟丆; //Field offset: 0x190
	internal static readonly string 丂万下丝丕丗丘丘上; //Field offset: 0x198
	internal static readonly string 丞丈丐万丐三三丕丝; //Field offset: 0x1A0
	internal static readonly string 丘下丂万丛丒丐丏丘; //Field offset: 0x1A8
	internal static readonly string 丏且丌丏万丌下丕专; //Field offset: 0x1B0
	internal static readonly string 丛与丒丁丝丂上七丕; //Field offset: 0x1B8
	internal static readonly string 一丌丙丈万万丝世与; //Field offset: 0x1C0
	internal static readonly string 丗丂丕丒丌丁东丒东; //Field offset: 0x1C8
	internal static readonly string 丆且丙丕丟丞丒与丆; //Field offset: 0x1D0
	internal static readonly string 丑业且丒业不丒丌丈; //Field offset: 0x1D8
	internal static readonly string 丁丌丞丒七丘万丒丟; //Field offset: 0x1E0
	internal static readonly string 丅不丗上万不丞丕丙; //Field offset: 0x1E8
	internal static readonly string 下丟丞丑丕与万七丌; //Field offset: 0x1F0
	internal static readonly string 丙丆上一专世丂丕东; //Field offset: 0x1F8
	internal static readonly string 三七下丁丛七东丆丗; //Field offset: 0x200
	internal static readonly string 丞丆丗丌三丆丛丟专; //Field offset: 0x208
	internal static readonly string 丙下与丂东丞业丅丁; //Field offset: 0x210
	internal static readonly string 丆丐专下丙上丟上七; //Field offset: 0x218
	internal static readonly string 丁上丄丛丙万与丕丐; //Field offset: 0x220
	internal static readonly string 丈与丛且东丞丒丝且; //Field offset: 0x228
	internal static readonly string 一丏丞三与丘丘丙丟; //Field offset: 0x230
	internal static readonly string 世丅丙丑丐与丁丛不; //Field offset: 0x238
	internal static readonly string 专丄专不且不丌丕与; //Field offset: 0x240
	internal static readonly string 与下上丈丕且丆世丒; //Field offset: 0x248
	internal static readonly string 丈上七专下一丈丟丌; //Field offset: 0x250
	internal static readonly string 业丕丐丂且业世七下; //Field offset: 0x258
	internal static readonly string 三丂世丐七丆三三丁; //Field offset: 0x260
	internal static readonly string 万丑丁丅丁上丘丈丌; //Field offset: 0x268
	internal static readonly string 上丘丑且丂丟不丁万; //Field offset: 0x270
	internal static readonly string 万丏业丒不业丑丟丁; //Field offset: 0x278
	internal static readonly string 丐七与下丕丞丆丌丝; //Field offset: 0x280
	private static readonly string 上专丄丆丒丒丌且丑; //Field offset: 0x288
	internal static readonly string 丐丌专丆丈一万丁且; //Field offset: 0x290
	internal static readonly string 丕上业丄七丕三丙下; //Field offset: 0x298
	internal static readonly string 万丟下七丐三万丅丆; //Field offset: 0x2A0
	internal static readonly string 丒一丁上与与一丗丞; //Field offset: 0x2A8
	internal static readonly string 丕一丁与丆丘万业丈; //Field offset: 0x2B0
	internal static readonly string 世上东世丏丟专丅丆; //Field offset: 0x2B8
	internal static readonly string 上东下丏业丞丞丞与; //Field offset: 0x2C0
	internal static readonly string 丌丆丁业与一且丞丑; //Field offset: 0x2C8
	internal static readonly string 丘丕丝业下丑不业丄; //Field offset: 0x2D0
	internal static readonly string 下东七且下丕丞下且; //Field offset: 0x2D8
	internal static readonly string 三丈丟不丐丅丁丄丕; //Field offset: 0x2E0
	internal static readonly string 万专丈丒下丈且且上; //Field offset: 0x2E8
	internal static readonly string 丘七且东丆丂丞丒丛; //Field offset: 0x2F0
	internal static readonly string 下丆丗丕上东万与丑; //Field offset: 0x2F8
	internal static readonly string 三且丘丕丞丘七丂且; //Field offset: 0x300
	internal static readonly string 丒三三上丂下下丐上; //Field offset: 0x308
	internal static readonly string 丌丝丅丙丟东丕丟丄; //Field offset: 0x310
	internal static readonly string 丅丝丁丑丄丞丛丞东; //Field offset: 0x318
	internal static readonly string 丆上丛丛一丐七丂丟; //Field offset: 0x320
	internal static readonly string 丝丐丞丘丏与丁且专; //Field offset: 0x328
	internal static readonly string 丑七下万三与丗丝一; //Field offset: 0x330
	internal static readonly string 三丄丞世丄丞丐且丙; //Field offset: 0x338
	internal static readonly string 与丐丒业丝丌世丂丞; //Field offset: 0x340
	internal static readonly string 丕丆丘丆七丒丟与丄; //Field offset: 0x348
	internal static readonly string 东下丁丒且三世丗丞; //Field offset: 0x350
	internal static readonly string 丂三丘东丞万丈丘丁; //Field offset: 0x358
	internal static readonly string 不丌丙丐且丕东丅丁; //Field offset: 0x360
	internal static readonly string 丈且丌且丟丁下丐丅; //Field offset: 0x368
	internal static readonly string 丒丁丂丐与三丈丟丟; //Field offset: 0x370
	internal static readonly string 上丌丛丄丕下七丞丞; //Field offset: 0x378
	internal static readonly string 丟丕丂丟丆东丐与一; //Field offset: 0x380
	internal static string 且丘丘丆且丒东世七; //Field offset: 0x388
	internal static readonly string 丟丝与丗下业且丞三; //Field offset: 0x390
	internal static readonly string 万丅丕丞丁丈丐丕下; //Field offset: 0x398
	internal static readonly string 丝不丈丁专一与丙丕; //Field offset: 0x3A0
	internal static string 上且丑上丐丁丄专丏; //Field offset: 0x3A8
	internal static bool 与丏丘丂不丆丕七不; //Field offset: 0x3B0
	internal static string 世上不丞七业业丟一; //Field offset: 0x3B8
	internal static string 丘丙丝且丒业丛三世; //Field offset: 0x3C0
	internal static 业丝丝丘丂不丑东丅 丌丌丙丗三丞七丘不; //Field offset: 0x3C8
	internal static 业丝丝丘丂不丑东丅 丅万一丒丂丈一丒万; //Field offset: 0x3D0
	internal static Action 万七丙丂业丄丄丘万; //Field offset: 0x3D8
	internal static Action 丟丑丝三业三下丆东; //Field offset: 0x3E0
	internal static Action<String> 三专丘万上丈与与丞; //Field offset: 0x3E8
	internal static Action 世丌丈丁专与丝世丒; //Field offset: 0x3F0
	internal static Action 丈丈丈三且丝丞丂丐; //Field offset: 0x3F8
	internal static Action<Boolean> 一丛丞丁丅丂丘业丞; //Field offset: 0x400
	internal static Action 丗与一丐下丟专丞丑; //Field offset: 0x408
	internal static Action 世七丑丞三三三专丝; //Field offset: 0x410
	internal static Action<丐下丏丘三丙上三三> 丑丙业丞业不丟上上; //Field offset: 0x418
	internal static Action<丐下丏丘三丙上三三> 业丈专东丏丐丗丗丅; //Field offset: 0x420
	internal static Action<String> 丅三丄丐丆丘丌七丞; //Field offset: 0x428
	internal static Action<丐下丏丘三丙上三三> 东丙丌万且东丅丅丐; //Field offset: 0x430
	internal static Action<Object[]> 丟丒丑专丙业丞丕不; //Field offset: 0x438
	internal static Action<Hashtable> 三丝一上专且丗丞丝; //Field offset: 0x440
	internal static Action 专丘丟丁丄丈丙下丕; //Field offset: 0x448
	internal static Action 丏丒东丆丝丐丗业丑; //Field offset: 0x450
	private static GameConnect 丛丗丝丌丒专丘丏丂; //Field offset: 0x458
	internal static int 下三东上丂丛丗丙业; //Field offset: 0x460
	internal static string 业东丅世丕与三丒丝; //Field offset: 0x468
	private static readonly Version 丏丞不丘丂上丈丙丗; //Field offset: 0x470
	internal static int 一丈丑丄丛丕丙丕丆; //Field offset: 0x478
	private static bool 丞丟丌且下丟丝丘丑; //Field offset: 0x47C
	private static 丑丑丗丂丝丗丕三专 丘专丟丛丌丈丘丈丘; //Field offset: 0x480
	internal static bool 丙丌丌丐丁专丙丗三; //Field offset: 0x488
	internal static bool 丕丏丆丘丈丑丞丏丆; //Field offset: 0x489
	private bool 下丝丕丏丘丂丗与且; //Field offset: 0x30
	private bool 丐东一七下下丙七丏; //Field offset: 0x31
	private int 丟丂业丁丂丌七东丆; //Field offset: 0x34
	private SceneInfo 丞东丁丑七丕丝丒丅; //Field offset: 0x38
	private 世不上丒丈丅三丄丛 业丁丈丘丞专上丟丄; //Field offset: 0x40
	private bool 业丌下丟丁不丟丈不; //Field offset: 0x48
	private String[] 丂丝世专世丑丌东业; //Field offset: 0x50
	private bool 丑三万且丂世丞七丝; //Field offset: 0x58
	private bool 七且与丑丕丄一上上; //Field offset: 0x59
	private bool 东丞丑东丌丘下丕下; //Field offset: 0x5A
	private string 上七专丈与且七丘丗; //Field offset: 0x60
	private Int32[] 丅丄丁丙一丑丏丘丛; //Field offset: 0x68
	private Coroutine 丕丟丞丒丑下丝丌丞; //Field offset: 0x70

	internal static event EventHandler 丝下七专与丒上丈与
	{
		[CompilerGenerated]
		internal add { } //Length: 242
		[CompilerGenerated]
		internal remove { } //Length: 242
	}

	internal static bool 丂万与与上丆下丑一
	{
		internal get { } //Length: 176
	}

	internal static bool 丂丐下七丄专丌丁丒
	{
		internal get { } //Length: 128
	}

	internal static bool 丂业丐丟丛丘丄业丘
	{
		internal get { } //Length: 128
	}

	internal static bool 丄丗丁丐丞丞丅且丂
	{
		internal get { } //Length: 305
	}

	internal static bool 丅丂丅东丆丘丘丗丟
	{
		internal get { } //Length: 128
	}

	internal static bool 丅下一丒下丑下丗世
	{
		internal get { } //Length: 128
	}

	internal static bool 丅丑下丏不丄世丌下
	{
		internal get { } //Length: 398
	}

	internal static IDictionary<Int32, String> 丅丝上丝丒世与丅丐
	{
		internal get { } //Length: 151
	}

	internal static bool 丆丛且丅丌上丗万丐
	{
		internal get { } //Length: 176
	}

	internal static bool 丆东丕业丞专丘专丝
	{
		internal get { } //Length: 128
	}

	internal static bool 丈下丌一丒丌丑丙七
	{
		internal get { } //Length: 128
	}

	private static bool 丈世丅丐丝不丕丐丄
	{
		private get { } //Length: 3
	}

	internal static bool 丈丝一业丙丈丝丐丗
	{
		internal get { } //Length: 128
	}

	internal static bool 三丄丕丗世丗东不七
	{
		internal get { } //Length: 128
	}

	internal static bool 三丅丗三丂且丑丄丅
	{
		internal get { } //Length: 176
	}

	internal static bool 三上丒丅丁丙丑上上
	{
		internal get { } //Length: 48
	}

	internal static bool 三世三丑丐丛丏三万
	{
		internal get { } //Length: 128
	}

	internal static bool 上与与不丙丒不丄丟
	{
		internal get { } //Length: 225
	}

	internal static GameConnect 上业三三专丝世业世
	{
		internal get { } //Length: 533
	}

	internal static bool 上丝丁丄丛且世上丗
	{
		internal get { } //Length: 223
	}

	internal static bool 下丐丏丛丞丏丞丕丄
	{
		internal get { } //Length: 1802
	}

	internal static int 丌万丞东丑丞七丅不
	{
		internal get { } //Length: 85
		internal set { } //Length: 148
	}

	internal static bool 丌丒丝丛世丗丙世丈
	{
		internal get { } //Length: 128
	}

	internal static bool 不七丗东三丌且丐丙
	{
		internal get { } //Length: 176
	}

	internal static bool 不丆丂丝且丆一与丒
	{
		internal get { } //Length: 176
	}

	internal static bool 不丏丐丑丂丂丆丛丆
	{
		internal get { } //Length: 496
	}

	internal static bool 不且丑丒丑丅丏万丁
	{
		internal get { } //Length: 1257
	}

	internal static bool 与丆世丕东世丒丁丙
	{
		internal get { } //Length: 118
	}

	internal static bool 与下下丏业丐不丆丈
	{
		internal get { } //Length: 176
		internal set { } //Length: 128
	}

	internal static bool 与世丆丟丏丒丑丁不
	{
		internal get { } //Length: 176
	}

	internal static bool 丏丆丞丙一丐丂丂丑
	{
		internal get { } //Length: 128
	}

	internal static bool 丏丐丒丅一丗万丙丙
	{
		internal get { } //Length: 250
	}

	internal static bool 丏丒丂丆下丂丂丝丞
	{
		internal get { } //Length: 131
	}

	internal static bool 丏丒丑丞丏不丁丞东
	{
		internal get { } //Length: 128
	}

	internal static bool 丏且丄丑丛丟丟丆东
	{
		internal get { } //Length: 171
	}

	internal static 丟丂丑与丞一万丗丄 丒上一与丙丈丘丞七
	{
		internal get { } //Length: 78
		internal set { } //Length: 83
	}

	internal static 丑且丝丄丘丆世丒与 丒丌丈世丒丙丆丝丁
	{
		internal get { } //Length: 78
		internal set { } //Length: 83
	}

	internal static bool 丒丌丞丆丄丈万丄上
	{
		internal get { } //Length: 128
	}

	internal static bool 专上丝与七丗丞一丗
	{
		internal get { } //Length: 176
	}

	internal static bool 专世与专丝丝丑丟丕
	{
		internal get { } //Length: 128
	}

	internal static bool 丗丁丞丘丕上业丞不
	{
		internal get { } //Length: 128
	}

	internal static bool 丗万丄一三丆丙丆丂
	{
		internal get { } //Length: 128
	}

	internal static bool 丗丈世上丁不三丞世
	{
		internal get { } //Length: 128
	}

	internal static bool 丗上丕业丁专丕丄丞
	{
		internal get { } //Length: 128
	}

	internal static bool 且一下丄丆丗不丄下
	{
		internal get { } //Length: 230
	}

	internal static bool 且与丒丄丆世丁世丝
	{
		internal get { } //Length: 109
	}

	private static bool 且且丙丐丈丗三专丆
	{
		private get { } //Length: 325
	}

	internal static bool 丕一丁一万丄丙丆丆
	{
		internal get { } //Length: 128
	}

	internal static bool 丕丂丆业丞不丅丄丂
	{
		internal get { } //Length: 176
	}

	internal static bool 世东东丗上丆丈丁东
	{
		internal get { } //Length: 564
	}

	internal static bool 丘丅丏丙丕丄与丕不
	{
		internal get { } //Length: 128
	}

	internal static bool 丘万上丕丈丅丐丐丄
	{
		internal get { } //Length: 128
	}

	internal static bool 丘丏与上专丝丆丆丛
	{
		internal get { } //Length: 471
	}

	internal static bool 丙丁丂丆专丐丙丗丙
	{
		internal get { } //Length: 128
	}

	internal static bool 丙丕专专东丞不丌下
	{
		internal get { } //Length: 128
	}

	internal static bool 丙丙丐丏丈下丝丄丁
	{
		internal get { } //Length: 176
	}

	internal static bool 业丛上丆世丈丛丌丆
	{
		internal get { } //Length: 128
	}

	internal static bool 东丕丝下丄下丞七万
	{
		internal get { } //Length: 176
	}

	internal static bool 丝丈一万与丐丞上丌
	{
		internal get { } //Length: 128
	}

	internal static bool 丝下东丛万世丆专世
	{
		internal get { } //Length: 176
	}

	internal static bool 丞七且丐业丏丑万丁
	{
		internal get { } //Length: 128
	}

	internal static 与丁东一丛丕不丄丞 丞丒丄丗丘丐丝不丑
	{
		internal get { } //Length: 78
		internal set { } //Length: 71
	}

	internal static bool 丟丄丆丙丛丞丛丑丌
	{
		internal get { } //Length: 118
	}

	internal static bool 丟不一七丂与万丌世
	{
		internal get { } //Length: 225
	}

	internal static bool 丟丐业丌丌业丒东七
	{
		internal get { } //Length: 128
	}

	private static GameConnect() { }

	internal GameConnect() { }

	private void Awake() { }

	public void JoinToRandomRoom(与丁东一丛丕不丄丞 丞东三丈丏不与丟丛, SceneInfo 丐东丕且东丑万丑丆, String[] 丕丈丘专丅丈三丗丗 = null, bool 万丟业与世下丅丝丗 = false, 世不上丒丈丅三丄丛 丝下丕丕上丌上七七 = null, bool 丈丛业丌东丟丛与丁 = false) { }

	public void JoinToRandomSiegeRoom(string 丂丑与业丞丟世业丞, String[] 丕丈丘专丅丈三丗丗 = null, bool 万丟业与世下丅丝丗 = false) { }

	private void OnConnectedToMaster() { }

	private void OnConnectedToPhoton() { }

	private void OnConnectionFail(DisconnectCause 丟一且丗丂丙丝东丂) { }

	private void OnCreatedRoom() { }

	private void OnCustomAuthenticationFailed(string 丂与丈与丘三丁丒丏) { }

	private void OnCustomAuthenticationResponse(Dictionary<String, Object> 丂丂业丏丆且万丛丞) { }

	private void OnDestroy() { }

	private void OnDisconnectedFromPhoton() { }

	private void OnFailedToConnectToPhoton(DisconnectCause 丟一且丗丂丙丝东丂) { }

	private void OnJoinedLobby() { }

	private void OnJoinedRoom() { }

	private void OnLeftRoom() { }

	public void OnMasterClientSwitched(丐下丏丘三丙上三三 一丐丈世丐世丙丙一) { }

	private void OnPhotonCreateRoomFailed(Object[] 三三丝丁丂万丏丆丟) { }

	private void OnPhotonCustomRoomPropertiesChanged(Hashtable 专丌世世一丝丙丁丂) { }

	private void OnPhotonJoinRoomFailed(Object[] 三三丝丁丂万丏丆丟) { }

	public void OnPhotonPlayerConnected(丐下丏丘三丙上三三 一丐丈世丐世丙丙一) { }

	public void OnPhotonPlayerDisconnected(丐下丏丘三丙上三三 一丐丈世丐世丙丙一) { }

	public void OnPhotonPlayerPropertiesChanged(Object[] 上专丙世丏丙丈丟专) { }

	private void OnPhotonRandomJoinFailed(Object[] 三三丝丁丂万丏丆丟) { }

	private void OnReceivedRoomListUpdate() { }

	public void SetGameConnectProperty(string 且丏丅七丐且丞丘丒) { }

	internal static int 一丂上三七丈业丟万(与丁东一丛丕不丄丞 丞东三丈丏不与丟丛, int 丐且丈丑丏丌专丂不 = -1) { }

	internal static bool 一丙丅东丆下丌丞丄() { }

	internal static bool 丁丏上丄业不万丏三() { }

	private static void 丁且七东丏与专且丝(Int32[] 不东丆丙世丄丙世不, 与丁东一丛丕不丄丞 丞丒丄丗丘丐丝不丑, int 丛丛丁丁万上丞且丄, bool 丅丆丟丘丙丝丟丁丗 = true, String[] 丕丈丘专丅丈三丗丗 = null, bool 万丟业与世下丅丝丗 = false, 世不上丒丈丅三丄丛 丝下丕丕上丌上七七 = null, bool 丈丛业丌东丟丛与丁 = false) { }

	internal static void 丁丕丅与且丘丆世丒(SceneInfo 丐东丕且东丑万丑丆 = null, 世不上丒丈丅三丄丛 丝下丕丕上丌上七七 = null) { }

	internal static bool 丁丟丞万且世东专丗() { }

	internal static void 丂上丈一不丘丑丕一(与丁东一丛丕不丄丞 丞丟丙丅下万丒丙七) { }

	internal static bool 丂上丝与丆丅且下万() { }

	internal static bool 丂下丑丂世丈一丞丛() { }

	private static string 丂丐丅丘丘丝丗丞下(Int32[] 丝专丏业不世三下一) { }

	internal static bool 七丂丗一丆丒七世丈() { }

	internal static bool 七业丁丝丗丞不不丈() { }

	internal static void 七丝万专丁丄丕丟丗(int 且丅丆世丘且丘与丂, string 丞丘丌专丑上丕下丐 = "", bool 业丑丝下下万且丙丈 = false) { }

	internal static int 丄丒丟丄丒不东与三() { }

	internal static bool 丄世丂丛世丕丑七东() { }

	internal static bool 丄丟丟世丙丝业丈丌() { }

	internal static bool 丅丂丛三且丝丙业丕() { }

	internal static bool 丅丈丟丏三与丏丑上() { }

	internal static void 丅上专丕丙丈下专一(Dictionary<与丁东一丛丕不丄丞, 丒下一世丗丕与丅万[]> 丁且丞丛丗万专丟丞) { }

	internal static Int32[] 万一丒丅上丕丄且丁(与丁东一丛丕不丄丞 丞丒丄丗丘丐丝不丑) { }

	internal static bool 万七业丅丄丂万业一() { }

	internal static bool 万丅丈丅上丝丕丒三() { }

	internal static bool 万丐丛丌专专不丞上() { }

	internal static bool 万且下且丘一丆一丛() { }

	internal static SceneInfo 万东丁丘丘下七且丘(与丁东一丛丕不丄丞 丞东三丈丏不与丟丛) { }

	internal static bool 万丝丘丙丙丞世丙下() { }

	internal static int 丈一不丟丕丝业丒丂() { }

	internal static bool 丈七丄一丝万丐业七() { }

	internal static bool 丈万丑丙三丝丗丒下() { }

	internal static bool 丈万业且万东丅专丛(float 七丁丌世丂且一丏七, bool 一丈三丕丏丛丞丝下) { }

	internal static bool 丈丈丕世丅丛丈丙世() { }

	[IteratorStateMachine(typeof(丄业丁丆丑且且丂丐))]
	private IEnumerator 丈且丕上丞三与上丌(SceneInfo 东世丄业专丟下丘丕) { }

	internal static bool 丈业丏业丈丟丟丏丙() { }

	internal static void 丈丟专丑七世丁丏丛(string 丞丘丌专丑上丕下丐, bool 丐丑丒下丁丞上上丑, bool 丛丄丁与丙丅丄上丝, int 三丏不丂上丝且东不, Hashtable 丄丑下与万丂三一丅, String[] 丌丄且丁丕专且丞下, bool 业丑丝下下万且丙丈, 东丒丈丏上上丈业丙 专丝丆丁丈不丁丝三, bool 专丅且丙丐丞丛丅丕 = true, String[] 丕丈丘专丅丈三丗丗 = null, bool 丈一与丟丗丐专丝万 = false) { }

	private static int 三三万丞丅丐下与丗(丝丁丐世上丟下丁丙 丅丒丅丆上不丄与万) { }

	internal static int 三三东万业丘七丏三(int 丞丄丆丌且丂下丞万) { }

	internal static bool 三下丘丒丌丕丙与丛() { }

	internal static IDictionary<Int32, String> 三东三世丑丘丝丝丐() { }

	internal static bool 三东丌丟三东丑丅与() { }

	internal static bool 三丝丈丆丟世丑丅丛() { }

	internal static bool 上丁丈丄丟专丝东一() { }

	internal static bool 上丄丘且丆丛丒七丒() { }

	internal static 丟丂丑与丞一万丗丄 上丅丆丂业丅丗业丄() { }

	private static void 上上与丛专丏丒丆业() { }

	internal static int 上与三丄丘丅丈丟丐(与丁东一丛丕不丄丞 丞东三丈丏不与丟丛, bool 与下丁世上丂丝业万 = false) { }

	internal static bool 上丏万世万丞下下专() { }

	internal bool 上丕上丛丙万丆专且() { }

	internal static void 下一丅业丝丒七丙东(string 丞丘丌专丑上丕下丐, int 且丅丆世丘且丘与丂, int 丗业丙三专三丘丐丁, int 丟一丂与七世世丆丏, 东丒丈丏上上丈业丙 专丝丆丁丈不丁丝三, 与丁东一丛丕不丄丞 丞丒丄丗丘丐丝不丑, bool 业丑丝下下万且丙丈 = false, bool 三丂丆丐丌丛东丆与 = true, String[] 丕丈丘专丅丈三丗丗 = null, 世不上丒丈丅三丄丛 丝下丕丕上丌上七七 = null, int 业且丕丙三丕丁丝丒 = 0, int 丝丆丄丐丆丞丆下丑 = 1, string 下且上丞丄丛丅丟丙 = "", string 一一丗丏丄丆丐且丈 = "") { }

	internal static void 下一丅业丝丒七丙东(string 丞丘丌专丑上丕下丐, int 丗业丙三专三丘丐丁, 与丁东一丛丕不丄丞 丞丒丄丗丘丐丝不丑, bool 业丑丝下下万且丙丈 = false, bool 三丂丆丐丌丛东丆与 = true, int 业且丕丙三丕丁丝丒 = 0, 世不上丒丈丅三丄丛 丝下丕丕上丌上七七 = null, String[] 丕丈丘专丅丈三丗丗 = null, int 丝丆丄丐丆丞丆下丑 = 1, string 下且上丞丄丛丅丟丙 = "", string 一一丗丏丄丆丐且丈 = "") { }

	internal static bool 下三三丅丄专不且丏() { }

	private static bool 下不世丏万不丛丕丆() { }

	internal static bool 下丒万丅丁丈与丞丈(与丁东一丛丕不丄丞 丞东三丈丏不与丟丛) { }

	internal static GameConnect 丌七丟丏万丟丁丟业() { }

	internal static int 丌丘丗下丐丘丑丈下(int 丐且丈丑丏丌专丂不 = -1, bool 丏且丄丑丛丟丟丆东 = false) { }

	internal static bool 不丆一业丘丂与丗丘() { }

	internal static bool 不万且丆万丕丞丅专() { }

	private static string 不丏万不丐丙丅东丈(bool 丛丂丕丌丐下丛丈与) { }

	internal static bool 不丒丝丂世专丒不丅() { }

	internal static bool 不丘世万丟丞丝一丒() { }

	private static string 不丛丐丏丘七丕上丌() { }

	internal static bool 不丞丝专不丛丗丐专() { }

	internal static bool 与丂丒东业一丈丑丛() { }

	internal static void 与下丈丆丗丒丘东丞(丑且丝丄丘丆世丒与 丞丟丙丅下万丒丙七) { }

	internal static bool 与下不丘丞丝业丑丈(与丁东一丛丕不丄丞 丞东三丈丏不与丟丛, int 上丄万丞丟不不且上 = -1) { }

	internal static bool 与下不丘丞丝业丑丈(与丁东一丛丕不丄丞 丞东三丈丏不与丟丛, SceneInfo 丐东丕且东丑万丑丆 = null) { }

	internal static SceneInfo[] 与业与丝七丝丕丝丁(与丁东一丛丕不丄丞 丞丒丄丗丘丐丝不丑) { }

	internal static void 丏丂不上丐丝丁丏下(int 丞丟丙丅下万丒丙七) { }

	internal static bool 丏与丝丈丆不丙三丌() { }

	internal static bool 丏丏上丆不丁专丂七() { }

	internal static bool 丏丗丄丈一丒专且且() { }

	internal static bool 丏丘丌丒丅丞丙丑丆(int 丑万专丟专东不业丈) { }

	internal static bool 丏丝丞丗不丕丁丑丒() { }

	internal static int 丐不丞丕丘丟上丄业() { }

	internal static bool 丐丐丁万东东丞且一() { }

	internal static bool 丐丕下一丙丐丌丙丌() { }

	internal static SceneInfo 丑丙丐业丆东丑丗东(与丁东一丛丕不丄丞 丞东三丈丏不与丟丛) { }

	internal static bool 丒丁丙丒丞七丙丌丑() { }

	internal static bool 丒七丛丒丄世丝上丄(与丁东一丛丕不丄丞 丞丒丄丗丘丐丝不丑, ref List<SceneInfo>& 丌丆丆丘丞丁一丘且, bool 与丞丛世一上七专丄 = false) { }

	internal static bool 丒下丌丝丏丌不丏下(与丁东一丛丕不丄丞 丞东三丈丏不与丟丛) { }

	internal static bool 丒丌丘丒丞丐丘专世() { }

	internal static bool 专丅世三且业业丂且() { }

	internal static 与丁东一丛丕不丄丞 专万丆丏东丅丞丆丐() { }

	internal static void 专丕丏丝丟丄业业丅(与丁东一丛丕不丄丞 丝丞上丐丅丅丆三丘) { }

	private static string 专丛丂丏业万丟七丘(Int32[] 不东丆丙世丄丙世不, 与丁东一丛丕不丄丞 丞丒丄丗丘丐丝不丑, int 丛丛丁丁万上丞且丄, bool 万丟业与世下丅丝丗 = false, 世不上丒丈丅三丄丛 丝下丕丕上丌上七七 = null, int 丟丕且上丒丛丐丏东 = 0) { }

	internal static bool 专丝丝丈与丌不万丟() { }

	internal static bool 丗专丆丁丟业丆丙丌() { }

	[CompilerGenerated]
	internal static void 丗丝丟与丕丁丌丙丏(EventHandler 丞丟丙丅下万丒丙七) { }

	internal static bool 且七三且世丝丄丝丕() { }

	internal static bool 且丐丌丛丗丅丟丛丑() { }

	private static int 且丙丆世东万丅丏东(int 丐且丈丑丏丌专丂不) { }

	internal static bool 丕丘丌丐丁丈三丞丏() { }

	private static int 世丅丏上一三业丈丑(int 丐且丈丑丏丌专丂不) { }

	internal static int 世专三丐七丐丈丛丌() { }

	internal static bool 世丝丄万丘丑业上丙(与丁东一丛丕不丄丞 丞东三丈丏不与丟丛) { }

	internal static bool 世丝丄万丘丑业上丙() { }

	internal static bool 丘下与上丟丛丈丆业() { }

	private static bool 丘不丌丈丞丌丕丁上() { }

	internal static bool 丘与丈上丘丒丐丞专() { }

	private static SceneInfo 丘丑丒业丑丕不丑三(与丁东一丛丕不丄丞 丞东三丈丏不与丟丛, 世不上丒丈丅三丄丛 丝下丕丕上丌上七七) { }

	internal static bool 丘丗丅三丕不丐上丆() { }

	internal static bool 丘丙丆丒丕丒丞丙丟(与丁东一丛丕不丄丞 丞东三丈丏不与丟丛) { }

	internal static bool 丘丝丐丐丘丝丟万丕() { }

	internal static bool 丘丟丒丁三丛专且七() { }

	internal static bool 丙丛东丟丌丌丘丆万() { }

	internal static bool 业丅万专七丌丛不丈(bool 丅丄下丌丕且丏丛专, 世不上丒丈丅三丄丛 丝下丕丕上丌上七七, bool 丈丛业丌东丟丛与丁) { }

	internal static bool 业丅万专七丌丛不丈(int 丑万专丟专东不业丈, bool 丅丄下丌丕且丏丛专, 世不上丒丈丅三丄丛 丝下丕丕上丌上七七, bool 丈丛业丌东丟丛与丁, bool 七专一专下丞丏丂丆 = false) { }

	internal static int 业不上丆丂上与业丑(与丁东一丛丕不丄丞 丞东三丈丏不与丟丛) { }

	internal static bool 业与丟三七上丈丞一(bool 丛丂丕丌丐下丛丈与, bool 丅丄下丌丕且丏丛专) { }

	internal static bool 业丙三世七七丞丌丒() { }

	internal static bool 业丛丑七下业丅丘丛() { }

	internal static void 业东业丗上一丞丄丙(bool 丞丟丙丅下万丒丙七) { }

	internal static void 业丞丏且丝丗丟七丑() { }

	[CompilerGenerated]
	internal static void 丛七丘一丟丞丏丆业(EventHandler 丞丟丙丅下万丒丙七) { }

	private void 丛丑丆业三丄万丗下() { }

	internal static void 丛专丛不丁丑业且三(丟丂丑与丞一万丗丄 丞丟丙丅下万丒丙七) { }

	internal static bool 丛丕东丗上丆丁丌丁() { }

	internal static bool 丛丘丑丛丏丕丑丘东() { }

	internal static 丑且丝丄丘丆世丒与 丛丟丟丏世丆丏世专() { }

	internal static bool 东丅七丘丘丝丘且万() { }

	internal static bool 东丅丒丕丒丞丆丕丑() { }

	internal void 丝丏丒丙丄丁且丐且() { }

	private static string 丝丝七万丑丏丐丞丑(丝丁丐世上丟下丁丙 丅丒丅丆上不丄与万) { }

	internal static void 丟丂下丑世下丘专丆() { }

	internal static 三丞丙丒丐丐丛世一 丟丅丝世丄丏丟下下(ModificatorType 丐丄丈业丆七丆不丕) { }

	internal static bool 丟丆丟丂下万丟万丆(与丁东一丛丕不丄丞 丞东三丈丏不与丟丛) { }

	internal static bool 丟丗丄丄与丂三三丆() { }

	private static void 丟丗丑下丗丐丅丙丞(string 丂丑与业丞丟世业丞, bool 丂丝上丑与丅业丅丞, bool 丞七不丗丈丐七丏一, String[] 丕丈丘专丅丈三丗丗 = null, bool 万丟业与世下丅丝丗 = false) { }

}
