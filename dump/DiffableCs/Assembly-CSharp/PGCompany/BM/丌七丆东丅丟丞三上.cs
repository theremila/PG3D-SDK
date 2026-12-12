namespace PGCompany.BM;

[JsonObject(MemberSerialization::OptIn (1))]
[一七七丙丕丘丏东下(ConfigId::BlackMarket_1 (87), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
[一七七丙丕丘丏东下(ConfigId::BlackMarket_2 (98), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal sealed class 丌七丆东丅丟丞三上
{
	public class 世丁不上丘丆专丗丅
	{
		public class 丒丈丁一丆丅世丏丈
		{
			[JsonProperty("fu")]
			internal 丑丑丗丂丝丗丕三专 _freeRefreshes; //Field offset: 0x10
			[JsonProperty("pu")]
			internal 丑丑丗丂丝丗丕三专 _paidRefreshes; //Field offset: 0x18

			[JsonIgnore]
			internal int 丅与万三丆丟丒且万
			{
				internal get { } //Length: 11
				internal set { } //Length: 30
			}

			[JsonIgnore]
			internal int 丙丒丒丗丞丗业专丅
			{
				internal get { } //Length: 11
				internal set { } //Length: 30
			}

			public 丒丈丁一丆丅世丏丈() { }

			internal int 一丕一万丈丏一丛丞() { }

			internal int 下丆丕七万丏七丌专() { }

			internal void 丗丏丙万丄丏丙丑丆(int 丞丟丙丅下万丒丙七) { }

			internal void 丘丘丝丌丁丂丄一丒(int 丞丟丙丅下万丒丙七) { }

		}

		[JsonProperty("p")]
		internal 上丕丂业丈丐七丆上 _basePrice; //Field offset: 0x10
		[JsonProperty("m")]
		internal 丑丑丗丂丝丗丕三专 _priceMyltiplier; //Field offset: 0x50
		[JsonProperty("rc")]
		internal Dictionary<Int32, 丒丈丁一丆丅世丏丈> _levelRefreshCounts; //Field offset: 0x58

		[JsonIgnore]
		internal Dictionary<Int32, 丒丈丁一丆丅世丏丈> 一东专东丞丟东丁丛
		{
			internal get { } //Length: 5
			internal set { } //Length: 13
		}

		[JsonIgnore]
		internal int 下业且丟七丆上丘丁
		{
			internal get { } //Length: 11
			internal set { } //Length: 30
		}

		[JsonIgnore]
		internal 上丕丂业丈丐七丆上 丝丙丂世专与丌世丙
		{
			internal get { } //Length: 35
			internal set { } //Length: 42
		}

		public 世丁不上丘丆专丗丅() { }

		internal void 一丅业丂东丌丁东丅(int 丞丟丙丅下万丒丙七) { }

		internal 上丕丂业丈丐七丆上 丅且三丆七万上三丌() { }

		internal void 下专不与丅丒丁且丘(Dictionary<Int32, 丒丈丁一丆丅世丏丈> 丞丟丙丅下万丒丙七) { }

		internal int 业下丈丒三东一万三() { }

		internal void 丛丘丂上丟专丘丌丗(上丕丂业丈丐七丆上 丞丟丙丅下万丒丙七) { }

		internal Dictionary<Int32, 丒丈丁一丆丅世丏丈> 丟丆丂丟丌专丗且丘() { }

	}

	[JsonProperty("s")]
	internal int _seasonId; //Field offset: 0x10
	[JsonProperty(PropertyName = "p", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal int _checkPurchasesInterval; //Field offset: 0x14
	[JsonProperty("c")]
	internal List<丟丕丕丁万丛丟三丙> _cells; //Field offset: 0x18
	[JsonProperty("d")]
	internal List<专丞丘业不丏不丝万> _dropRules; //Field offset: 0x20
	[JsonProperty("cc")]
	internal Dictionary<Int32, List`1<上丕丂业丈丐七丆上>> _currencyConvertation; //Field offset: 0x28
	[JsonProperty("ur")]
	internal 丏丟丝丝丂一丏万七 _upgradeRules; //Field offset: 0x30
	[JsonProperty("br")]
	internal Dictionary<ItemRarity, Dictionary`2<Int32, 丑丑丗丂丝丗丕三专>> _buyRewards; //Field offset: 0x38
	[JsonProperty("rp")]
	internal 世丁不上丘丆专丗丅 _refreshParameters; //Field offset: 0x40

	[JsonIgnore]
	internal List<专丞丘业不丏不丝万> 丄万丐丛七与丘三丌
	{
		internal get { } //Length: 5
		internal set { } //Length: 13
	}

	[JsonIgnore]
	internal Dictionary<Int32, List`1<上丕丂业丈丐七丆上>> 万一丛一丞丗丌上丝
	{
		internal get { } //Length: 5
		internal set { } //Length: 13
	}

	[JsonIgnore]
	internal 丏丟丝丝丂一丏万七 上丛丒上上一下业丁
	{
		internal get { } //Length: 5
		internal set { } //Length: 13
	}

	[JsonIgnore]
	internal List<丟丕丕丁万丛丟三丙> 下丞丟丁万丞东丏丞
	{
		internal get { } //Length: 5
		internal set { } //Length: 13
	}

	[JsonIgnore]
	public int 丒三丒丅丌世与三与
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[JsonIgnore]
	internal int 丘丘且丏万丂与上丂
	{
		internal get { } //Length: 4
		internal set { } //Length: 4
	}

	[JsonIgnore]
	internal 世丁不上丘丆专丗丅 丘丙丑丕丌丄丘丟七
	{
		internal get { } //Length: 5
		internal set { } //Length: 13
	}

	[JsonIgnore]
	internal Dictionary<ItemRarity, Dictionary`2<Int32, 丑丑丗丂丝丗丕三专>> 丟业万丑丄丐不不丐
	{
		internal get { } //Length: 5
		internal set { } //Length: 13
	}

	public 丌七丆东丅丟丞三上() { }

	public int 丁丝丟下丝七丅三丒() { }

	internal int 七专世万丆且与不东() { }

	internal 丏丟丝丝丂一丏万七 丆且丗专丂丗丌丆丗() { }

	public void 万万一丈不下丝丗丞(int 丞丟丙丅下万丒丙七) { }

	internal List<丟丕丕丁万丛丟三丙> 丈丈丂上丕丙丑上丆() { }

	internal List<专丞丘业不丏不丝万> 不丕丈世丒丄与丘世() { }

	internal void 与丟丝世丏万丄上下(List<专丞丘业不丏不丝万> 丞丟丙丅下万丒丙七) { }

	internal void 丐世三丛七丆丙专上(List<丟丕丕丁万丛丟三丙> 丞丟丙丅下万丒丙七) { }

	internal 世丁不上丘丆专丗丅 丕世丄丛丏丈丏万下() { }

	internal void 世丈七东万万丝丒一(int 丞丟丙丅下万丒丙七) { }

	internal void 丘上丂三东业业丆丑(Dictionary<ItemRarity, Dictionary`2<Int32, 丑丑丗丂丝丗丕三专>> 丞丟丙丅下万丒丙七) { }

	internal void 丘丐三丝丄丏且丙丝(世丁不上丘丆专丗丅 丞丟丙丅下万丒丙七) { }

	internal Dictionary<ItemRarity, Dictionary`2<Int32, 丑丑丗丂丝丗丕三专>> 丛丌且与七丄且三丕() { }

	internal void 东世丟丐丅丒丄丒不(丏丟丝丝丂一丏万七 丞丟丙丅下万丒丙七) { }

	internal Dictionary<Int32, List`1<上丕丂业丈丐七丆上>> 丟下万丛专丐丂丄七() { }

	internal void 丟丌与与丏丏一东丄(Dictionary<Int32, List`1<上丕丂业丈丐七丆上>> 丞丟丙丅下万丒丙七) { }

}
