namespace PGCompany;

internal class 七业丙东不与丞上丏
{
	public struct 丏丘丄三丏丛丕世丆
	{
		[JsonProperty("id")]
		private 丑丑丗丂丝丗丕三专 _id; //Field offset: 0x0
		[JsonProperty("t")]
		internal 丅丙丙丅丐且下专丏 OfferType; //Field offset: 0x8
		[JsonProperty("p")]
		internal 东业丞丝一丝丑丈丞 PriceCurrency; //Field offset: 0xC
		[JsonProperty("a")]
		internal 丐不且业与丘丘东丅 Algorithm; //Field offset: 0x10

		internal int 丂不丅与丒三丐业丒
		{
			internal get { } //Length: 7
		}

		internal int 丈丘东七与专丂丗业() { }

	}

	public struct 丐丛丏东东下下丝丏
	{
		[JsonProperty("a")]
		internal 丐不且业与丘丘东丅 Algorithm; //Field offset: 0x0
		[JsonProperty("p")]
		private Dictionary<String, List`1<丑丑丗丂丝丗丕三专>> _prices; //Field offset: 0x8
		private Dictionary<IntInterval, List`1<丑丑丗丂丝丗丕三专>> 丛一业不世且丈三万; //Field offset: 0x10

		internal Dictionary<IntInterval, List`1<丑丑丗丂丝丗丕三专>> 丐丄丆丟丒东丑业万
		{
			internal get { } //Length: 487
		}

		internal Dictionary<IntInterval, List`1<丑丑丗丂丝丗丕三专>> 不丛丝不不丑丝丟丗() { }

	}

	public struct 且万丌丁万丕丈专三
	{
		[JsonProperty("d")]
		private 丑丑丗丂丝丗丕三专 _dollarPrice; //Field offset: 0x0
		[JsonProperty("s")]
		internal IntInterval Sale; //Field offset: 0x8

		internal int 专丐一三且丝专一丘
		{
			internal get { } //Length: 7
		}

		internal int 一丝丛丁丄丁上且专() { }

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
	private List<且万丌丁万丕丈专三> _sales; //Field offset: 0x90
	private 下丙七世丞丅丆与丞<且万丌丁万丕丈专三> 一上下丌丞丂丁七丌; //Field offset: 0x98
	[JsonProperty("sts")]
	internal List<丏丘丄三丏丛丕世丆> SlotsSettings; //Field offset: 0xA0
	[JsonProperty("pgs")]
	internal List<丐丛丏东东下下丝丏> PaymentGroupsSetting; //Field offset: 0xA8

	internal 下丙七世丞丅丆与丞<且万丌丁万丕丈专三> 且丆与丆三丞丂一丆
	{
		internal get { } //Length: 286
	}

	public 七业丙东不与丞上丏() { }

	[CompilerGenerated]
	private void 丁世丞三丛专丝丐丈(且万丌丁万丕丈专三 且丗丑丁万不不丐上) { }

	internal 下丙七世丞丅丆与丞<且万丌丁万丕丈专三> 世丞丘与丆专七丕丄() { }

}
