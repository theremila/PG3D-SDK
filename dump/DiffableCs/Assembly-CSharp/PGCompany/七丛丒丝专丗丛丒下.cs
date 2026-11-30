namespace PGCompany;

[丑丗丐丈下丂丑丕与(ConfigId::ConstructableOffers (104), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal class 七丛丒丝专丗丛丒下
{
	public class 七丘下丌下丛丏丝专
	{
		[JsonProperty("ip")]
		internal 丁丕三丟业丟七专不 InappPrice; //Field offset: 0x10
		[JsonProperty("op")]
		internal 丁丕三丟业丟七专不 OldPrice; //Field offset: 0x18
		[JsonProperty("s")]
		internal 丁丕三丟业丟七专不 Sale; //Field offset: 0x20
		[JsonProperty("ss")]
		internal List<七丞不丘丁丆三三不> SlotsSettings; //Field offset: 0x28

		public 七丘下丌下丛丏丝专() { }

	}

	public class 七丞不丘丁丆三三不
	{
		[JsonProperty("rss")]
		internal List<丒丏丒丆丆万丕丏下> RegularSlotsSettings; //Field offset: 0x10
		[JsonProperty("gsp")]
		internal List<丂七丙丟丛东丄丑丑> GiftSlotItemParams; //Field offset: 0x18

		public 七丞不丘丁丆三三不() { }

	}

	public class 下丁世世丘东丟业东
	{
		[JsonProperty("v")]
		internal 丁丕三丟业丟七专不 Version; //Field offset: 0x10
		[JsonProperty("pt")]
		internal DateTime PresentationTime; //Field offset: 0x18
		[JsonProperty("st")]
		internal DateTime StartTime; //Field offset: 0x20
		[JsonProperty("et")]
		internal DateTime EndTime; //Field offset: 0x28
		[JsonProperty("oc")]
		internal 丁丕三丟业丟七专不 OffersCount; //Field offset: 0x30
		[JsonProperty("pc")]
		internal 丁丕三丟业丟七专不 PayCount; //Field offset: 0x38
		[JsonProperty("ai")]
		internal Dictionary<丈丅与丂丙不丅丌丆, List`1<丂七丙丟丛东丄丑丑>> AvailableItemsParams; //Field offset: 0x40
		[JsonProperty("cl")]
		internal 丁丕三丟业丟七专不 CooldownInLobby; //Field offset: 0x48
		[JsonProperty("lo")]
		internal 丁丕三丟业丟七专不 LevelOpen; //Field offset: 0x50
		[JsonProperty("tr")]
		internal 丁丕三丟业丟七专不 TimeRepeat; //Field offset: 0x58

		public 下丁世世丘东丟业东() { }

	}

	public class 丒丏丒丆丆万丕丏下
	{
		[JsonProperty("ip")]
		internal 丈丅与丂丙不丅丌丆 ItemGroup; //Field offset: 0x10
		[JsonProperty("ir")]
		internal ItemRarity ItemRarity; //Field offset: 0x14
		[JsonProperty("ci")]
		internal 丁丕三丟业丟七专不 CountItems; //Field offset: 0x18
		[JsonProperty("aip")]
		internal List<丂七丙丟丛东丄丑丑> AlternativeItemParams; //Field offset: 0x20

		public 丒丏丒丆丆万丕丏下() { }

	}

	[JsonProperty("c")]
	internal 下丁世世丘东丟业东 Common; //Field offset: 0x10
	[JsonProperty("cs")]
	internal Dictionary<PlayerPaymentType, List`1<丁丕三丟业丟七专不>> CohortSettings; //Field offset: 0x18
	[JsonProperty("os")]
	internal List<七丘下丌下丛丏丝专> OffersSettings; //Field offset: 0x20

	public 七丛丒丝专丗丛丒下() { }

}
