namespace PGCompany.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::CardRoulette (168), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal sealed class 丗丞丄丏一丑丆且三
{
	public class 三专东丙丝丁丘一不
	{
		[JsonProperty("ci")]
		internal 丁丕三丟业丟七专不 CellId; //Field offset: 0x10
		[JsonConverter(typeof(丒丒丙丘七不东丞丏))]
		[JsonProperty("i")]
		internal 丂七丙丟丛东丄丑丑 Item; //Field offset: 0x18
		[JsonConverter(typeof(丒丒丙丘七不东丞丏))]
		[JsonProperty("ai", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal 丂七丙丟丛东丄丑丑 AlterItem; //Field offset: 0x58
		[JsonProperty("dc")]
		internal 与上一专且万丟上丑 DropChance; //Field offset: 0x98
		[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal bool Previewed; //Field offset: 0xAC
		[JsonProperty("sp", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal bool ShowInPreview; //Field offset: 0xAD
		[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal bool Cool; //Field offset: 0xAE
		[DefaultValue(null)]
		[JsonProperty("e", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal string Expression; //Field offset: 0xB0

		public 三专东丙丝丁丘一不() { }

	}

	public class 不上三丟与丑且丗业
	{
		[JsonProperty("i")]
		internal 丁丕三丟业丟七专不 Index; //Field offset: 0x10
		[JsonProperty("c")]
		internal List<三专东丙丝丁丘一不> RewardSettings; //Field offset: 0x18

		public 不上三丟与丑且丗业() { }

	}

	public class 丑丌丌丗丟丁丞上下
	{
		[JsonProperty("i")]
		internal 丁丕三丟业丟七专不 UniqueId; //Field offset: 0x10
		[JsonProperty("s")]
		internal string Style; //Field offset: 0x18
		[JsonProperty("sd")]
		internal DateTime StartDate; //Field offset: 0x20
		[JsonProperty("ed")]
		internal DateTime EndDate; //Field offset: 0x28
		[JsonProperty("lo")]
		internal 丁丕三丟业丟七专不 LevelOpen; //Field offset: 0x30
		[JsonProperty("d")]
		internal 丁丕三丟业丟七专不 FirstOpenDiscount; //Field offset: 0x38
		[JsonProperty("p", ItemConverterType = typeof(丒丒丙丘七不东丞丏))]
		internal List<丂七丙丟丛东丄丑丑> OpenPrices; //Field offset: 0x40
		[JsonProperty("c")]
		internal List<丁丕三丟业丟七专不> ChestIds; //Field offset: 0x48
		[JsonProperty("a")]
		internal List<丁丕三丟业丟七专不> AttributeIds; //Field offset: 0x50
		[JsonProperty("cs")]
		internal List<不上三丟与丑且丗业> ChestSettings; //Field offset: 0x58

		public 丑丌丌丗丟丁丞上下() { }

	}

	[JsonProperty("s")]
	internal List<丑丌丌丗丟丁丞上下> RouletteSettings; //Field offset: 0x10

	public 丗丞丄丏一丑丆且三() { }

}
