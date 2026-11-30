namespace PGCompany.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::RouletteAds (159), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal sealed class 丗与不丝且丄业业上
{
	public class 丂专专丕丄丝丝且上
	{
		[JsonProperty("c")]
		internal 丁丕三丟业丟七专不 ADSCount; //Field offset: 0x10
		[JsonConverter(typeof(丒丒丙丘七不东丞丏))]
		[JsonProperty("r")]
		internal 丂七丙丟丛东丄丑丑 Reward; //Field offset: 0x18

		public 丂专专丕丄丝丝且上() { }

	}

	public class 不丁下丗丞三丆业且
	{
		[JsonProperty("i")]
		internal 丁丕三丟业丟七专不 Index; //Field offset: 0x10
		[JsonProperty("e")]
		internal bool Enable; //Field offset: 0x18
		[JsonProperty("r", ItemConverterType = typeof(丒丒丙丘七不东丞丏))]
		internal List<丂七丙丟丛东丄丑丑> Reward; //Field offset: 0x20
		[JsonConverter(typeof(丛丗丗丌丞世丂丘业))]
		[JsonProperty("d")]
		internal 丁丕三丟业丟七专不 DelayBetweenShow; //Field offset: 0x28
		[JsonProperty("ex")]
		internal string Expression; //Field offset: 0x30
		[JsonProperty("pn")]
		internal string PrefabName; //Field offset: 0x38
		[JsonProperty("hk")]
		internal string HeaderKey; //Field offset: 0x40
		[JsonProperty("dk")]
		internal string DescriptionKey; //Field offset: 0x48

		public 不丁下丗丞三丆业且() { }

	}

	public class 丘三丗业丄丛不丑丗
	{
		[JsonProperty("i")]
		internal 丁丕三丟业丟七专不 Index; //Field offset: 0x10
		[JsonProperty("e")]
		internal bool IsEnable; //Field offset: 0x18
		[JsonProperty(PropertyName = "it", ItemConverterType = typeof(丒丒丙丘七不东丞丏))]
		internal List<丂七丙丟丛东丄丑丑> Items; //Field offset: 0x20
		[JsonProperty(PropertyName = "pr", ItemConverterType = typeof(丒丒丙丘七不东丞丏))]
		internal List<丂七丙丟丛东丄丑丑> Price; //Field offset: 0x28
		[JsonProperty("bl")]
		internal 丁丕三丟业丟七专不 BuyLimit; //Field offset: 0x30
		[JsonProperty("mpn")]
		internal string MainPrefabName; //Field offset: 0x38
		[JsonProperty("vv")]
		internal string ViewVariant; //Field offset: 0x40

		public 丘三丗业丄丛不丑丗() { }

	}

	public class 丝七丌丟丆不丗一丙
	{
		[JsonProperty(PropertyName = "it", ItemConverterType = typeof(丒丒丙丘七不东丞丏))]
		internal List<丂七丙丟丛东丄丑丑> Items; //Field offset: 0x10
		[JsonProperty("dc")]
		internal 与上一专且万丟上丑 DropChance; //Field offset: 0x18
		[JsonProperty("p")]
		internal bool Previewed; //Field offset: 0x2C
		[JsonProperty("sp", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal bool ShowInPreview; //Field offset: 0x2D

		public 丝七丌丟丆不丗一丙() { }

	}

	public class 丟丕业一丈与丌丘一
	{
		[JsonProperty("si")]
		internal 丁丕三丟业丟七专不 SeasonId; //Field offset: 0x10
		[JsonProperty("s")]
		internal string Style; //Field offset: 0x18
		[JsonProperty("lv")]
		internal string LobbyView; //Field offset: 0x20
		[JsonProperty("st")]
		internal DateTime Start; //Field offset: 0x28
		[JsonProperty("en")]
		internal DateTime End; //Field offset: 0x30
		[JsonProperty("al")]
		internal 丁丕三丟业丟七专不 AdsDayLimit; //Field offset: 0x38
		[JsonConverter(typeof(丛丗丗丌丞世丂丘业))]
		[JsonProperty("da")]
		internal 丁丕三丟业丟七专不 DelayBetweenAds; //Field offset: 0x40

		public 丟丕业一丈与丌丘一() { }

	}

	[JsonProperty("s")]
	internal 丟丕业一丈与丌丘一 CommonSettings; //Field offset: 0x10
	[JsonProperty("c")]
	internal List<丝七丌丟丆不丗一丙> CommonCellSettings; //Field offset: 0x18
	[JsonProperty("pc")]
	internal List<丂专专丕丄丝丝且上> ProgressBarCellSettings; //Field offset: 0x20
	[JsonProperty("pr")]
	internal List<丘三丗业丄丛不丑丗> OfferSettings; //Field offset: 0x28
	[JsonProperty("bs")]
	internal List<不丁下丗丞三丆业且> BannerSettings; //Field offset: 0x30

	public 丗与不丝且丄业业上() { }

}
