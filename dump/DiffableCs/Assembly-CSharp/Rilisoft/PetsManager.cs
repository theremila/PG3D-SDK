namespace Rilisoft;

internal sealed class PetsManager : Singleton<PetsManager>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Int32, Boolean> <>9__31_0; //Field offset: 0x8
		public static Func<Int32, String> <>9__31_1; //Field offset: 0x10
		public static Func<Int32, String> <>9__31_2; //Field offset: 0x18
		public static Func<String, Int32> <>9__31_3; //Field offset: 0x20
		public static Func<KeyValuePair`2<Int32, 丘七与丛丘专东丂丑>, Boolean> <>9__34_2; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal string 一丗丐丛丕丛丒专一(int x) { }

		internal bool 丈丝世丂不七一世丌(int id) { }

		internal string 丐丑丅丝不丏丗丏丙(int petId) { }

		internal bool 世丕丗且下丆下一丑(KeyValuePair<Int32, 丘七与丛丘专东丂丑> p) { }

		internal int 东丏丗与一丙丛丘丟(string petId) { }

	}

	[CompilerGenerated]
	private sealed class 丁丒丛不丕专丕丒丐
	{
		public string p; //Field offset: 0x10

		public 丁丒丛不丕专丕丒丐() { }

		internal bool 丘专丒下东丟丝丞不(KeyValuePair<Int32, 丘七与丛丘专东丂丑> pp) { }

	}

	[CompilerGenerated]
	private sealed class 丕专三丘万且上丆丅
	{
		public List<String> uniquePets; //Field offset: 0x10
		public List<KeyValuePair`2<Int32, 丘七与丛丘专东丂丑>> existsPets; //Field offset: 0x18

		public 丕专三丘万且上丆丅() { }

		internal bool 丁丈丑丂东丘丁下丟(KeyValuePair<Int32, 丘七与丛丘专东丂丑> pp) { }

		internal int 丈业不下丌一丛丈下(KeyValuePair<Int32, 丘七与丛丘专东丂丑> pp) { }

		internal bool 丐丐丟丒东丐世丆丐(string p) { }

	}

	[CompilerGenerated]
	private static Action<业丆一不上丏丌丞丈, 丂七丙丟丛东丄丑丑> 丈丒下三丁东且丆丘; //Field offset: 0x0
	private const string 万丕丛丗世丐丆七与; //Field offset: 0x0
	internal const string 三丙丌专一丘丐下世; //Field offset: 0x0
	internal static readonly List<String> 丕丑一丞三世下丒东; //Field offset: 0x8
	internal static String[] 丅丘丅丄不下丞丄丐; //Field offset: 0x10
	[CompilerGenerated]
	private static Action 一丁与东丞丟丆东一; //Field offset: 0x18
	[CompilerGenerated]
	private static Action<String, String> 三丌丒丙且丐丗专丛; //Field offset: 0x20
	[CompilerGenerated]
	private static Action 不丑丙一丏丈世与丆; //Field offset: 0x28
	[CompilerGenerated]
	private static Action 与丞专上丐丂不东世; //Field offset: 0x30
	[CompilerGenerated]
	private static Action<String> 丆丆专东丄丟丞丘业; //Field offset: 0x38

	internal static event Action 一丁与东丞丟丆东一
	{
		[CompilerGenerated]
		internal add { } //Length: 242
		[CompilerGenerated]
		internal remove { } //Length: 242
	}

	internal static event Action<String> 丆丆专东丄丟丞丘业
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	internal static event Action<业丆一不上丏丌丞丈, 丂七丙丟丛东丄丑丑> 丈丒下三丁东且丆丘
	{
		[CompilerGenerated]
		internal add { } //Length: 257
		[CompilerGenerated]
		internal remove { } //Length: 257
	}

	internal static event Action<String, String> 三丌丒丙且丐丗专丛
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	internal static event Action 不丑丙一丏丈世与丆
	{
		[CompilerGenerated]
		internal add { } //Length: 242
		[CompilerGenerated]
		internal remove { } //Length: 242
	}

	internal static event Action 与丞专上丐丂不东世
	{
		[CompilerGenerated]
		internal add { } //Length: 242
		[CompilerGenerated]
		internal remove { } //Length: 242
	}

	internal static Dictionary<String, PetInfo> 丏丁丌且世丘丌三丁
	{
		internal get { } //Length: 137
	}

	internal Dictionary<Int32, 丘七与丛丘专东丂丑> 丞东丒丂丞业丐丈万
	{
		internal get { } //Length: 84
	}

	private static PetsManager() { }

	public PetsManager() { }

	public static string GetPetIdByIndex(int 七上三不万丂丑一丅) { }

	public static bool isMonitorDownloadedForPet(int 七上三不万丂丑一丅) { }

	public static bool isMonitorDownloadedForPet(string 丘且万东丕丏丑三丁) { }

	private void OnInstanceCreated() { }

	internal 丘七与丛丘专东丂丑 一丌丆下且丒七丟一(string 丘且万东丕丏丑三丁, out int 丏丛七专三丕丆世一) { }

	internal 丘七与丛丘专东丂丑 一丌丆下且丒七丟一(string 丘且万东丕丏丑三丁) { }

	internal void 丁丂丒丏丏不丒丄丄(string 丘且万东丕丏丑三丁, bool 丐下丅下上丞丝丕丅 = true) { }

	[CompilerGenerated]
	internal static void 丄万与丆丆丅丌且丄(Action<String> 丞丟丟上七丗不下丐) { }

	internal bool 丅下业专万丐丅丄丂(string 丘且万东丕丏丑三丁) { }

	[CompilerGenerated]
	internal static void 丅与丄丆丒丑世一丁(Action<业丆一不上丏丌丞丈, 丂七丙丟丛东丄丑丑> 丞丟丟上七丗不下丐) { }

	internal bool 丆丄丁一与丒业丟丅(string 丘且万东丕丏丑三丁) { }

	internal void 丈丆丝丘丙丅上东丙(int 丏丛七专三丕丆世一, int 专丌世丙一世丝丆一, int 东丟东东丟三业丟丒) { }

	internal static bool 丈丌丄业下东丞丙丛(string 丘且万东丕丏丑三丁) { }

	internal int 丈不丄丅且三下丒丅(string 丘且万东丕丏丑三丁) { }

	[CompilerGenerated]
	internal static void 丈世三丘丅丞丌丅丗(Action 丞丟丟上七丗不下丐) { }

	internal static int 上丟世丘丒丆且七业(string 丘且万东丕丏丑三丁) { }

	internal static bool 丌丗丆丞与丝七不丒(string 丘且万东丕丏丑三丁) { }

	internal void 丌东丂丙一丈丈丂丆(string 丘且万东丕丏丑三丁, string 一上世与万业专业丗) { }

	[CompilerGenerated]
	internal static void 不丏丕丐丏世七丐丁(Action<String, String> 丞丟丟上七丗不下丐) { }

	internal bool 与七丆不上上丄丗万(string 丘且万东丕丏丑三丁) { }

	[CompilerGenerated]
	internal static void 与丒丈下丞专丏丛丒(Action<String, String> 丞丟丟上七丗不下丐) { }

	internal void 丐丏三丗丄丆丌丑丅(业丆一不上丏丌丞丈 不三东世七丑不丆东, 丂七丙丟丛东丄丑丑 丑与世丈专不丕丛丞) { }

	private void 丐丒丄上三丌丄丐丅(业丆一不上丏丌丞丈 不三东世七丑不丆东, 丂七丙丟丛东丄丑丑 丑与世丈专不丕丛丞) { }

	internal static bool 丐丟丝丆世且丛不业(string 丘且万东丕丏丑三丁) { }

	internal bool 丑丕业丙丄丟丅丒上(string 丘且万东丕丏丑三丁) { }

	internal string 丒丂丒且东七丝丈东(List<String> 丁丘七下丌丗世丟丆) { }

	internal IEnumerable<String> 丒且丝丙七丞七专万() { }

	internal static void 丒丞不专丂一东丑下() { }

	[CompilerGenerated]
	internal static void 专下丄三三丛丝丈丕(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal static void 专世丌上丕丝丛丝丂(Action<业丆一不上丏丌丞丈, 丂七丙丟丛东丄丑丑> 丞丟丟上七丗不下丐) { }

	internal string 丗万三丕丟丕与丑丅() { }

	internal static string 丗丒丗三丒丙丞七丘(string 丘且万东丕丏丑三丁) { }

	private static void 丕丕丟东东丈丛上丒() { }

	[CompilerGenerated]
	internal static void 丕丙上上丟丁丐丌丝(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal static void 世一丈业丐丘丗丟东(Action<String> 丞丟丟上七丗不下丐) { }

	internal bool 世专三丝三丑与丄丛(string 丘且万东丕丏丑三丁, int 丕丁一七丞不丙世丅, 丗下丞上丞丕丒丗丒 丈丏下与丛丑丅丑专 = null) { }

	private static void 世业一丅丅且丂七且() { }

	internal Dictionary<Int32, 丘七与丛丘专东丂丑> 世丝丗下丁丗东丞丏() { }

	[CompilerGenerated]
	internal static void 业丅不且三丛且丘下(Action 丞丟丟上七丗不下丐) { }

	internal PetInfo 业丌上世丐丑且世丁(string 丘且万东丕丏丑三丁) { }

	internal int 业丒丅与丑丈丏世东(string 丘且万东丕丏丑三丁, int 丕丁一七丞不丙世丅) { }

	[CompilerGenerated]
	internal static void 业丙业丆丕丂丈丆丞(Action 丞丟丟上七丗不下丐) { }

	internal static Dictionary<String, PetInfo> 丛丂业上丈万丄丕丌() { }

	[CompilerGenerated]
	internal static void 丛不丕一业万业丝丈(Action 丞丟丟上七丗不下丐) { }

	internal string 东丌业丆丝且丘丁不(string 丘且万东丕丏丑三丁) { }

	private static void 丞与丕丟丄与丆与丞(string 丘且万东丕丏丑三丁) { }

	internal void 丟丂丆丙丛丅下丝万(EggIncubatorProgress 下万七与与丁丑一丐, Dictionary<String, Int32> 专一丗丁丙丂丈丟丑) { }

	internal static bool 丟丐与专丌丅丌丑丗(string 丘且万东丕丏丑三丁) { }

}
