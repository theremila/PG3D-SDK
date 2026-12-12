namespace PGCompany.DataObjects;

[一七七丙丕丘丏东下(ConfigId::RegularTasksB (212), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
[一七七丙丕丘丏东下(ConfigId::RegularTasks (196), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal sealed class 丏万一丞不且上丙丝
{
	public sealed class 丄三丑丝上丂且与丟
	{
		[JsonProperty("i")]
		internal 丑丑丗丂丝丗丕三专 Id; //Field offset: 0x10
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
		internal 万丕丁世专三七丑下 TransitionSettings; //Field offset: 0x38

		public 丄三丑丝上丂且与丟() { }

	}

	public sealed class 丄丙丄丅丄丅丏且上
	{
		[JsonProperty("eg", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 ExpressionGroup; //Field offset: 0x10
		[JsonProperty("ex", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Expression; //Field offset: 0x18

		public 丄丙丄丅丄丅丏且上() { }

	}

	public sealed class 丅丟与丝一丂丆一丂
	{
		[JsonProperty("sd", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal DateTime StartDate; //Field offset: 0x10
		[JsonProperty("rdc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 RefreshDayCount; //Field offset: 0x18

		public 丅丟与丝一丂丆一丂() { }

	}

	public sealed class 丆丛丏且且一丅东与
	{
		[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 Complexity; //Field offset: 0x10
		[JsonProperty("i", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 Index; //Field offset: 0x18
		[JsonProperty("ti", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 TaskId; //Field offset: 0x20
		[JsonProperty("rc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal IntInterval RangeCount; //Field offset: 0x28
		[JsonProperty(PropertyName = "r", ItemConverterType = typeof(丏丝且三与东丆丏万), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<上丕丂业丈丐七丆上> Rewards; //Field offset: 0x30
		[JsonProperty("g", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 Group; //Field offset: 0x38
		[JsonProperty("eg", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 ExpressionGroup; //Field offset: 0x40

		public 丆丛丏且且一丅东与() { }

	}

	public sealed class 专不东丝下丆丂丗三
	{
		[JsonProperty("t")]
		internal 丆丈万丐丟丞丕丆丈 Type; //Field offset: 0x10
		[JsonProperty(PropertyName = "r", ItemConverterType = typeof(丏丝且三与东丆丏万), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<上丕丂业丈丐七丆上> Rewards; //Field offset: 0x18
		[JsonProperty("eg", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Expression; //Field offset: 0x20

		public 专不东丝下丆丂丗三() { }

	}

	public sealed class 丙丙丆丝不丝且业东
	{
		[JsonProperty("atc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 AdsTaskNeededCount; //Field offset: 0x10
		[JsonProperty("rt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string RefreshTime; //Field offset: 0x18

		public 丙丙丆丝不丝且业东() { }

	}

	[JsonProperty("ts", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丄三丑丝上丂且与丟> BaseTaskSettings; //Field offset: 0x10
	[JsonProperty("rts", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丙丙丆丝不丝且业东 DailyTasksCommonSetting; //Field offset: 0x18
	[JsonProperty("dc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丑丑丗丂丝丗丕三专> DailyTasksDaysCount; //Field offset: 0x20
	[JsonProperty("dsr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<专不东丝下丆丂丗三> DailyTaskStaticRewardSettings; //Field offset: 0x28
	[JsonProperty("dt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丆丛丏且且一丅东与> DailyTaskSettings; //Field offset: 0x30
	[JsonProperty("eg", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丄丙丄丅丄丅丏且上> DailyExpressionGroupSettings; //Field offset: 0x38
	[JsonProperty("wts", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丟与丝一丂丆一丂 WeeklyTasksCommonSetting; //Field offset: 0x40
	[JsonProperty("wdc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丑丑丗丂丝丗丕三专> WeeklyTasksDaysCount; //Field offset: 0x48
	[JsonProperty("wsr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<专不东丝下丆丂丗三> WeeklyTaskStaticRewardSettings; //Field offset: 0x50
	[JsonProperty("wdt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丆丛丏且且一丅东与> WeeklyTaskSettings; //Field offset: 0x58
	[JsonProperty("weg", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丄丙丄丅丄丅丏且上> WeeklyExpressionGroupSettings; //Field offset: 0x60

	public 丏万一丞不且上丙丝() { }

}
