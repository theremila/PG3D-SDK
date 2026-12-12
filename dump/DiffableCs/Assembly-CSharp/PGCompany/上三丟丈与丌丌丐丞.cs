namespace PGCompany;

[一七七丙丕丘丏东下(ConfigId::ClanWarV2Odd (166), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
[一七七丙丕丘丏东下(ConfigId::ClanWarV2Even (165), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal sealed class 上三丟丈与丌丌丐丞 : 丁丕上世丂丅丞与丝
{
	public class 丁上下万下七万上不
	{
		[JsonConverter(typeof(专丙丄丕丆万丕专丟))]
		[JsonProperty("d")]
		internal 与丟专丟丑丘丂上丆 Division; //Field offset: 0x10
		[JsonProperty("sp")]
		internal 丑丑丗丂丝丗丕三专 StartPoints; //Field offset: 0x14
		[JsonProperty("psl")]
		internal 丑丑丗丂丝丗丕三专 PointsStealLimit; //Field offset: 0x1C
		[JsonProperty("f")]
		internal 丑丑丗丂丝丗丕三专 Fuel; //Field offset: 0x24
		[JsonProperty("psp")]
		internal List<丑丑丗丂丝丗丕三专> PointsStealByPlace; //Field offset: 0x30
		[JsonProperty("srp")]
		internal List<丑丑丗丂丝丗丕三专> SilverRewardByPlace; //Field offset: 0x38

		public 丁上下万下七万上不() { }

	}

	public class 丅丏丑且万丝丌丈丑
	{
		[JsonConverter(typeof(专丙丄丕丆万丕专丟))]
		[JsonProperty("d")]
		internal 与丟专丟丑丘丂上丆 Division; //Field offset: 0x10
		[JsonConverter(typeof(专丙丄丕丆万丕专丟))]
		[JsonProperty("t")]
		internal 丐丛七万东丐丝下丅 Type; //Field offset: 0x14
		[JsonConverter(typeof(专丙丄丕丆万丕专丟))]
		[JsonProperty("c")]
		internal 丁丈丂且丕丗丅丌丌 Complexity; //Field offset: 0x18
		[JsonProperty("tc")]
		internal 丑丑丗丂丝丗丕三专 TaskCount; //Field offset: 0x1C
		[JsonProperty("r", ItemConverterType = typeof(丏丝且三与东丆丏万))]
		internal List<上丕丂业丈丐七丆上> Rewards; //Field offset: 0x28

		public 丅丏丑且万丝丌丈丑() { }

	}

	public class 丆丛丏且且一丅东与
	{
		[JsonProperty("i")]
		internal 丑丑丗丂丝丗丕三专 Index; //Field offset: 0x10
		[JsonConverter(typeof(专丙丄丕丆万丕专丟))]
		[JsonProperty("t")]
		internal 丐丛七万东丐丝下丅 Type; //Field offset: 0x18
		[JsonConverter(typeof(专丙丄丕丆万丕专丟))]
		[JsonProperty("c")]
		internal 丁丈丂且丕丗丅丌丌 Complexity; //Field offset: 0x1C
		[JsonProperty("ti")]
		internal 丑丑丗丂丝丗丕三专 TaskId; //Field offset: 0x20
		[JsonProperty("p")]
		internal 丑丑丗丂丝丗丕三专 Points; //Field offset: 0x28

		public 丆丛丏且且一丅东与() { }

	}

	public class 三丞万下万丘三一丈
	{
		[JsonProperty("i")]
		internal IntInterval Interval; //Field offset: 0x10
		[JsonProperty("t")]
		internal List<上丕丂业丈丐七丆上> Tribute; //Field offset: 0x18

		public 三丞万下万丘三一丈() { }

	}

	public class 丌丂与丐丝下丗一不
	{
		[JsonProperty("e")]
		internal bool IsEnable; //Field offset: 0x10
		[JsonProperty("sd")]
		internal DateTime StartDate; //Field offset: 0x18
		[JsonProperty("ed")]
		internal DateTime EndDate; //Field offset: 0x20
		[JsonConverter(typeof(一丂丗万丗丅丈丘丈))]
		[JsonProperty("trc")]
		internal 丑丑丗丂丝丗丕三专 TimeToRegClose; //Field offset: 0x28
		[JsonProperty("mprw")]
		internal 丑丑丗丂丝丗丕三专 MinPointsForReward; //Field offset: 0x30
		[JsonConverter(typeof(一丂丗万丗丅丈丘丈))]
		[JsonProperty("tr")]
		internal 丑丑丗丂丝丗丕三专 TimeRepeat; //Field offset: 0x38
		[JsonProperty("mprg")]
		internal 丑丑丗丂丝丗丕三专 MinPlayersForRegistration; //Field offset: 0x40
		[JsonConverter(typeof(一丂丗万丗丅丈丘丈))]
		[JsonProperty("tt")]
		internal 丑丑丗丂丝丗丕三专 TributeTime; //Field offset: 0x48
		[JsonConverter(typeof(一丂丗万丗丅丈丘丈))]
		[JsonProperty("trt")]
		internal 丑丑丗丂丝丗丕三专 TributeRewardTime; //Field offset: 0x50
		[JsonConverter(typeof(一丂丗万丗丅丈丘丈))]
		[JsonProperty("drg")]
		internal 丑丑丗丂丝丗丕三专 DelayRefreshGoblin; //Field offset: 0x58
		[JsonConverter(typeof(一丂丗万丗丅丈丘丈))]
		[JsonProperty("rtrg")]
		internal 丑丑丗丂丝丗丕三专 RepeatTimeRefreshGoblin; //Field offset: 0x60
		[JsonProperty("tw")]
		internal bool TechWorks; //Field offset: 0x68
		[JsonConverter(typeof(一丂丗万丗丅丈丘丈))]
		[JsonProperty("wrt")]
		internal int WarRepeatTime; //Field offset: 0x6C

		public 丌丂与丐丝下丗一不() { }

	}

	public class 丏不万丙丒丙丒与丑
	{
		[JsonProperty("i")]
		internal 丑丑丗丂丝丗丕三专 Id; //Field offset: 0x10
		[JsonConverter(typeof(专丙丄丕丆万丕专丟))]
		[JsonProperty("t")]
		internal 专丑丕丏丝下丁七丝 Type; //Field offset: 0x18
		[JsonConverter(typeof(世七丟丘丙丞丒丞丝))]
		[JsonProperty("sd")]
		internal 丑丑丗丂丝丗丕三专 StartDay; //Field offset: 0x1C
		[JsonProperty("st")]
		internal string StartTime; //Field offset: 0x28
		[JsonConverter(typeof(世七丟丘丙丞丒丞丝))]
		[JsonProperty("ed")]
		internal 丑丑丗丂丝丗丕三专 EndDay; //Field offset: 0x30
		[JsonProperty("et")]
		internal string EndTime; //Field offset: 0x38

		public 丏不万丙丒丙丒与丑() { }

	}

	public class 丗东丙丟专丑丌丏三
	{
		[JsonProperty("i")]
		internal 丑丑丗丂丝丗丕三专 Id; //Field offset: 0x10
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

		public 丗东丙丟专丑丌丏三() { }

	}

	[JsonProperty("cs")]
	internal 丌丂与丐丝下丗一不 CommonSettings; //Field offset: 0x10
	[JsonProperty("bt")]
	internal List<丗东丙丟专丑丌丏三> BaseTaskSettings; //Field offset: 0x18
	[JsonProperty("pt")]
	internal List<丆丛丏且且一丅东与> PersonalTaskSettings; //Field offset: 0x20
	[JsonProperty("ct")]
	internal List<丆丛丏且且一丅东与> ClanTaskSettings; //Field offset: 0x28
	[JsonProperty("es")]
	internal List<丏不万丙丒丙丒与丑> EventSettings; //Field offset: 0x30
	[JsonProperty("frs")]
	internal List<丁上下万下七万上不> EventFortRaidSettings; //Field offset: 0x38
	[JsonProperty("tas")]
	internal List<丅丏丑且万丝丌丈丑> TaskAdditionalSettings; //Field offset: 0x40
	[JsonProperty("rws")]
	internal List<List`1<List`1<上丕丂业丈丐七丆上>>> DivisionRewards; //Field offset: 0x48
	[JsonProperty("dvs")]
	internal List<List`1<Int32>> DivisionUps; //Field offset: 0x50
	[JsonProperty("dhv")]
	internal List<List`1<Int32>> DivisionHaxPoints; //Field offset: 0x58
	[JsonProperty("dht")]
	internal List<List`1<三丞万下万丘三一丈>> DivisionHaxTribute; //Field offset: 0x60

	public 上三丟丈与丌丌丐丞() { }

	public override int 丅丝专丅丗丙丘丆丅() { }

	public override List<List`1<List`1<上丕丂业丈丐七丆上>>> 丏万丆丗且丐丂业三() { }

	public override List<List`1<Int32>> 丏丝丆业丆上丞世三() { }

	public override int 且丑丈东丛业丆丌且() { }

	public override int 东丙丆不丐丒丏下丈() { }

}
