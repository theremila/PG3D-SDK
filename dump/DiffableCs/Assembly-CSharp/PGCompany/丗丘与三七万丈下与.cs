namespace PGCompany;

internal class 丗丘与三七万丈下与
{
	public struct 七丞不丘丁丆三三不
	{
		[JsonProperty("id")]
		private 丁丕三丟业丟七专不 _id; //Field offset: 0x0
		[JsonProperty("t")]
		internal 丗东专万世丗七丙丝 OfferType; //Field offset: 0x8
		[JsonProperty("p")]
		internal 三七丙丟丆丒丐丛丄 PriceCurrency; //Field offset: 0xC
		[JsonProperty("a")]
		internal 丂丌丄丄丝丁丏丁丝 Algorithm; //Field offset: 0x10

		internal int 丅东丟万丛丕一丄与
		{
			internal get { } //Length: 7
		}

		internal int 三专丟丝丝上丞丂丏() { }

	}

	public struct 丏丛七东丌丑丗七上
	{
		[JsonProperty("d")]
		private 丁丕三丟业丟七专不 _dollarPrice; //Field offset: 0x0
		[JsonProperty("s")]
		internal IntInterval Sale; //Field offset: 0x8

		internal int 丞七丙七与丙丆丝一
		{
			internal get { } //Length: 7
		}

		internal int 下专丅万丁不丐丟丘() { }

	}

	public struct 丛不丕万丗丟专丛丂
	{
		[JsonProperty("a")]
		internal 丂丌丄丄丝丁丏丁丝 Algorithm; //Field offset: 0x0
		[JsonProperty("p")]
		private Dictionary<String, List`1<丁丕三丟业丟七专不>> _prices; //Field offset: 0x8
		private Dictionary<IntInterval, List`1<丁丕三丟业丟七专不>> 与丘与业丄丑丟丑三; //Field offset: 0x10

		internal Dictionary<IntInterval, List`1<丁丕三丟业丟七专不>> 三丄丝下丗丆丈不丙
		{
			internal get { } //Length: 487
		}

		internal Dictionary<IntInterval, List`1<丁丕三丟业丟七专不>> 专丝一丒丞丘丁一三() { }

	}

	[JsonProperty("ver")]
	internal int Version; //Field offset: 0x10
	[JsonProperty("pci")]
	internal int PaymentCalculationPeriod; //Field offset: 0x14
	[JsonProperty("id")]
	internal int SeasonId; //Field offset: 0x18
	[JsonProperty("d_common")]
	internal decimal DetailPriceCommon; //Field offset: 0x20
	[JsonProperty("d_uncommon")]
	internal decimal DetailPriceUncommon; //Field offset: 0x30
	[JsonProperty("d_rare")]
	internal decimal DetailPriceRare; //Field offset: 0x40
	[JsonProperty("d_epic")]
	internal decimal DetailPriceEpic; //Field offset: 0x50
	[JsonProperty("d_legendary")]
	internal decimal DetailPriceLegendary; //Field offset: 0x60
	[JsonProperty("d_mythic")]
	internal decimal DetailPriceMythic; //Field offset: 0x70
	[JsonProperty("d_module")]
	internal decimal DetailModulePrice; //Field offset: 0x80
	[JsonProperty("sls")]
	private List<丏丛七东丌丑丗七上> _sales; //Field offset: 0x90
	private 世丈丟丄丑业一丅丈<丏丛七东丌丑丗七上> 万丄丈丞与专丌东丘; //Field offset: 0x98
	[JsonProperty("sts")]
	internal List<七丞不丘丁丆三三不> SlotsSettings; //Field offset: 0xA0
	[JsonProperty("pgs")]
	internal List<丛不丕万丗丟专丛丂> PaymentGroupsSetting; //Field offset: 0xA8

	internal 世丈丟丄丑业一丅丈<丏丛七东丌丑丗七上> 丈且丈与丒丞丞且丗
	{
		internal get { } //Length: 286
	}

	public 丗丘与三七万丈下与() { }

	[CompilerGenerated]
	private void 丅丞丄七且世东三丛(丏丛七东丌丑丗七上 丆专丆七丛丁丆万丂) { }

	internal 世丈丟丄丑业一丅丈<丏丛七东丌丑丗七上> 丏业丑丗上且一七丘() { }

}
