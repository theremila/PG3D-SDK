namespace PGCompany;

internal class 丂丗丑专丆下七丕丞
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<丁不上丒丝丏东丈丅, ItemRecord> <>9__8_0; //Field offset: 0x8
		public static Func<ItemRecord, Boolean> <>9__8_1; //Field offset: 0x10
		public static Func<KeyValuePair`2<CategoryNames, Single>, Single> <>9__8_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal float 丂且三不上丏丞与丄(KeyValuePair<CategoryNames, Single> kv) { }

		internal bool 三丐丅丄不一业专三(ItemRecord w) { }

		internal ItemRecord 不世专万业丏丁丌丑(丁不上丒丝丏东丈丅 w) { }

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
		internal 一丑下丘丙七丝专丝 RandomType; //Field offset: 0x1C
		[JsonProperty("m_up")]
		internal int ModuleUp; //Field offset: 0x20
		[JsonConverter(typeof(StringEnumConverter))]
		[JsonProperty("cat")]
		internal 一丗丝丏与下丅上丝 Category; //Field offset: 0x24

		public GenerationRule() { }

	}

	public enum 一丑下丘丙七丝专丝 : int
	{
		none = 0,
		element = 1,
		all = 2,
	}

	public enum 一丗丝丏与下丅上丝 : int
	{
		none = 0,
		gun_any_category = 1,
		gun_favorite_1 = 2,
		gun_favorite_2 = 3,
		armor = 4,
		craft_currency = 5,
		coins = 6,
	}

	[CompilerGenerated]
	private sealed class 七丛专业丗丝一三且
	{
		public List<ModuleType> result; //Field offset: 0x10

		public 七丛专业丗丝一三且() { }

		internal void 丆且丝东丗丑专丞丞(ModuleType t) { }

	}

	[CompilerGenerated]
	private sealed class 专丟丂丛世上丒丈丗
	{
		public List<ModuleCategory> possibleModuleCategoryes; //Field offset: 0x10
		public List<ModuleType> possibleTypes; //Field offset: 0x18

		public 专丟丂丛世上丒丈丗() { }

		internal bool 三专且丝七世且丐丝(ModuleData m) { }

	}

	private static bool 丟丐丌世丕业丘丗世; //Field offset: 0x0
	private static bool 与世且丈丁丝丁丏丁; //Field offset: 0x1
	private static List<KeyValuePair`2<CategoryNames, Single>> 丂丗业丕丅三且丄东; //Field offset: 0x8

	private static 丂丗丑专丆下七丕丞() { }

	public 丂丗丑专丆下七丕丞() { }

	private static List<ModuleType> 丅专万丒丗万上三丌(一丑下丘丙七丝专丝 上东丐世丕且丙丁丘) { }

	internal static List<OfferItem> 三三专丌丁丅丒丑且(GenerationPropertyes 丁下世丛丘丘丌丞丐, List<ModuleData> 丏七与丛丞不丞且丛) { }

	private static List<OfferItem> 丏不业丌丕下丗丕业(GenerationRule 不丑业上丙丁丈丏丝, List<ModuleData> 丏七与丛丞不丞且丛) { }

	private static List<OfferItem> 丕丟丝丙世三丈三丗(GenerationPropertyes 丁下世丛丘丘丌丞丐, List<ModuleData> 丏七与丛丞不丞且丛) { }

	internal static List<KeyValuePair`2<CategoryNames, Single>> 业万东不三丛丙东丅() { }

	private static List<ModuleCategory> 东与一业东丂丂丄丟(一丗丝丏与下丅上丝 丄东三世专丁东丄丌) { }

}
