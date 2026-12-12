namespace PGCompany;

internal class 上丈世丂东万丕丐丐
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<三东不丁丟丛专一丝, ItemRecord> <>9__8_0; //Field offset: 0x8
		public static Func<ItemRecord, Boolean> <>9__8_1; //Field offset: 0x10
		public static Func<KeyValuePair`2<CategoryNames, Single>, Single> <>9__8_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal float 与丁专专丂丙丈丁丄(KeyValuePair<CategoryNames, Single> kv) { }

		internal ItemRecord 专业丛丏下丐丙丝东(三东不丁丟丛专一丝 w) { }

		internal bool 丘丄不一丆丝丅世与(ItemRecord w) { }

	}

	public class GenerationPropertyes
	{
		[JsonProperty("rules")]
		internal List<GenerationRule> Rules; //Field offset: 0x10

		public GenerationPropertyes() { }

	}

	public class GenerationRule
	{
		[JsonProperty("ls")]
		internal int FromLevel; //Field offset: 0x10
		[JsonProperty("le")]
		internal int ToLevel; //Field offset: 0x14
		[JsonProperty("m_c")]
		internal int Count; //Field offset: 0x18
		[JsonConverter(typeof(StringEnumConverter))]
		[JsonProperty("m_t")]
		internal 丁一丛世丝东下丗下 RandomType; //Field offset: 0x1C
		[JsonProperty("m_up")]
		internal int ModuleUp; //Field offset: 0x20
		[JsonConverter(typeof(StringEnumConverter))]
		[JsonProperty("cat")]
		internal 且上丈世丕且下业且 Category; //Field offset: 0x24

		public GenerationRule() { }

	}

	public enum 丁一丛世丝东下丗下 : int
	{
		none = 0,
		element = 1,
		all = 2,
	}

	[CompilerGenerated]
	private sealed class 丆世丂丒东丙丙上丄
	{
		public List<ModuleType> result; //Field offset: 0x10

		public 丆世丂丒东丙丙上丄() { }

		internal void 丟三丆三上丗专一三(ModuleType t) { }

	}

	[CompilerGenerated]
	private sealed class 下丌丒三丗万万丈丅
	{
		public List<ModuleCategory> possibleModuleCategoryes; //Field offset: 0x10
		public List<ModuleType> possibleTypes; //Field offset: 0x18

		public 下丌丒三丗万万丈丅() { }

		internal bool 丞丕不业丈丒东三万(ModuleData m) { }

	}

	public enum 且上丈世丕且下业且 : int
	{
		none = 0,
		gun_any_category = 1,
		gun_favorite_1 = 2,
		gun_favorite_2 = 3,
		armor = 4,
		craft_currency = 5,
		coins = 6,
	}

	private static bool 三丐丞丏东丟丕丝下; //Field offset: 0x0
	private static bool 丅业丁下丛万业丈丅; //Field offset: 0x1
	private static List<KeyValuePair`2<CategoryNames, Single>> 丌与世世丗丒丆且业; //Field offset: 0x8

	private static 上丈世丂东万丕丐丐() { }

	public 上丈世丂东万丕丐丐() { }

	private static List<ModuleType> 丂与丅丈不且丄丟丙(丁一丛世丝东下丗下 下丘专上与东丐世丛) { }

	internal static List<KeyValuePair`2<CategoryNames, Single>> 上丒丑丈丛丛丙丏三() { }

	private static List<OfferItem> 丌丂一丑丛丁专丒且(GenerationRule 与丒丅丆丟一丞丛上, List<ModuleData> 上丂丂丒丘一丌丛丄) { }

	internal static List<OfferItem> 与丛丗三下丏丁丏丝(GenerationPropertyes 专不丐丅丆丄与丐与, List<ModuleData> 上丂丂丒丘一丌丛丄) { }

	private static List<OfferItem> 业万丑三丌丙丁丝丏(GenerationPropertyes 专不丐丅丆丄与丐与, List<ModuleData> 上丂丂丒丘一丌丛丄) { }

	private static List<ModuleCategory> 丟世丟丛下丝业丛丌(且上丈世丕且下业且 丘且丆上东丏万丘七) { }

}
