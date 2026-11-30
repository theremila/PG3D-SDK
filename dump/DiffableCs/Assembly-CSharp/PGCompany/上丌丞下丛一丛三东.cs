namespace PGCompany;

[丑丗丐丈下丂丑丕与(ConfigId::ClanWarV2Even (165), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
[丑丗丐丈下丂丑丕与(ConfigId::ClanWarV2Odd (166), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal sealed class 上丌丞下丛一丛三东 : 东一丙丑上下不丆丅
{
	public class 丁丏丗专丐丗丌且丘
	{
		[JsonConverter(typeof(东丝丛丞丄万丒丒下))]
		[JsonProperty("d")]
		internal 丛专丛丐丒丝丛三一 Division; //Field offset: 0x10
		[JsonProperty("sp")]
		internal 丁丕三丟业丟七专不 StartPoints; //Field offset: 0x14
		[JsonProperty("psl")]
		internal 丁丕三丟业丟七专不 PointsStealLimit; //Field offset: 0x1C
		[JsonProperty("f")]
		internal 丁丕三丟业丟七专不 Fuel; //Field offset: 0x24
		[JsonProperty("psp")]
		internal List<丁丕三丟业丟七专不> PointsStealByPlace; //Field offset: 0x30
		[JsonProperty("srp")]
		internal List<丁丕三丟业丟七专不> SilverRewardByPlace; //Field offset: 0x38

		public 丁丏丗专丐丗丌且丘() { }

	}

	public class 丏一万世丙丙丘七万
	{
		[JsonProperty("i")]
		internal 丁丕三丟业丟七专不 Id; //Field offset: 0x10
		[JsonProperty("tx")]
		internal string Texture; //Field offset: 0x18
		[JsonProperty("d")]
		internal string Description; //Field offset: 0x20
		[JsonProperty("as")]
		internal GameTaskActionSettings ActionSettings; //Field offset: 0x28
		[JsonProperty("sp")]
		internal bool ShowProgress; //Field offset: 0x30
		[JsonProperty("ra")]
		internal bool IsRandomAvailable; //Field offset: 0x31
		[JsonProperty("sa")]
		internal bool IsSquadAvailable; //Field offset: 0x32

		public 丏一万世丙丙丘七万() { }

	}

	public class 丒东丘丁丁东丁七丁
	{
		[JsonProperty("i")]
		internal 丁丕三丟业丟七专不 Index; //Field offset: 0x10
		[JsonConverter(typeof(东丝丛丞丄万丒丒下))]
		[JsonProperty("t")]
		internal 丞东专下丕七业丂丁 Type; //Field offset: 0x18
		[JsonConverter(typeof(东丝丛丞丄万丒丒下))]
		[JsonProperty("c")]
		internal 丄丌丌上与丈东丞上 Complexity; //Field offset: 0x1C
		[JsonProperty("ti")]
		internal 丁丕三丟业丟七专不 TaskId; //Field offset: 0x20
		[JsonProperty("p")]
		internal 丁丕三丟业丟七专不 Points; //Field offset: 0x28

		public 丒东丘丁丁东丁七丁() { }

	}

	public class 专三上丄丌一丗丕丆
	{
		[JsonProperty("i")]
		internal 丁丕三丟业丟七专不 Id; //Field offset: 0x10
		[JsonConverter(typeof(东丝丛丞丄万丒丒下))]
		[JsonProperty("t")]
		internal 不丗与上丘一丗世丝 Type; //Field offset: 0x18
		[JsonConverter(typeof(丅世丂丁万丁万丟丘))]
		[JsonProperty("sd")]
		internal 丁丕三丟业丟七专不 StartDay; //Field offset: 0x1C
		[JsonProperty("st")]
		internal string StartTime; //Field offset: 0x28
		[JsonConverter(typeof(丅世丂丁万丁万丟丘))]
		[JsonProperty("ed")]
		internal 丁丕三丟业丟七专不 EndDay; //Field offset: 0x30
		[JsonProperty("et")]
		internal string EndTime; //Field offset: 0x38

		public 专三上丄丌一丗丕丆() { }

	}

	public class 业丟丂七丐丘丐丕丁
	{
		[JsonConverter(typeof(东丝丛丞丄万丒丒下))]
		[JsonProperty("d")]
		internal 丛专丛丐丒丝丛三一 Division; //Field offset: 0x10
		[JsonConverter(typeof(东丝丛丞丄万丒丒下))]
		[JsonProperty("t")]
		internal 丞东专下丕七业丂丁 Type; //Field offset: 0x14
		[JsonConverter(typeof(东丝丛丞丄万丒丒下))]
		[JsonProperty("c")]
		internal 丄丌丌上与丈东丞上 Complexity; //Field offset: 0x18
		[JsonProperty("tc")]
		internal 丁丕三丟业丟七专不 TaskCount; //Field offset: 0x1C
		[JsonProperty("r", ItemConverterType = typeof(丒丒丙丘七不东丞丏))]
		internal List<丂七丙丟丛东丄丑丑> Rewards; //Field offset: 0x28

		public 业丟丂七丐丘丐丕丁() { }

	}

	public class 丛丄下丞不一丗丞丅
	{
		[JsonProperty("i")]
		internal IntInterval Interval; //Field offset: 0x10
		[JsonProperty("t")]
		internal List<丂七丙丟丛东丄丑丑> Tribute; //Field offset: 0x18

		public 丛丄下丞不一丗丞丅() { }

	}

	public class 丟丕业一丈与丌丘一
	{
		[JsonProperty("e")]
		internal bool IsEnable; //Field offset: 0x10
		[JsonProperty("sd")]
		internal DateTime StartDate; //Field offset: 0x18
		[JsonProperty("ed")]
		internal DateTime EndDate; //Field offset: 0x20
		[JsonConverter(typeof(丛丗丗丌丞世丂丘业))]
		[JsonProperty("trc")]
		internal 丁丕三丟业丟七专不 TimeToRegClose; //Field offset: 0x28
		[JsonProperty("mprw")]
		internal 丁丕三丟业丟七专不 MinPointsForReward; //Field offset: 0x30
		[JsonConverter(typeof(丛丗丗丌丞世丂丘业))]
		[JsonProperty("tr")]
		internal 丁丕三丟业丟七专不 TimeRepeat; //Field offset: 0x38
		[JsonProperty("mprg")]
		internal 丁丕三丟业丟七专不 MinPlayersForRegistration; //Field offset: 0x40
		[JsonConverter(typeof(丛丗丗丌丞世丂丘业))]
		[JsonProperty("tt")]
		internal 丁丕三丟业丟七专不 TributeTime; //Field offset: 0x48
		[JsonConverter(typeof(丛丗丗丌丞世丂丘业))]
		[JsonProperty("trt")]
		internal 丁丕三丟业丟七专不 TributeRewardTime; //Field offset: 0x50
		[JsonConverter(typeof(丛丗丗丌丞世丂丘业))]
		[JsonProperty("drg")]
		internal 丁丕三丟业丟七专不 DelayRefreshGoblin; //Field offset: 0x58
		[JsonConverter(typeof(丛丗丗丌丞世丂丘业))]
		[JsonProperty("rtrg")]
		internal 丁丕三丟业丟七专不 RepeatTimeRefreshGoblin; //Field offset: 0x60
		[JsonProperty("tw")]
		internal bool TechWorks; //Field offset: 0x68
		[JsonConverter(typeof(丛丗丗丌丞世丂丘业))]
		[JsonProperty("wrt")]
		internal int WarRepeatTime; //Field offset: 0x6C

		public 丟丕业一丈与丌丘一() { }

	}

	[JsonProperty("cs")]
	internal 丟丕业一丈与丌丘一 CommonSettings; //Field offset: 0x10
	[JsonProperty("bt")]
	internal List<丏一万世丙丙丘七万> BaseTaskSettings; //Field offset: 0x18
	[JsonProperty("pt")]
	internal List<丒东丘丁丁东丁七丁> PersonalTaskSettings; //Field offset: 0x20
	[JsonProperty("ct")]
	internal List<丒东丘丁丁东丁七丁> ClanTaskSettings; //Field offset: 0x28
	[JsonProperty("es")]
	internal List<专三上丄丌一丗丕丆> EventSettings; //Field offset: 0x30
	[JsonProperty("frs")]
	internal List<丁丏丗专丐丗丌且丘> EventFortRaidSettings; //Field offset: 0x38
	[JsonProperty("tas")]
	internal List<业丟丂七丐丘丐丕丁> TaskAdditionalSettings; //Field offset: 0x40
	[JsonProperty("rws")]
	internal List<List`1<List`1<丂七丙丟丛东丄丑丑>>> DivisionRewards; //Field offset: 0x48
	[JsonProperty("dvs")]
	internal List<List`1<Int32>> DivisionUps; //Field offset: 0x50
	[JsonProperty("dhv")]
	internal List<List`1<Int32>> DivisionHaxPoints; //Field offset: 0x58
	[JsonProperty("dht")]
	internal List<List`1<丛丄下丞不一丗丞丅>> DivisionHaxTribute; //Field offset: 0x60

	public 上丌丞下丛一丛三东() { }

	public override List<List`1<List`1<丂七丙丟丛东丄丑丑>>> 丁丂丙丞丈七专业丞() { }

	public override int 不丐丈丟不丝丙一丞() { }

	public override List<List`1<Int32>> 丗丑与丑世丛七下丈() { }

	public override int 丙丏丝且丑丟一一世() { }

	public override int 丛专丝丘丂丑业丘丏() { }

}
