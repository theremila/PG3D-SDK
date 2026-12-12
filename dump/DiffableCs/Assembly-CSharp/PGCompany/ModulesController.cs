namespace PGCompany;

internal class ModulesController : Singleton<ModulesController>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<东与丕丕丙丞丌丛且, Boolean> <>9__30_0; //Field offset: 0x8
		public static Func<且丂丕丕专丁丘丈丏, 丑丑丗丂丝丗丕三专> <>9__43_0; //Field offset: 0x10
		public static Func<丑丑丗丂丝丗丕三专, Int32> <>9__43_1; //Field offset: 0x18
		public static Func<ItemRecord, Boolean> <>9__51_0; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal int 丅且丕丟三丛与丕丛(丑丑丗丂丝丗丕三专 i) { }

		internal 丑丑丗丂丝丗丕三专 丆丘丗不且万丗上专(且丂丕丕专丁丘丈丏 e) { }

		internal bool 丈东丘丘丌一丏七丙(ItemRecord r) { }

		internal bool 丐丄上下丂三丗世丟(东与丕丕丙丞丌丛且 c) { }

	}

	[CompilerGenerated]
	private sealed class 丂丌不丏丝下专丙三
	{
		public 不不东丗且丐上丗丄 setm; //Field offset: 0x10

		public 丂丌不丏丝下专丙三() { }

		internal bool 丅世专丛下世下丝丈(丞丙丄不东丘下丕丆 stm) { }

	}

	[CompilerGenerated]
	private sealed class 万丏与丑下东丑丁丈
	{
		public 丞丙丄不东丘下丕丆 module; //Field offset: 0x10

		public 万丏与丑下东丑丁丈() { }

		internal bool 丗丄且与丅专丌丅丁(丞丙丄不东丘下丕丆 m) { }

	}

	[CompilerGenerated]
	private sealed class 丌丐丟上东丈东且丒
	{
		public int level; //Field offset: 0x10

		public 丌丐丟上东丈东且丒() { }

		internal bool 丐一上上丏丝丈万且(且丂丕丕专丁丘丈丏 e) { }

	}

	[CompilerGenerated]
	private sealed class 与丕且丏丘丕丆丄专
	{
		public ModuleCategory moduleCategory; //Field offset: 0x10

		public 与丕且丏丘丕丆丄专() { }

		internal bool 不下东万专专专一丙(ModuleData d) { }

		internal bool 丞东专与丗与丁丞东(丞丙丄不东丘下丕丆 m) { }

	}

	[CompilerGenerated]
	private sealed class 丒丄一丐丘丅丗下丐
	{
		public List<丞丙丄不东丘下丕丆> modulesInStorage; //Field offset: 0x10
		public 不不东丗且丐上丗丄 leadModule; //Field offset: 0x18
		public Func<不不东丗且丐上丗丄, Boolean> <>9__2; //Field offset: 0x20

		public 丒丄一丐丘丅丗下丐() { }

		internal bool 丐不丗专丗丙丛丘丑(业丕丏万丙且丐世丟 s) { }

		internal bool 丕丗丐丗专丘专丘丐(丞丙丄不东丘下丕丆 m) { }

		internal bool 丛不丗业不一丘业丅(不不东丗且丐上丗丄 setm) { }

	}

	[CompilerGenerated]
	private sealed class 且下丅丞下丂与丟业 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ModulesController <>4__this; //Field offset: 0x20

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
		public 且下丅丞下丂与丟业(int <>1__state) { }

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
	private sealed class 业丆丆丞丄丅丘丈与
	{
		public int level; //Field offset: 0x10

		public 业丆丆丞丄丅丘丈与() { }

		internal bool 与丟丆丁下丁世一七(且丂丕丕专丁丘丈丏 e) { }

	}

	[CompilerGenerated]
	private static Action 丌世专下且一专下丄; //Field offset: 0x0
	private const int 丕丕丑且丐丅世七丐; //Field offset: 0x0
	[CompilerGenerated]
	private static Action 丟三三万三东丈上丏; //Field offset: 0x8
	private ModulesContainer 丗丁下三丁丕丏丈东; //Field offset: 0x20
	private Dictionary<String, ModuleData> 丙上下丈丝丁丒万专; //Field offset: 0x28
	private Dictionary<String, ModulePointData> 丘专丞丛七丄东丆东; //Field offset: 0x30
	private List<丞丙丄不东丘下丕丆> 丈丝丗三丛丏专丞丐; //Field offset: 0x38
	private List<丂上业丌丌丞专丄专> 业丕七丐丄丗业丑一; //Field offset: 0x40
	internal Dictionary<String, 丐丞丗丕丛丘丐万不> 丒且万丄七丟丕丕东; //Field offset: 0x48
	internal 下丙七世丞丅丆与丞<丐丞丗丕丛丘丐万不> 东且下专丂七世东丟; //Field offset: 0x50
	private 丞七丌丛东下丈七丁 世专与丟与丗丈业丂; //Field offset: 0x58
	private Coroutine 丑七丗丄且业丌丂丘; //Field offset: 0x60

	internal static event Action 丌世专下且一专下丄
	{
		[CompilerGenerated]
		internal add { } //Length: 180
		[CompilerGenerated]
		internal remove { } //Length: 180
	}

	internal static event Action 丟三三万三东丈上丏
	{
		[CompilerGenerated]
		internal add { } //Length: 184
		[CompilerGenerated]
		internal remove { } //Length: 184
	}

	internal List<丂上业丌丌丞专丄专> 一丞丑丏丕丟丈且丑
	{
		internal get { } //Length: 58
	}

	internal List<丞丙丄不东丘下丕丆> 丑丏丝下下丘丞三丁
	{
		internal get { } //Length: 58
	}

	public ModulesController() { }

	public static void AddAllMaxModulesDEV() { }

	public static void AddAllModulesDEV() { }

	private void OnInstanceCreated() { }

	internal void 一丆丕专业业业专丏() { }

	[CompilerGenerated]
	internal static void 一丌下丌丟丆东业一(Action 丞丟丙丅下万丒丙七) { }

	internal string 丁丄丑东丒丆丆丄丟(string 丕丝丑丕丞丙丈丙世, out ModuleGadgetRecord 不七丈丁丅丟上丘专) { }

	internal string 丁丅丙丒丝丗上丞丘(List<丞丙丄不东丘下丕丆> 与丌东丕业丕东丗与, out ModuleGadgetRecord 一丈丟丑且上丐丗与) { }

	private void 丂业东丏丈丁丆丙丈(与一丁丛丆且丁不专 丐丂丑丁且上一三丟) { }

	private void 七丌丏丈三且丌丘上() { }

	internal void 七丗三丗丅丆与丕丏(string 丕丝丑丕丞丙丈丙世) { }

	[CompilerGenerated]
	internal static void 丄丗丗七丂东专丙业(Action 丞丟丙丅下万丒丙七) { }

	internal ModulePointData 丄丘一丂丛专与丂丅(string 上丝丏丙丗七丑专丘) { }

	internal bool 丆下丈三下丏丈丌上() { }

	internal List<业丕丏万丙且丐世丟> 丈丅业七不丑丒且丂() { }

	private 丐丞丗丕丛丘丐万不 三丁丗丂丝东丒丛丝(string 丂不七丄世万丁丆世, Nullable<Int32> 丘丈丑三丐丑上丞专 = null) { }

	internal void 上丆与丝世一丅七丆() { }

	internal float 上丟三东丆丂丅丝万() { }

	internal List<丞丙丄不东丘下丕丆> 丌丁专东丁上丞丌丐() { }

	internal List<丂上业丌丌丞专丄专> 不丆丛丅一下丐丄丏() { }

	[IteratorStateMachine(typeof(且下丅丞下丂与丟业))]
	private IEnumerator 不且丅万丒三专丁丘() { }

	internal bool 与七丅丈丟三业东丄() { }

	internal bool 与丗丁丝丙丏万万丞(string 三丌丗丝丄丗丄丏丅) { }

	internal void 与东万一下丗丑上东() { }

	internal void 与丝专丆丂丗丕丁丕() { }

	private 东与丕丕丙丞丌丛且 丏东丈丞一丙丂丐不(ItemRecord 丌丒丟一丗丐丑丞丙) { }

	internal 丐丞丗丕丛丘丐万不 丐丐万业丑丝丌丞丂(string 丂丑丐丙不丒丂丑万) { }

	internal 丐丞丗丕丛丘丐万不 丐丐万业丑丝丌丞丂(int 东三丑丗丟丟丑丘与) { }

	private void 丑丞丒丏丗业丆丂丕() { }

	[CompilerGenerated]
	internal static void 丒万丌丛丏且东丁东(Action 丞丟丙丅下万丒丙七) { }

	private void 丒三与且丈一上丗东(ModuleCategory 丅丄且丄且丄业丑丁) { }

	[CompilerGenerated]
	internal static void 丗万丞且业业与丆世(Action 丞丟丙丅下万丒丙七) { }

	internal int 且丗丕与丅丐丐七丙(int 丝下丏丕丆丂万丑上) { }

	private void 世丂不专丂丄一丁七() { }

	internal int 业丘七不与丝一丗且(int 丝下丏丕丆丂万丑上) { }

	private void 丛丈下万丛丄且丄七() { }

	private 东与丕丕丙丞丌丛且 东且丅丟丞丘丛丁丁() { }

	private void 东且上世丏下下丘七(object 丑丝东不且丂七且丞, 丞丞丐丐丑丘下世下 丝一丒丙丕丄一丙丙) { }

	internal List<OfferItem> 丝下丒丘一万丛不丗() { }

	internal ModuleData 丝丙丄丞丆丏丕专丘(string 三丌丗丝丄丗丄丏丅) { }

	internal 丞丙丄不东丘下丕丆 丞丒丂丗丛丂专丗丛(丞丙丄不东丘下丕丆 下三丄丐丁与业丝丐) { }

	internal 丐丞丗丕丛丘丐万不 丟丆丄丑三丄丒东丌() { }

}
