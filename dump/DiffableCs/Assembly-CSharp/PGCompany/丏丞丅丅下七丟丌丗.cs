namespace PGCompany;

[一七七丙丕丘丏东下(ConfigId::ConstructableOffers (104), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal class 丏丞丅丅下七丟丌丗
{
	public class 丁丅一丆与丌丟丝丐
	{
		[JsonProperty("ip")]
		internal 丆丂丅七丐丆不丗东 ItemGroup; //Field offset: 0x10
		[JsonProperty("ir")]
		internal ItemRarity ItemRarity; //Field offset: 0x14
		[JsonProperty("ci")]
		internal 丑丑丗丂丝丗丕三专 CountItems; //Field offset: 0x18
		[JsonProperty("aip")]
		internal List<上丕丂业丈丐七丆上> AlternativeItemParams; //Field offset: 0x20

		public 丁丅一丆与丌丟丝丐() { }

	}

	public class 七丏丁丒丟丂丏丐七
	{
		[JsonProperty("v")]
		internal 丑丑丗丂丝丗丕三专 Version; //Field offset: 0x10
		[JsonProperty("pt")]
		internal DateTime PresentationTime; //Field offset: 0x18
		[JsonProperty("st")]
		internal DateTime StartTime; //Field offset: 0x20
		[JsonProperty("et")]
		internal DateTime EndTime; //Field offset: 0x28
		[JsonProperty("oc")]
		internal 丑丑丗丂丝丗丕三专 OffersCount; //Field offset: 0x30
		[JsonProperty("pc")]
		internal 丑丑丗丂丝丗丕三专 PayCount; //Field offset: 0x38
		[JsonProperty("ai")]
		internal Dictionary<丆丂丅七丐丆不丗东, List`1<上丕丂业丈丐七丆上>> AvailableItemsParams; //Field offset: 0x40
		[JsonProperty("cl")]
		internal 丑丑丗丂丝丗丕三专 CooldownInLobby; //Field offset: 0x48
		[JsonProperty("lo")]
		internal 丑丑丗丂丝丗丕三专 LevelOpen; //Field offset: 0x50
		[JsonProperty("tr")]
		internal 丑丑丗丂丝丗丕三专 TimeRepeat; //Field offset: 0x58

		public 七丏丁丒丟丂丏丐七() { }

	}

	public class 丅七丞三东丗专专下
	{
		[JsonProperty("ip")]
		internal 丑丑丗丂丝丗丕三专 InappPrice; //Field offset: 0x10
		[JsonProperty("op")]
		internal 丑丑丗丂丝丗丕三专 OldPrice; //Field offset: 0x18
		[JsonProperty("s")]
		internal 丑丑丗丂丝丗丕三专 Sale; //Field offset: 0x20
		[JsonProperty("ss")]
		internal List<丏丘丄三丏丛丕世丆> SlotsSettings; //Field offset: 0x28

		public 丅七丞三东丗专专下() { }

	}

	public class 丏丘丄三丏丛丕世丆
	{
		[JsonProperty("rss")]
		internal List<丁丅一丆与丌丟丝丐> RegularSlotsSettings; //Field offset: 0x10
		[JsonProperty("gsp")]
		internal List<上丕丂业丈丐七丆上> GiftSlotItemParams; //Field offset: 0x18

		public 丏丘丄三丏丛丕世丆() { }

	}

	[JsonProperty("c")]
	internal 七丏丁丒丟丂丏丐七 Common; //Field offset: 0x10
	[JsonProperty("cs")]
	internal Dictionary<PlayerPaymentType, List`1<丑丑丗丂丝丗丕三专>> CohortSettings; //Field offset: 0x18
	[JsonProperty("os")]
	internal List<丅七丞三东丗专专下> OffersSettings; //Field offset: 0x20

	public 丏丞丅丅下七丟丌丗() { }

}
