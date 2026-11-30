namespace PGCompany.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::RegularTasksB (212), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
[丑丗丐丈下丂丑丕与(ConfigId::RegularTasks (196), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal sealed class 不一丕与专丛万丘丏
{
	public sealed class 丈不丑东丂丌下丅一
	{
		[JsonProperty("atc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 AdsTaskNeededCount; //Field offset: 0x10
		[JsonProperty("rt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string RefreshTime; //Field offset: 0x18

		public 丈不丑东丂丌下丅一() { }

	}

	public sealed class 丌丗东丕与丒丟七丐
	{
		[JsonProperty("i")]
		internal 丁丕三丟业丟七专不 Id; //Field offset: 0x10
		[DefaultValue(null)]
		[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Title; //Field offset: 0x18
		[DefaultValue(null)]
		[JsonProperty("d", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Description; //Field offset: 0x20
		[JsonProperty("tx", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Texture; //Field offset: 0x28
		[JsonProperty("as", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal GameTaskActionSettings ActionSettings; //Field offset: 0x30
		[JsonProperty("ts", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 业丌丛丑丆三丁丙一 TransitionSettings; //Field offset: 0x38

		public 丌丗东丕与丒丟七丐() { }

	}

	public sealed class 丏下业丒丌丄丒万丌
	{
		[JsonProperty("eg", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 ExpressionGroup; //Field offset: 0x10
		[JsonProperty("ex", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Expression; //Field offset: 0x18

		public 丏下业丒丌丄丒万丌() { }

	}

	public sealed class 丒东丘丁丁东丁七丁
	{
		[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 Complexity; //Field offset: 0x10
		[JsonProperty("i", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 Index; //Field offset: 0x18
		[JsonProperty("ti", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 TaskId; //Field offset: 0x20
		[JsonProperty("rc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal IntInterval RangeCount; //Field offset: 0x28
		[JsonProperty(PropertyName = "r", ItemConverterType = typeof(丒丒丙丘七不东丞丏), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丂七丙丟丛东丄丑丑> Rewards; //Field offset: 0x30
		[JsonProperty("g", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 Group; //Field offset: 0x38
		[JsonProperty("eg", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 ExpressionGroup; //Field offset: 0x40

		public 丒东丘丁丁东丁七丁() { }

	}

	public sealed class 丗丒与丛业丞业丏不
	{
		[JsonProperty("t")]
		internal 丙丟下丈丄东与丛万 Type; //Field offset: 0x10
		[JsonProperty(PropertyName = "r", ItemConverterType = typeof(丒丒丙丘七不东丞丏), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丂七丙丟丛东丄丑丑> Rewards; //Field offset: 0x18
		[JsonProperty("eg", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Expression; //Field offset: 0x20

		public 丗丒与丛业丞业丏不() { }

	}

	public sealed class 东万东丛七丞不上丅
	{
		[JsonProperty("sd", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal DateTime StartDate; //Field offset: 0x10
		[JsonProperty("rdc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 RefreshDayCount; //Field offset: 0x18

		public 东万东丛七丞不上丅() { }

	}

	[JsonProperty("ts", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丌丗东丕与丒丟七丐> BaseTaskSettings; //Field offset: 0x10
	[JsonProperty("rts", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丈不丑东丂丌下丅一 DailyTasksCommonSetting; //Field offset: 0x18
	[JsonProperty("dc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丁丕三丟业丟七专不> DailyTasksDaysCount; //Field offset: 0x20
	[JsonProperty("dsr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丗丒与丛业丞业丏不> DailyTaskStaticRewardSettings; //Field offset: 0x28
	[JsonProperty("dt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丒东丘丁丁东丁七丁> DailyTaskSettings; //Field offset: 0x30
	[JsonProperty("eg", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丏下业丒丌丄丒万丌> DailyExpressionGroupSettings; //Field offset: 0x38
	[JsonProperty("wts", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 东万东丛七丞不上丅 WeeklyTasksCommonSetting; //Field offset: 0x40
	[JsonProperty("wdc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丁丕三丟业丟七专不> WeeklyTasksDaysCount; //Field offset: 0x48
	[JsonProperty("wsr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丗丒与丛业丞业丏不> WeeklyTaskStaticRewardSettings; //Field offset: 0x50
	[JsonProperty("wdt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丒东丘丁丁东丁七丁> WeeklyTaskSettings; //Field offset: 0x58
	[JsonProperty("weg", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丏下业丒丌丄丒万丌> WeeklyExpressionGroupSettings; //Field offset: 0x60

	public 不一丕与专丛万丘丏() { }

}
