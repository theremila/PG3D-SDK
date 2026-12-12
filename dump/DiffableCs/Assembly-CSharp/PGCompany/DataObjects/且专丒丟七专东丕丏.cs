namespace PGCompany.DataObjects;

[一七七丙丕丘丏东下(ConfigId::EventCenterV2ForB (233), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
[一七七丙丕丘丏东下(ConfigId::EventCenterV2ForC (234), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
[一七七丙丕丘丏东下(ConfigId::EventCenterV2 (232), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
public class 且专丒丟七专东丕丏
{
	public class 万丁丟下不与丒丁一
	{
		[JsonProperty("e")]
		internal bool IsEnable; //Field offset: 0x10
		[JsonProperty("seg")]
		internal string Segment; //Field offset: 0x18
		[JsonProperty("ex")]
		internal string Expression; //Field offset: 0x20
		[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int Priority; //Field offset: 0x28

		public 万丁丟下不与丒丁一() { }

	}

	public class 丛一丙丕丌专七丁丒
	{
		[JsonProperty("e")]
		internal bool IsEnable; //Field offset: 0x10
		[JsonProperty("sc")]
		internal string ShowInCalendar; //Field offset: 0x18
		[JsonProperty("i")]
		internal 丑丑丗丂丝丗丕三专 EventId; //Field offset: 0x20
		[JsonProperty("sd", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal DateTime StartDate; //Field offset: 0x28
		[JsonProperty("ed", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal DateTime EndDate; //Field offset: 0x30
		[JsonProperty("p")]
		internal int Priority; //Field offset: 0x38
		[JsonProperty("et")]
		internal 一丑丆丄与丗丏且丕 EventType; //Field offset: 0x3C
		[JsonProperty("bvn")]
		internal string BannerViewName; //Field offset: 0x40
		[JsonProperty("buvn")]
		internal string TabViewName; //Field offset: 0x48
		[JsonProperty("mivn")]
		internal string MainInfoViewName; //Field offset: 0x50
		[JsonProperty("mavn")]
		internal string MainActiveViewName; //Field offset: 0x58
		[JsonProperty("lvn")]
		internal string LobbyViewName; //Field offset: 0x60
		[JsonProperty("lvn1")]
		internal string LobbyAdditional1ViewName; //Field offset: 0x68
		[JsonProperty("lvn2")]
		internal string LobbyAdditional2ViewName; //Field offset: 0x70
		[JsonProperty("s")]
		internal string Style; //Field offset: 0x78
		[JsonProperty("sp")]
		internal bool ShowPresentation; //Field offset: 0x80
		[JsonProperty("sсa", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool ShowCharacter; //Field offset: 0x81
		[JsonProperty("sdd", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal DateTime StartDistributionDate; //Field offset: 0x88
		[JsonProperty("edd", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal DateTime EndDistributionDate; //Field offset: 0x90
		[JsonProperty("ex", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Expression; //Field offset: 0x98
		[JsonProperty("seg", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Segment; //Field offset: 0xA0
		[JsonProperty("gi", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int GroupId; //Field offset: 0xA8

		public 丛一丙丕丌专七丁丒() { }

	}

	public class 丝丟丂丅丑丐上丕丗
	{
		[JsonProperty("e")]
		internal bool IsEnable; //Field offset: 0x10
		[JsonProperty("i")]
		internal 丑丑丗丂丝丗丕三专 GroupId; //Field offset: 0x14
		[JsonProperty("p")]
		internal int Priority; //Field offset: 0x1C
		[JsonProperty("en")]
		internal List<String> Entries; //Field offset: 0x20
		[JsonProperty("buvn")]
		internal string TabViewName; //Field offset: 0x28
		[JsonProperty("mvn")]
		internal string MainViewName; //Field offset: 0x30
		[JsonProperty("s")]
		internal string Style; //Field offset: 0x38

		public 丝丟丂丅丑丐上丕丗() { }

	}

	[JsonProperty("e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool IsEventCenterActive; //Field offset: 0x10
	[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool IsCalendarActive; //Field offset: 0x11
	[JsonProperty("sfp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal int PresentationShowFrequency; //Field offset: 0x14
	[JsonProperty("sip", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal int PresentationShowInterval; //Field offset: 0x18
	[JsonProperty("blo", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal int BannerLevelOpen; //Field offset: 0x1C
	[JsonProperty("s", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丛一丙丕丌专七丁丒> EntriesSettings; //Field offset: 0x20
	[JsonProperty("gs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丝丟丂丅丑丐上丕丗> GroupsSettings; //Field offset: 0x28
	[JsonProperty("segs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<万丁丟下不与丒丁一> SegmentsSettings; //Field offset: 0x30

	public 且专丒丟七专东丕丏() { }

}
