namespace Rilisoft;

public class GameCurrencyData
{
	[JsonConverter(typeof(下丑丕丈丘丁丕一三))]
	[JsonProperty(PropertyName = "c", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 七丈丂专丐丒丄专东 _currency; //Field offset: 0x10
	[JsonConverter(typeof(下丑丕丈丘丁丕一三))]
	[JsonProperty(PropertyName = "p", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 七丈丂专丐丒丄专东 _price; //Field offset: 0x18
	[JsonProperty(PropertyName = "d", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal int _discount; //Field offset: 0x20
	[CompilerGenerated]
	private 七丈丂专丐丒丄专东 <OldCurrency>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private 丁丁专丙丐东与丛丅 <ExtendedReward>k__BackingField; //Field offset: 0x30

	[JsonIgnore]
	internal int CoinsPrice
	{
		internal get { } //Length: 156
	}

	[JsonIgnore]
	internal 七丈丂专丐丒丄专东 Currency
	{
		internal get { } //Length: 5
	}

	[JsonIgnore]
	internal int CurrencyCount
	{
		internal get { } //Length: 21
	}

	[JsonIgnore]
	internal int Discount
	{
		internal get { } //Length: 4
		internal set { } //Length: 4
	}

	[JsonIgnore]
	internal 丁丁专丙丐东与丛丅 ExtendedReward
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	[JsonIgnore]
	internal int GemsPrice
	{
		internal get { } //Length: 156
	}

	[JsonIgnore]
	internal 且一丘七丑且丛丕一 MarketProduct
	{
		internal get { } //Length: 701
	}

	[JsonIgnore]
	internal 七丈丂专丐丒丄专东 OldCurrency
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	[JsonIgnore]
	internal int OldCurrencyCount
	{
		internal get { } //Length: 21
	}

	[JsonIgnore]
	internal 七丈丂专丐丒丄专东 Price
	{
		internal get { } //Length: 5
	}

	[JsonIgnore]
	internal int RealPrice
	{
		internal get { } //Length: 105
	}

	internal GameCurrencyData() { }

	internal GameCurrencyData(七丈丂专丐丒丄专东 丞东丙丄丑丈专丝丆, 七丈丂专丐丒丄专东 丑与世丈专不丕丛丞) { }

	internal GameCurrencyData(int 万万丈丒七丆上丐丕, string 丞东丙丄丑丈专丝丆, int 丑与世丈专不丕丛丞, string 下丕下丆丛丄丏丂专) { }

	internal int get_CoinsPrice() { }

	internal 七丈丂专丐丒丄专东 get_Currency() { }

	internal int get_CurrencyCount() { }

	internal int get_Discount() { }

	[CompilerGenerated]
	internal 丁丁专丙丐东与丛丅 get_ExtendedReward() { }

	internal int get_GemsPrice() { }

	internal 且一丘七丑且丛丕一 get_MarketProduct() { }

	[CompilerGenerated]
	internal 七丈丂专丐丒丄专东 get_OldCurrency() { }

	internal int get_OldCurrencyCount() { }

	internal 七丈丂专丐丒丄专东 get_Price() { }

	internal int get_RealPrice() { }

	internal void set_Discount(int 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal void set_ExtendedReward(丁丁专丙丐东与丛丅 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal void set_OldCurrency(七丈丂专丐丒丄专东 丞丟丟上七丗不下丐) { }

	internal string 丗七一丘丐下丏丏三() { }

}
