namespace PGCompany.DataObjects;

[一七七丙丕丘丏东下(ConfigId::RouletteAds (159), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal sealed class 东丙丒丝丄一上东东
{
	public class 一丐上丐万丝七丘丌
	{
		[JsonProperty("i")]
		internal 丑丑丗丂丝丗丕三专 Index; //Field offset: 0x10
		[JsonProperty("e")]
		internal bool IsEnable; //Field offset: 0x18
		[JsonProperty(PropertyName = "it", ItemConverterType = typeof(丏丝且三与东丆丏万))]
		internal List<上丕丂业丈丐七丆上> Items; //Field offset: 0x20
		[JsonProperty(PropertyName = "pr", ItemConverterType = typeof(丏丝且三与东丆丏万))]
		internal List<上丕丂业丈丐七丆上> Price; //Field offset: 0x28
		[JsonProperty("bl")]
		internal 丑丑丗丂丝丗丕三专 BuyLimit; //Field offset: 0x30
		[JsonProperty("mpn")]
		internal string MainPrefabName; //Field offset: 0x38
		[JsonProperty("vv")]
		internal string ViewVariant; //Field offset: 0x40

		public 一丐上丐万丝七丘丌() { }

	}

	public class 丆丈丒丂丕世丄下不
	{
		[JsonProperty("c")]
		internal 丑丑丗丂丝丗丕三专 ADSCount; //Field offset: 0x10
		[JsonConverter(typeof(丏丝且三与东丆丏万))]
		[JsonProperty("r")]
		internal 上丕丂业丈丐七丆上 Reward; //Field offset: 0x18

		public 丆丈丒丂丕世丄下不() { }

	}

	public class 上万丝上丕丁丒丈世
	{
		[JsonProperty(PropertyName = "it", ItemConverterType = typeof(丏丝且三与东丆丏万))]
		internal List<上丕丂业丈丐七丆上> Items; //Field offset: 0x10
		[JsonProperty("dc")]
		internal 不专七丛上丆丛丄专 DropChance; //Field offset: 0x18
		[JsonProperty("p")]
		internal bool Previewed; //Field offset: 0x2C
		[JsonProperty("sp", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal bool ShowInPreview; //Field offset: 0x2D

		public 上万丝上丕丁丒丈世() { }

	}

	public class 丌丂与丐丝下丗一不
	{
		[JsonProperty("si")]
		internal 丑丑丗丂丝丗丕三专 SeasonId; //Field offset: 0x10
		[JsonProperty("s")]
		internal string Style; //Field offset: 0x18
		[JsonProperty("lv")]
		internal string LobbyView; //Field offset: 0x20
		[JsonProperty("st")]
		internal DateTime Start; //Field offset: 0x28
		[JsonProperty("en")]
		internal DateTime End; //Field offset: 0x30
		[JsonProperty("al")]
		internal 丑丑丗丂丝丗丕三专 AdsDayLimit; //Field offset: 0x38
		[JsonConverter(typeof(一丂丗万丗丅丈丘丈))]
		[JsonProperty("da")]
		internal 丑丑丗丂丝丗丕三专 DelayBetweenAds; //Field offset: 0x40

		public 丌丂与丐丝下丗一不() { }

	}

	public class 丒与丗丁丕世丑丅丌
	{
		[JsonProperty("i")]
		internal 丑丑丗丂丝丗丕三专 Index; //Field offset: 0x10
		[JsonProperty("e")]
		internal bool Enable; //Field offset: 0x18
		[JsonProperty("r", ItemConverterType = typeof(丏丝且三与东丆丏万))]
		internal List<上丕丂业丈丐七丆上> Reward; //Field offset: 0x20
		[JsonConverter(typeof(一丂丗万丗丅丈丘丈))]
		[JsonProperty("d")]
		internal 丑丑丗丂丝丗丕三专 DelayBetweenShow; //Field offset: 0x28
		[JsonProperty("ex")]
		internal string Expression; //Field offset: 0x30
		[JsonProperty("pn")]
		internal string PrefabName; //Field offset: 0x38
		[JsonProperty("hk")]
		internal string HeaderKey; //Field offset: 0x40
		[JsonProperty("dk")]
		internal string DescriptionKey; //Field offset: 0x48

		public 丒与丗丁丕世丑丅丌() { }

	}

	[JsonProperty("s")]
	internal 丌丂与丐丝下丗一不 CommonSettings; //Field offset: 0x10
	[JsonProperty("c")]
	internal List<上万丝上丕丁丒丈世> CommonCellSettings; //Field offset: 0x18
	[JsonProperty("pc")]
	internal List<丆丈丒丂丕世丄下不> ProgressBarCellSettings; //Field offset: 0x20
	[JsonProperty("pr")]
	internal List<一丐上丐万丝七丘丌> OfferSettings; //Field offset: 0x28
	[JsonProperty("bs")]
	internal List<丒与丗丁丕世丑丅丌> BannerSettings; //Field offset: 0x30

	public 东丙丒丝丄一上东东() { }

}
