namespace Rilisoft;

public class EggsManager : Singleton<EggsManager>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<EggIncubatorProgress, Int32> <>9__33_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int 且丒业丂丏丘万不丂(EggIncubatorProgress e) { }

	}

	[CompilerGenerated]
	private sealed class 丌丐丟上东丈东且丒
	{
		public EggsManager <>4__this; //Field offset: 0x10
		public EggIncubatorProgress egg; //Field offset: 0x18
		public Action<List`1<上丕丂业丈丐七丆上>> onHatched; //Field offset: 0x20
		public bool shouldEquip; //Field offset: 0x28
		public 丒丒丈与丗下与丈丘 hatchEggParams; //Field offset: 0x30

		public 丌丐丟上东丈东且丒() { }

		internal void 万丐丒丁丘三上丄万(且丐丟丕丕万世丄丂 rollResult) { }

	}

	[CompilerGenerated]
	private sealed class 且丟一万丅丐下不七 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public EggsManager <>4__this; //Field offset: 0x20
		private WaitForSecondsRealtime <wait>5__2; //Field offset: 0x28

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
		public 且丟一万丅丐下不七(int <>1__state) { }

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
	private sealed class 业丆丝三世与丛与丁
	{
		public EggsManager <>4__this; //Field offset: 0x10
		public bool ready; //Field offset: 0x18

		public 业丆丝三世与丛与丁() { }

		internal bool 丏丞一丂专东丈与丟(EggIncubatorProgress e) { }

	}

	internal static readonly int 下三丙丌上丌东丘业; //Field offset: 0x0
	private const float 丒丐世七丕下丟丄世; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<EggIncubatorProgress> 下丑与且丅不不丌丕; //Field offset: 0x8
	[CompilerGenerated]
	private static Action<EggIncubatorProgress> 丑且业专且丏七下三; //Field offset: 0x10
	[CompilerGenerated]
	private static Action<EggIncubatorProgress> 丏一且丛丁世丐丕业; //Field offset: 0x18
	[CompilerGenerated]
	private static Action<EggIncubatorProgress, Dictionary`2<String, Int32>, 丒丒丈与丗下与丈丘> 丂丏业七七丒丝丑下; //Field offset: 0x20
	private static String[] 丕业世丑丆丕丐世丕; //Field offset: 0x28
	private static List<String> 三丏丕丏不丕丂丘丌; //Field offset: 0x30
	private readonly HashSet<Int32> 七与丐不丞丐丕与丝; //Field offset: 0x20

	internal static event Action<EggIncubatorProgress, Dictionary`2<String, Int32>, 丒丒丈与丗下与丈丘> 丂丏业七七丒丝丑下
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	internal static event Action<EggIncubatorProgress> 下丑与且丅不不丌丕
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	internal static event Action<EggIncubatorProgress> 丏一且丛丁世丐丕业
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	internal static event Action<EggIncubatorProgress> 丑且业专且丏七下三
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	internal static IReadOnlyList<String> 下三丌丂东丁丗三丕
	{
		internal get { } //Length: 79
	}

	internal static long 丌丙丛丅不下且丘丛
	{
		internal get { } //Length: 64
	}

	private static EggsManager() { }

	public EggsManager() { }

	private void OnEnable() { }

	private void OnInstanceCreated() { }

	internal static string 七丈丝丈业丄世丟业(EggIncubatorProgress 业丒丄世丟丄且丒丒) { }

	private static int 七丐丂万丏丞丁丝七(丒上丛与万丌丟丞丂 丟丁丅世丆世七丙丑) { }

	internal bool 丄一与丟一丞与丒丗(string 丐丏世丕丄丁一丄丙) { }

	[CompilerGenerated]
	internal static void 丄万业丁且丝丘丆丁(Action<EggIncubatorProgress> 丞丟丙丅下万丒丙七) { }

	internal List<EggIncubatorProgress> 丅丂一业丁丆丐且丞() { }

	[IteratorStateMachine(typeof(且丟一万丅丐下不七))]
	private IEnumerator 丅丝世丙丟世与丑丝() { }

	internal bool 丆丕业与业东七丏丕(EggIncubatorProgress 丈丞上万丈丁东专丐) { }

	internal int 万业三丑丞丈丑丗丑(EggIncubatorProgress 丈丞上万丈丁东专丐, out bool 丕与丈一丘且丁丗丛) { }

	internal int 万业三丑丞丈丑丗丑(EggIncubatorProgress 丈丞上万丈丁东专丐) { }

	[CompilerGenerated]
	internal static void 丈丑丙丂丆不丐不不(Action<EggIncubatorProgress> 丞丟丙丅下万丒丙七) { }

	internal EggIncubatorProgress 三丅丌世下丄不丅丙(string 三丄丛丛丌丂三丂丏) { }

	[CompilerGenerated]
	internal static void 下丅三丗丑丅丆丗丛(Action<EggIncubatorProgress, Dictionary`2<String, Int32>, 丒丒丈与丗下与丈丘> 丞丟丙丅下万丒丙七) { }

	internal EggIncubatorProgress 下下不上丒下一丒专() { }

	internal void 下丐丟丞一丑一东丗(世丘下丅不丗丂丗丌 上下丘且丗丝丝上丗, 上丕丂业丈丐七丆上 丈丁不丟丅丙丌丄业, Action 七丌不丛丏一丛丞且, Action 丑丟丗丂丗三丙丌丏) { }

	internal List<EggIncubatorProgress> 丌且丏丐一丒丟专丈(bool 丌丐与丅专七丞与丄) { }

	[CompilerGenerated]
	internal static void 不上丟丕七专不丘丅(Action<EggIncubatorProgress, Dictionary`2<String, Int32>, 丒丒丈与丗下与丈丘> 丞丟丙丅下万丒丙七) { }

	internal static 丞万丄丒东上万专丘 不丏世专丑丛业丏丄(EggIncubatorProgress 丈丞上万丈丁东专丐) { }

	internal EggIncubatorProgress 不且不丛东下上丞下(string 丐丏世丕丄丁一丄丙) { }

	internal EggIncubatorProgress 不且不丛东下上丞下(丄丛丕上东东丄世丛 上丗丝万七丅丏万且) { }

	internal void 不业丁七丐丘下不丌(世丘下丅不丗丂丗丌 上下丘且丗丝丝上丗, int 丌丏世世丈丙世专万) { }

	internal void 与一丅且丏业专不一(世丘下丅不丗丂丗丌 上下丘且丗丝丝上丗, 上丕丂业丈丐七丆上 丈丁不丟丅丙丌丄业, Action 七丌不丛丏一丛丞且, Action 丑丟丗丂丗三丙丌丏) { }

	private static bool 丏三七丆业丈且上丅(PetInfo 与丛丘丑丒不丏丐丟, bool 专丑东丆东上丂丕丛, ItemRarity 下丐丆且丆与丝丁上) { }

	internal EggIncubatorProgress 丏专一一丘丐丁丑丕(int 丐丆业丁业丏上丕丕) { }

	internal void 丏丞丈且丄丘一一丛(世丘下丅不丗丂丗丌 上下丘且丗丝丝上丗) { }

	internal void 丏丞丈且丄丘一一丛(string 丐丏世丕丄丁一丄丙) { }

	internal static string 丐丂下东丄丝丄丐丐(int 丐丆业丁业丏上丕丕) { }

	internal List<EggIncubatorProgress> 丐丝丌丂丄丂一丘一() { }

	[CompilerGenerated]
	internal static void 丐丟丅世丈丞丟三丄(Action<EggIncubatorProgress> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal static void 丑下丐丆与丐丙丛下(Action<EggIncubatorProgress> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal static void 丒上丑七丆丂且丛丝(Action<EggIncubatorProgress> 丞丟丙丅下万丒丙七) { }

	internal static IReadOnlyList<String> 专七丈丄业丕丄丗丛() { }

	internal Dictionary<String, Int32> 专丘丒业丟专丘不丅(EggIncubatorProgress 丂丈丒上丕丄丑丙丝) { }

	[CompilerGenerated]
	internal static void 丗世且丄丛丟丒万丞(Action<EggIncubatorProgress> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	private bool 且丑七万上丘丟丂专(EggIncubatorProgress 丝一丒丙丕丄一丙丙) { }

	internal bool 丕丞万丄丗丘丑丟且(EggIncubatorProgress 丈丞上万丈丁东专丐) { }

	internal bool 丕丞万丄丗丘丑丟且(世丘下丅不丗丂丗丌 上下丘且丗丝丝上丗) { }

	private void 世丁丗丙上丐丁丐丌(EggIncubatorProgress 丈丞上万丈丁东专丐) { }

	internal static long 世上万丘一一下一丆() { }

	private void 丘丌丏丈丛东七专不(EggIncubatorProgress 业丒丄世丟丄且丒丒) { }

	private static Dictionary<String, Int32> 丘不世丌一丂丁丘下(且丐丟丕丕万世丄丂 丅丗丄不丅东丙丘七) { }

	internal 世丘下丅不丗丂丗丌 丘东丂且丄下丆丐丝() { }

	private void 丛下七丞丑丄一丆丞(EggIncubatorProgress 业丒丄世丟丄且丒丒) { }

	internal bool 丝七丑丛丛万丛丞三(EggIncubatorProgress 业丒丄世丟丄且丒丒, 丒丒丈与丗下与丈丘 丛丘业丟业下丒丙与, Action<List`1<上丕丂业丈丐七丆上>> 业丘丈丄丌东业丂丆) { }

	internal bool 丝七丑丛丛万丛丞三(世丘下丅不丗丂丗丌 上下丘且丗丝丝上丗, 丒丒丈与丗下与丈丘 丛丘业丟业下丒丙与, Action<List`1<上丕丂业丈丐七丆上>> 业丘丈丄丌东业丂丆) { }

	internal static 丄丛丕上东东丄世丛 丞七丆且丅丂丂丒丕(string 丐丏世丕丄丁一丄丙) { }

	internal int 丟不丞万丝丅丆丐丙() { }

}
