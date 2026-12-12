namespace Rilisoft;

public class GameCurrencyData
{
	[JsonConverter(typeof(丏且丝丛下丒下丏万))]
	[JsonProperty(PropertyName = "c", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丘丒七万丁丅下且丆 _currency; //Field offset: 0x10
	[JsonConverter(typeof(丏且丝丛下丒下丏万))]
	[JsonProperty(PropertyName = "p", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丘丒七万丁丅下且丆 _price; //Field offset: 0x18
	[JsonProperty(PropertyName = "d", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal int _discount; //Field offset: 0x20
	[CompilerGenerated]
	private 丘丒七万丁丅下且丆 <OldCurrency>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private 不丟丄三丞丑丛丏丘 <ExtendedReward>k__BackingField; //Field offset: 0x30

	[JsonIgnore]
	internal int CoinsPrice
	{
		internal get { } //Length: 156
	}

	[JsonIgnore]
	internal 丘丒七万丁丅下且丆 Currency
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
	internal 不丟丄三丞丑丛丏丘 ExtendedReward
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
	internal 不丙一丌丏丆丛丈丅 MarketProduct
	{
		internal get { } //Length: 701
	}

	[JsonIgnore]
	internal 丘丒七万丁丅下且丆 OldCurrency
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
	internal 丘丒七万丁丅下且丆 Price
	{
		internal get { } //Length: 5
	}

	[JsonIgnore]
	internal int RealPrice
	{
		internal get { } //Length: 105
	}

	internal GameCurrencyData() { }

	internal GameCurrencyData(丘丒七万丁丅下且丆 丕丑丂丛业丅东丐丙, 丘丒七万丁丅下且丆 丈丁不丟丅丙丌丄业) { }

	internal GameCurrencyData(int 世丒与专丁丙一丅丌, string 丕丑丂丛业丅东丐丙, int 丈丁不丟丅丙丌丄业, string 与与东丄七不一丗与) { }

	internal int get_CoinsPrice() { }

	internal 丘丒七万丁丅下且丆 get_Currency() { }

	internal int get_CurrencyCount() { }

	internal int get_Discount() { }

	[CompilerGenerated]
	internal 不丟丄三丞丑丛丏丘 get_ExtendedReward() { }

	internal int get_GemsPrice() { }

	internal 不丙一丌丏丆丛丈丅 get_MarketProduct() { }

	[CompilerGenerated]
	internal 丘丒七万丁丅下且丆 get_OldCurrency() { }

	internal int get_OldCurrencyCount() { }

	internal 丘丒七万丁丅下且丆 get_Price() { }

	internal int get_RealPrice() { }

	internal void set_Discount(int 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal void set_ExtendedReward(不丟丄三丞丑丛丏丘 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal void set_OldCurrency(丘丒七万丁丅下且丆 丞丟丙丅下万丒丙七) { }

	internal string 万一东丌丈不世万丏() { }

}
