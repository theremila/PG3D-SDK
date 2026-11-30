namespace PGCompany.BM;

[JsonObject(MemberSerialization::OptIn (1))]
[丑丗丐丈下丂丑丕与(ConfigId::BlackMarket_1 (87), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
[丑丗丐丈下丂丑丕与(ConfigId::BlackMarket_2 (98), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal sealed class 丂世丈一丕丈不丗丘
{
	public class 且丁丐万丙业东丕丄
	{
		public class 丄世丐丐丗丑丒世丙
		{
			[JsonProperty("fu")]
			internal 丁丕三丟业丟七专不 _freeRefreshes; //Field offset: 0x10
			[JsonProperty("pu")]
			internal 丁丕三丟业丟七专不 _paidRefreshes; //Field offset: 0x18

			[JsonIgnore]
			internal int 丆丐丕丒丟丆丒丐丟
			{
				internal get { } //Length: 11
				internal set { } //Length: 30
			}

			[JsonIgnore]
			internal int 丒丄丄丅万万三丑一
			{
				internal get { } //Length: 11
				internal set { } //Length: 30
			}

			public 丄世丐丐丗丑丒世丙() { }

			internal void 丄丁丞且东丛丂丙丝(int 丞丟丟上七丗不下丐) { }

			internal int 下丅专丐一万丝丙丆() { }

			internal int 下丈上业丁丗七七丌() { }

			internal void 丒业丘丂丄丅丌三丞(int 丞丟丟上七丗不下丐) { }

		}

		[JsonProperty("p")]
		internal 丂七丙丟丛东丄丑丑 _basePrice; //Field offset: 0x10
		[JsonProperty("m")]
		internal 丁丕三丟业丟七专不 _priceMyltiplier; //Field offset: 0x50
		[JsonProperty("rc")]
		internal Dictionary<Int32, 丄世丐丐丗丑丒世丙> _levelRefreshCounts; //Field offset: 0x58

		[JsonIgnore]
		internal int 丕且丘东丛丝七丟业
		{
			internal get { } //Length: 11
			internal set { } //Length: 30
		}

		[JsonIgnore]
		internal Dictionary<Int32, 丄世丐丐丗丑丒世丙> 业世七丛丗下丐丌丕
		{
			internal get { } //Length: 5
			internal set { } //Length: 13
		}

		[JsonIgnore]
		internal 丂七丙丟丛东丄丑丑 丞丏三专丒三世丐丛
		{
			internal get { } //Length: 35
			internal set { } //Length: 42
		}

		public 且丁丐万丙业东丕丄() { }

		internal void 不下业且一七丒上丏(Dictionary<Int32, 丄世丐丐丗丑丒世丙> 丞丟丟上七丗不下丐) { }

		internal 丂七丙丟丛东丄丑丑 不丘东丑丘上丛丈丒() { }

		internal void 与万丕万丛东下丄丙(int 丞丟丟上七丗不下丐) { }

		internal int 丒丅且业丁且不万且() { }

		internal void 世丘上丞三不丒丛上(丂七丙丟丛东丄丑丑 丞丟丟上七丗不下丐) { }

		internal Dictionary<Int32, 丄世丐丐丗丑丒世丙> 丟一不丑丂丕东丑丂() { }

	}

	[JsonProperty("s")]
	internal int _seasonId; //Field offset: 0x10
	[JsonProperty(PropertyName = "p", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal int _checkPurchasesInterval; //Field offset: 0x14
	[JsonProperty("c")]
	internal List<丞丐七业业丌丛一丈> _cells; //Field offset: 0x18
	[JsonProperty("d")]
	internal List<三丝丄丑丈不不丁丅> _dropRules; //Field offset: 0x20
	[JsonProperty("cc")]
	internal Dictionary<Int32, List`1<丂七丙丟丛东丄丑丑>> _currencyConvertation; //Field offset: 0x28
	[JsonProperty("ur")]
	internal 万丙丗丅丌丟万丂丟 _upgradeRules; //Field offset: 0x30
	[JsonProperty("br")]
	internal Dictionary<ItemRarity, Dictionary`2<Int32, 丁丕三丟业丟七专不>> _buyRewards; //Field offset: 0x38
	[JsonProperty("rp")]
	internal 且丁丐万丙业东丕丄 _refreshParameters; //Field offset: 0x40

	[JsonIgnore]
	internal Dictionary<Int32, List`1<丂七丙丟丛东丄丑丑>> 一丑三丌丆丏东三丝
	{
		internal get { } //Length: 5
		internal set { } //Length: 13
	}

	[JsonIgnore]
	internal 万丙丗丅丌丟万丂丟 丅不丛丗丂万丟丈丛
	{
		internal get { } //Length: 5
		internal set { } //Length: 13
	}

	[JsonIgnore]
	internal 且丁丐万丙业东丕丄 不东世丄丆万丞丗七
	{
		internal get { } //Length: 5
		internal set { } //Length: 13
	}

	[JsonIgnore]
	public int 不丞丆万丝丆一丙丁
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[JsonIgnore]
	internal Dictionary<ItemRarity, Dictionary`2<Int32, 丁丕三丟业丟七专不>> 丏丅与丐丄丈不七丘
	{
		internal get { } //Length: 5
		internal set { } //Length: 13
	}

	[JsonIgnore]
	internal List<三丝丄丑丈不不丁丅> 且丅三不丏丘丟丄七
	{
		internal get { } //Length: 5
		internal set { } //Length: 13
	}

	[JsonIgnore]
	internal int 丕丕丁世丙万丑丟东
	{
		internal get { } //Length: 4
		internal set { } //Length: 4
	}

	[JsonIgnore]
	internal List<丞丐七业业丌丛一丈> 世丆丐丒丑丞丞丆丑
	{
		internal get { } //Length: 5
		internal set { } //Length: 13
	}

	public 丂世丈一丕丈不丗丘() { }

	internal 且丁丐万丙业东丕丄 丁世世丐不丟下丐下() { }

	internal List<丞丐七业业丌丛一丈> 丄丂且丌且与丆丗丅() { }

	internal List<三丝丄丑丈不不丁丅> 丅专丁丐丗丁丕丐与() { }

	internal void 丅丛万丄上上不丑七(List<丞丐七业业丌丛一丈> 丞丟丟上七丗不下丐) { }

	internal int 三丙丞上丌东丌业丄() { }

	public void 上三业丙七且丒且丆(int 丞丟丟上七丗不下丐) { }

	internal void 与三万丛丂且万丄丄(Dictionary<ItemRarity, Dictionary`2<Int32, 丁丕三丟业丟七专不>> 丞丟丟上七丗不下丐) { }

	internal void 与丌丑专丅不丂丁上(int 丞丟丟上七丗不下丐) { }

	internal void 丐丒丅七丟丟丁丝丏(且丁丐万丙业东丕丄 丞丟丟上七丗不下丐) { }

	internal void 丒丘不丈下一业丆与(Dictionary<Int32, List`1<丂七丙丟丛东丄丑丑>> 丞丟丟上七丗不下丐) { }

	internal void 专业丁丒丛丑东丘业(万丙丗丅丌丟万丂丟 丞丟丟上七丗不下丐) { }

	internal 万丙丗丅丌丟万丂丟 丗丈丟下丗一丄丁丐() { }

	internal void 且丗且丒丆丛丅丟世(List<三丝丄丑丈不不丁丅> 丞丟丟上七丗不下丐) { }

	internal Dictionary<ItemRarity, Dictionary`2<Int32, 丁丕三丟业丟七专不>> 世丄丏丞丑业与丕专() { }

	internal Dictionary<Int32, List`1<丂七丙丟丛东丄丑丑>> 丟丂业丟东丆丏丁丛() { }

	public int 丟丈上万丐丌不不七() { }

}
