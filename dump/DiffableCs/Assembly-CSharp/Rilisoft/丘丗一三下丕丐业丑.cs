namespace Rilisoft;

public class 丘丗一三下丕丐业丑 : IDisposable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<丂七丙丟丛东丄丑丑, Boolean> <>9__114_0; //Field offset: 0x8
		public static Func<OfferItem, String> <>9__121_0; //Field offset: 0x10
		public static Func<String, String, String> <>9__121_1; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool 万与丏丟下与东丘且(丂七丙丟丛东丄丑丑 ip) { }

		internal string 且上万万东丌且丑七(string current, string next) { }

		internal string 丛丈丞世丙丙丐丄丆(OfferItem i) { }

	}

	internal enum AdaptiveModuleType : int
	{
		None = 0,
		Weapons = 10,
		Details = 30,
		Royale = 40,
		Currency = 70,
		Pets = 80,
		Gadgets = 90,
	}

	internal enum OfferModule : int
	{
		None = 0,
		Tier = 10,
		EventStore = 40,
		Adaptive = 60,
		TryGun2 = 70,
		Modules = 80,
		DailyTier = 90,
		StarterPack = 100,
		Subscriptions = 110,
		Lobby = 120,
		Novice = 130,
		TierBundles = 140,
		Constructable = 150,
		Double = 160,
		Manual = 170,
		Piggy = 180,
		NoviceDouble = 190,
		Universal = 200,
	}

	internal enum TierContextType : int
	{
		None = 0,
		Looser = 10000,
		AfterTraining = 30000,
		Daily = 40000,
	}

	[CompilerGenerated]
	private sealed class 丐三且丅丆丟且且一
	{
		public string itemId; //Field offset: 0x10

		public 丐三且丅丆丟且且一() { }

		internal bool 丛丆上业丘一世且七(OfferItem i) { }

	}

	[CompilerGenerated]
	private static Action<丘丗一三下丕丐业丑> 与一东业上与丝丗七; //Field offset: 0x0
	private const float 七专下东与与丐丂丞; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<丘丗一三下丕丐业丑> 丆丗丗下丗丛丙世丙; //Field offset: 0x8
	private static readonly Dictionary<OfferModule, 丑万丑丅丑专丟世丑> 专丑丄丝丝不丝丌丒; //Field offset: 0x10
	private static Type 丄丛丄丆不丗丑丆丁; //Field offset: 0x18
	private readonly Dictionary<Type, 丐三一丗丏丆丞业丅> 丕丑丏不丅丄丟东丒; //Field offset: 0x10
	private 丑万丑丅丑专丟世丑 与丗且丐丆业丘专丒; //Field offset: 0x18
	private 与丆丌丛世不丁丄一 丄丞丂丕三丕丅东丞; //Field offset: 0x20
	private float 丞与丁丏专东丛且与; //Field offset: 0x28
	private bool 上丞丟东下世上丅上; //Field offset: 0x2C
	internal TierContextType 上丗丝上丛且且丈万; //Field offset: 0x30
	[CompilerGenerated]
	private List<OfferItem> <专下世丈丑丙丛专七>k__BackingField; //Field offset: 0x38
	private bool 丛丂三丑丑不丑与专; //Field offset: 0x40
	[CompilerGenerated]
	private OfferModule <丆丐万东东丏七上丈>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	private Nullable<AdaptiveModuleType> <丛世丞三丁专丆丟不>k__BackingField; //Field offset: 0x48
	private string 世丆丕丆世三业上丛; //Field offset: 0x50
	[CompilerGenerated]
	private OfferProgress <丘不七丛上丆丝丝丅>k__BackingField; //Field offset: 0x58
	private Coroutine 万不丝丌丘丈丈上丏; //Field offset: 0x60

	internal static event Action<丘丗一三下丕丐业丑> 丆丗丗下丗丛丙世丙
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	internal static event Action<丘丗一三下丕丐业丑> 与一东业上与丝丗七
	{
		[CompilerGenerated]
		internal add { } //Length: 257
		[CompilerGenerated]
		internal remove { } //Length: 257
	}

	internal bool 一丞丝丛东丕丞丆丅
	{
		internal get { } //Length: 164
	}

	internal bool 丁丆丑丝丒丘一丗丕
	{
		internal get { } //Length: 498
	}

	internal 且一丘七丑且丛丕一 丄一世专丆专丈业世
	{
		internal get { } //Length: 173
	}

	internal 七丈丂专丐丒丄专东 丄丗丆下丞丏业丟且
	{
		internal get { } //Length: 39
	}

	internal bool 丅万丝七与丘一丅丝
	{
		internal get { } //Length: 300
	}

	internal string 丅东丟万丛丕一丄与
	{
		internal get { } //Length: 27
	}

	internal Nullable<AdaptiveModuleType> 丆丅丐东丐东丕下丂
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	internal Nullable<TimeSpan> 丆丆丅业丘且丑丈万
	{
		internal get { } //Length: 1081
	}

	internal int 丆丐世丑一丘丙业丏
	{
		internal get { } //Length: 112
	}

	internal bool 丈丁业业万丐专东丁
	{
		internal get { } //Length: 27
	}

	internal OfferModule 上丐丅与丘业丅且丐
	{
		[CompilerGenerated]
		internal get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal bool 丌丟七上丞业丟丈三
	{
		internal get { } //Length: 57
	}

	internal Nullable<DateTime> 不三上丗丅与三丆丝
	{
		internal get { } //Length: 260
	}

	internal bool 不不专丑丞丒一丏且
	{
		internal get { } //Length: 344
	}

	internal bool 与与下丒丗丆丄丘丞
	{
		internal get { } //Length: 40
	}

	internal bool 与丝七丕丌丆一一世
	{
		internal get { } //Length: 30
	}

	private bool 丏七丞丘丞丘下上不
	{
		private get { } //Length: 77
	}

	internal string 丏丑丈丛丁丗丑丞丞
	{
		internal get { } //Length: 5
		private set { } //Length: 35
	}

	internal 与丆丌丛世不丁丄一 丒丑三一丗专丒丗与
	{
		internal get { } //Length: 5
		private set { } //Length: 531
	}

	internal 七丈丂专丐丒丄专东 丕三与下丑丒丗丐丟
	{
		internal get { } //Length: 41
	}

	internal OfferProgress 世丙丂业丁丈丘丘丅
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal bool 丙丝丁丒万与东丈丟
	{
		internal get { } //Length: 391
	}

	internal bool 业丑业丟专丈丑丘丅
	{
		internal get { } //Length: 223
	}

	internal int 丛丘不丑下丁丁丌丐
	{
		internal get { } //Length: 149
	}

	internal long 东丂与丘万丗丘万丁
	{
		internal get { } //Length: 369
	}

	internal bool 东且丏丂丑万丐丏丅
	{
		internal get { } //Length: 391
	}

	private List<OfferItem> 丝丕丈且世丂丕业东
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal bool 丟一专一丁世丑丌万
	{
		internal get { } //Length: 100
	}

	internal int 丟丗丁七丘世一七与
	{
		internal get { } //Length: 26
	}

	internal List<OfferItem> 丟丘丅丒丈丘东与丝
	{
		internal get { } //Length: 128
	}

	private static 丘丗一三下丕丐业丑() { }

	internal 丘丗一三下丕丐业丑() { }

	internal 丘丗一三下丕丐业丑(OfferModule 专万丁丌且丌万丟丘, 与丆丌丛世不丁丄一 丗不专下丒丗丞丝丄, OfferProgress 丈丟丌丞丕丛东丛丄, Nullable<AdaptiveModuleType> 丙且世丛丛丁丐丁不 = null, string 世丐丗丙丙丒丒丏丄 = null) { }

	public override void Dispose() { }

	public virtual string ToString() { }

	internal bool 一七专丛万丆下且丂() { }

	private void 一万丁丝丌丁不丙业() { }

	internal Nullable<TimeSpan> 一三七上三与万丒丛() { }

	private void 一丛丕丆丁上丆丑世() { }

	[CompilerGenerated]
	internal static void 丂万与丐丌丕三三丈(Action<丘丗一三下丕丐业丑> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal Nullable<AdaptiveModuleType> 丂与丙丕丙上一丌丄() { }

	internal string 七丄丑丏丌与丌丟与() { }

	[CompilerGenerated]
	internal static void 丄下丂丂丐且丁丙丘(Action<丘丗一三下丕丐业丑> 丞丟丟上七丗不下丐) { }

	internal bool 丅丘世丒三东丈丄丗(string 丟东不万上不丌丆且) { }

	internal bool 丅丘世丒三东丈丄丗(OfferItem 世丅丐丆丘业丂丒丂) { }

	internal bool 丆丁业专丒业不东业() { }

	[CompilerGenerated]
	internal OfferModule 丆丄丟丁与七丐丏丆() { }

	internal 与丆丌丛世不丁丄一 万丁丅下三东丈东丗() { }

	internal void 万不丙下丄丒专丘丈() { }

	internal bool 万丐下世丗丘世丑丆() { }

	internal int 万丒不丘丗丑上业丈() { }

	[CompilerGenerated]
	private void 丈丒丑丟丏丏丏业丟(OfferProgress 丞丟丟上七丗不下丐) { }

	internal bool 丈丙丞丙丁丁丆丟丐(bool 丏丏三业丐七上丒丒 = true) { }

	internal bool 丈业丘万且丂世丄丟() { }

	internal string 三专丟丝丝上丞丂丏() { }

	[CompilerGenerated]
	private void 下丁丘业上丏丐万丟(List<OfferItem> 丞丟丟上七丗不下丐) { }

	internal int 下不丕丈不丆上丌丈() { }

	internal bool 下丕与丏且丁下丝世() { }

	internal string 丌丏丐世业丆丒丘世() { }

	private void 丌丒丄且丟下下专丏() { }

	internal void 不丂丙丒东东世丈丟() { }

	internal 七丈丂专丐丒丄专东 不丅丛七与丛丟七七() { }

	internal 丘丗一三下丕丐业丑 不丆与丅丟丑七下丝(OfferModule 世丂丛丂世上丂丂丂, 与丆丌丛世不丁丄一 丗不专下丒丗丞丝丄, OfferProgress 丈丟丌丞丕丛东丛丄, Nullable<AdaptiveModuleType> 丙且世丛丛丁丐丁不 = null, string 世丐丗丙丙丒丒丏丄 = null) { }

	private void 不三丌且专丅丟丐丑(与丆丌丛世不丁丄一 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private void 不丒与丁业丛东丏丞(Nullable<AdaptiveModuleType> 丞丟丟上七丗不下丐) { }

	internal bool 不丘丟万丈三与且上() { }

	internal Nullable<DateTime> 不丟七三下与丁丑丐() { }

	internal List<OfferItem> 与丄丟丙丙丛丄三丞() { }

	internal bool 丐丐丙丅丏丈丗丄不() { }

	[CompilerGenerated]
	private List<OfferItem> 丐业丒不丟丐业上丙() { }

	internal bool 丑丙下丛与丑丝丕丌() { }

	internal bool 丒丅丑世丑专三不丒() { }

	internal string 丒丘丏三业七三丄丘() { }

	internal int 专丞丐业丛丈丌东万() { }

	internal ICollection<OfferItem> 丗专丞丌丘不丟万一() { }

	[CompilerGenerated]
	internal static void 丗丝丛一丕一丑且业(Action<丘丗一三下丕丐业丑> 丞丟丟上七丗不下丐) { }

	internal 丄业丄丑且丗丙上与 且万丁丐上丞丅丂丁() { }

	internal decimal 且丒丂丟丏丛丒丂丝() { }

	internal void 丕七世东丌上不专不(与丆丌丛世不丁丄一 丗不专下丒丗丞丝丄) { }

	[CompilerGenerated]
	internal static void 丕七世东世万丛丞万(Action<丘丗一三下丕丐业丑> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private void 丕万丙下丄丆业丌丈(OfferModule 丞丟丟上七丗不下丐) { }

	internal 丈专丅一与丘七丕业 丕上丏丆一一丛丞丈() { }

	internal bool 丕丏丏丝上丒丐丞丘() { }

	private void 世三丅万丄丙万丒丏(string 丞丟丟上七丗不下丐) { }

	internal bool 丘丁丞不一丆丏丅与() { }

	internal 七丈丂专丐丒丄专东 丘丅丗丟三丕丙七丌() { }

	internal decimal 丘东丟东丏丞丙不上(int 丗下丁三丐万丅下丈 = 1) { }

	[CompilerGenerated]
	internal OfferProgress 丙丟世专专丌不丁业() { }

	private void 丙丟丞东万与丑丄且() { }

	private static 丑万丑丅丑专丟世丑 业丘万万七世一丑专(OfferModule 上丕下丗三丝且不丆, Type 万丆一丁丂丟世丅不) { }

	internal T 丛丅丁丂世一丅丅下() { }

	internal bool 丛东丘丆与丛丏丏七() { }

	internal long 东一东丕下丘七丆丐() { }

	internal Dictionary<String, Object> 丝丕丑丗不专不丐丈() { }

	private bool 丞丅丂业丌不丏丘业() { }

	internal List<OfferItem> 丞不不世万不丁不万() { }

	internal decimal 丞丑丛丞丟丝丞丘不() { }

	internal 且一丘七丑且丛丕一 丞专丞丝丈丆三业丆() { }

	internal decimal 丟丌三丁丟上一丘丅() { }

	internal void 丟与丘丝世丏丅且与() { }

	internal static string 丟丗丗丑丐丕丙丁专(decimal 三丏丒三七下丈丕专, bool 世一上一丗丛不上丗 = true) { }

	internal string 丟丗丗丑丐丕丙丁专() { }

}
