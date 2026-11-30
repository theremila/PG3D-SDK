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

		internal int 丒丘且丝丏上三丑万(EggIncubatorProgress e) { }

	}

	[CompilerGenerated]
	private sealed class 丂且丐世下丗丏一丏
	{
		public EggsManager <>4__this; //Field offset: 0x10
		public EggIncubatorProgress egg; //Field offset: 0x18
		public Action<List`1<丂七丙丟丛东丄丑丑>> onHatched; //Field offset: 0x20
		public bool shouldEquip; //Field offset: 0x28
		public 丁丒丑丙丐丝丄三丌 hatchEggParams; //Field offset: 0x30

		public 丂且丐世下丗丏一丏() { }

		internal void 东与丐丒万丆东丒不(丗丏丑丌业不业丅丛 rollResult) { }

	}

	[CompilerGenerated]
	private sealed class 专丛丂丐东且七不丌 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 专丛丂丐东且七不丌(int <>1__state) { }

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
	private sealed class 丙丆不丘东丞不丒丅
	{
		public EggsManager <>4__this; //Field offset: 0x10
		public bool ready; //Field offset: 0x18

		public 丙丆不丘东丞不丒丅() { }

		internal bool 七丕丟上丌丐丆丏业(EggIncubatorProgress e) { }

	}

	internal static readonly int 丁丛不丙丌专七丛丅; //Field offset: 0x0
	private const float 东丒丑与三下上丏丟; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<EggIncubatorProgress> 丞丂丂业丝丑丒丏丝; //Field offset: 0x8
	[CompilerGenerated]
	private static Action<EggIncubatorProgress> 丌丈一世与丆丒丒一; //Field offset: 0x10
	[CompilerGenerated]
	private static Action<EggIncubatorProgress> 丆丅不且丕专丑丐丝; //Field offset: 0x18
	[CompilerGenerated]
	private static Action<EggIncubatorProgress, Dictionary`2<String, Int32>, 丁丒丑丙丐丝丄三丌> 丏上七世下与上业上; //Field offset: 0x20
	private static String[] 丐丑丛丌丟丗丟三与; //Field offset: 0x28
	private static List<String> 丝丑上一丆丌丄万丗; //Field offset: 0x30
	private readonly HashSet<Int32> 丑丁丁丌业丏丈丗且; //Field offset: 0x20

	internal static event Action<EggIncubatorProgress> 丆丅不且丕专丑丐丝
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	internal static event Action<EggIncubatorProgress> 丌丈一世与丆丒丒一
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	internal static event Action<EggIncubatorProgress, Dictionary`2<String, Int32>, 丁丒丑丙丐丝丄三丌> 丏上七世下与上业上
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	internal static event Action<EggIncubatorProgress> 丞丂丂业丝丑丒丏丝
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	internal static long 丐丘丄且丛丛丑丐丘
	{
		internal get { } //Length: 64
	}

	internal static IReadOnlyList<String> 丑丗丝三三一七一丈
	{
		internal get { } //Length: 79
	}

	private static EggsManager() { }

	public EggsManager() { }

	private void OnEnable() { }

	private void OnInstanceCreated() { }

	internal void 丁丅丑丅且丐丑丞丒(丈东且与上丕丅丟丄 丆丐丐丁丏丟丕专丝, 丂七丙丟丛东丄丑丑 丑与世丈专不丕丛丞, Action 丆且丐业一专丁世丂, Action 丟丛丑丟丏上丆丐七) { }

	private static bool 丁下专七不丞丒丝丘(PetInfo 业下七丕上上一业上, bool 三丝丟丕专丙七丏丆, ItemRarity 丟不世丕丗七丟丘丕) { }

	internal Dictionary<String, Int32> 丁丗一上丏丈丘七丆(EggIncubatorProgress 丙丒丏上丁丗丄丐上) { }

	internal void 丁业七丗上丒与丘丘(string 一万丗东丛且丅与下) { }

	internal void 丁业七丗上丒与丘丘(丈东且与上丕丅丟丄 丆丐丐丁丏丟丕专丝) { }

	internal List<EggIncubatorProgress> 丂丙东丙上丅丙下丑() { }

	[IteratorStateMachine(typeof(专丛丂丐东且七不丌))]
	private IEnumerator 七丒丒丒专丌丟丄专() { }

	internal List<EggIncubatorProgress> 七东与丗七且丑与业() { }

	[CompilerGenerated]
	internal static void 丅万丙丞丏丕丂与与(Action<EggIncubatorProgress> 丞丟丟上七丗不下丐) { }

	internal static long 丅丐丞丕世丗丁世丈() { }

	internal EggIncubatorProgress 丅丝丗七且且上丕专() { }

	internal static string 丆丛丘丂上丏一丒丂(int 与东丑丅丕丏东下丝) { }

	internal bool 万丅七丞丅丕专下上(EggIncubatorProgress 下万七与与丁丑一丐, 丁丒丑丙丐丝丄三丌 七业丈下丙丝丒丘不, Action<List`1<丂七丙丟丛东丄丑丑>> 上丌丛东业丞不丒丁) { }

	internal bool 万丅七丞丅丕专下上(丈东且与上丕丅丟丄 丆丐丐丁丏丟丕专丝, 丁丒丑丙丐丝丄三丌 七业丈下丙丝丒丘不, Action<List`1<丂七丙丟丛东丄丑丑>> 上丌丛东业丞不丒丁) { }

	internal EggIncubatorProgress 万上丑丙丌丁丌丙业(string 丟丝万丏丟丑丈丗业) { }

	internal void 万世丙七下丗丑丗丐(丈东且与上丕丅丟丄 丆丐丐丁丏丟丕专丝, 丂七丙丟丛东丄丑丑 丑与世丈专不丕丛丞, Action 丆且丐业一专丁世丂, Action 丟丛丑丟丏上丆丐七) { }

	[CompilerGenerated]
	internal static void 丈丏丞业丘丁不丒专(Action<EggIncubatorProgress, Dictionary`2<String, Int32>, 丁丒丑丙丐丝丄三丌> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal static void 丈且丂七丞丅丛专丛(Action<EggIncubatorProgress> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal static void 丈丕丈丛与一丅丕丕(Action<EggIncubatorProgress> 丞丟丟上七丗不下丐) { }

	private void 丈世丈业丙丒丞专丟(EggIncubatorProgress 丈丟丌丞丕丛东丛丄) { }

	private void 三一丆东丈下上丙丗(EggIncubatorProgress 下万七与与丁丑一丐) { }

	[CompilerGenerated]
	internal static void 上丆丑七丞丞七三丑(Action<EggIncubatorProgress> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private bool 下丑与丄丌与七丗专(EggIncubatorProgress 三丆专丒丆丙丗丕上) { }

	internal EggIncubatorProgress 下丒上不丈七业下且(int 与东丑丅丕丏东下丝) { }

	private void 丌丞丑世一丘东世丛(EggIncubatorProgress 下万七与与丁丑一丐) { }

	internal int 不丗上丙丁丏丂丆丆() { }

	internal 丈东且与上丕丅丟丄 丐丛丙与上丆丝专丁() { }

	internal static IReadOnlyList<String> 丑丁专不丙一三丏丟() { }

	internal bool 丒丈丆丄丄丌丕丕三(EggIncubatorProgress 丈丟丌丞丕丛东丛丄) { }

	[CompilerGenerated]
	internal static void 丒上丞下且丆一丑丕(Action<EggIncubatorProgress> 丞丟丟上七丗不下丐) { }

	internal int 且丈丅世东与业不一(EggIncubatorProgress 丈丟丌丞丕丛东丛丄, out bool 丝丗业丘丄丛丈万且) { }

	internal int 且丈丅世东与业不一(EggIncubatorProgress 丈丟丌丞丕丛东丛丄) { }

	internal List<EggIncubatorProgress> 丕三上丕丙丒丝丝一(bool 丆七丛丑丟丌丈丈丞) { }

	internal static string 丘丌一丅丌丈丕东丐(EggIncubatorProgress 下万七与与丁丑一丐) { }

	internal static 东丗丁丙上丒丏丛丈 丙丐上丐专上上丘丆(string 一万丗东丛且丅与下) { }

	internal bool 业丂七专丁万丝丅世(string 一万丗东丛且丅与下) { }

	[CompilerGenerated]
	internal static void 业丂丞丏万下丗丌丈(Action<EggIncubatorProgress, Dictionary`2<String, Int32>, 丁丒丑丙丐丝丄三丌> 丞丟丟上七丗不下丐) { }

	internal EggIncubatorProgress 丛专丐丅一丐丅丈丌(string 一万丗东丛且丅与下) { }

	internal EggIncubatorProgress 丛专丐丅一丐丅丈丌(东丗丁丙上丒丏丛丈 丗不专下丒丗丞丝丄) { }

	[CompilerGenerated]
	internal static void 丝丆丁丝丅不丛万一(Action<EggIncubatorProgress> 丞丟丟上七丗不下丐) { }

	private static Dictionary<String, Int32> 丝丆与且丕丏丅丟丘(丗丏丑丌业不业丅丛 丕不丕东丝且且丂丂) { }

	internal static 与丁丈世与丙丛七上 丝万丄一且丁丑丆上(EggIncubatorProgress 丈丟丌丞丕丛东丛丄) { }

	internal void 丝东丄不与三丌丌丄(丈东且与上丕丅丟丄 丆丐丐丁丏丟丕专丝, int 丑万世丒丏丟丑东丑) { }

	internal bool 丞一东丁与与与丅七(丈东且与上丕丅丟丄 丆丐丐丁丏丟丕专丝) { }

	internal bool 丞一东丁与与与丅七(EggIncubatorProgress 丈丟丌丞丕丛东丛丄) { }

	private static int 丟丘丅丘丝丄丄丅丂(世丘上一丂七东丛一 丒丛三丑与丑业丈丌) { }

}
