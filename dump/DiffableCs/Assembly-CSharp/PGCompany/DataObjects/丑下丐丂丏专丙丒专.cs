namespace PGCompany.DataObjects;

[一七七丙丕丘丏东下(ConfigId::CardRoulette (168), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal sealed class 丑下丐丂丏专丙丒专
{
	public class 丁丝专丈丟上丝丞丌
	{
		[JsonProperty("ci")]
		internal 丑丑丗丂丝丗丕三专 CellId; //Field offset: 0x10
		[JsonConverter(typeof(丏丝且三与东丆丏万))]
		[JsonProperty("i")]
		internal 上丕丂业丈丐七丆上 Item; //Field offset: 0x18
		[JsonConverter(typeof(丏丝且三与东丆丏万))]
		[JsonProperty("ai", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal 上丕丂业丈丐七丆上 AlterItem; //Field offset: 0x58
		[JsonProperty("dc")]
		internal 不专七丛上丆丛丄专 DropChance; //Field offset: 0x98
		[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal bool Previewed; //Field offset: 0xAC
		[JsonProperty("sp", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal bool ShowInPreview; //Field offset: 0xAD
		[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal bool Cool; //Field offset: 0xAE
		[DefaultValue(null)]
		[JsonProperty("e", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal string Expression; //Field offset: 0xB0

		public 丁丝专丈丟上丝丞丌() { }

	}

	public class 丆丂上一丌且丞且丑
	{
		[JsonProperty("i")]
		internal 丑丑丗丂丝丗丕三专 Index; //Field offset: 0x10
		[JsonProperty("c")]
		internal List<丁丝专丈丟上丝丞丌> RewardSettings; //Field offset: 0x18

		public 丆丂上一丌且丞且丑() { }

	}

	public class 丆万丞丞丙不丗丙丟
	{
		[JsonProperty("i")]
		internal 丑丑丗丂丝丗丕三专 UniqueId; //Field offset: 0x10
		[JsonProperty("s")]
		internal string Style; //Field offset: 0x18
		[JsonProperty("sd")]
		internal DateTime StartDate; //Field offset: 0x20
		[JsonProperty("ed")]
		internal DateTime EndDate; //Field offset: 0x28
		[JsonProperty("lo")]
		internal 丑丑丗丂丝丗丕三专 LevelOpen; //Field offset: 0x30
		[JsonProperty("d")]
		internal 丑丑丗丂丝丗丕三专 FirstOpenDiscount; //Field offset: 0x38
		[JsonProperty("p", ItemConverterType = typeof(丏丝且三与东丆丏万))]
		internal List<上丕丂业丈丐七丆上> OpenPrices; //Field offset: 0x40
		[JsonProperty("c")]
		internal List<丑丑丗丂丝丗丕三专> ChestIds; //Field offset: 0x48
		[JsonProperty("a")]
		internal List<丑丑丗丂丝丗丕三专> AttributeIds; //Field offset: 0x50
		[JsonProperty("cs")]
		internal List<丆丂上一丌且丞且丑> ChestSettings; //Field offset: 0x58

		public 丆万丞丞丙不丗丙丟() { }

	}

	[JsonProperty("s")]
	internal List<丆万丞丞丙不丗丙丟> RouletteSettings; //Field offset: 0x10

	public 丑下丐丂丏专丙丒专() { }

}
