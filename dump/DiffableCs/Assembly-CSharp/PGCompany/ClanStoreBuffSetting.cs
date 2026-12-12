namespace PGCompany;

internal struct ClanStoreBuffSetting
{
	[JsonProperty("sid")]
	private 丑丑丗丂丝丗丕三专 _indexContainer; //Field offset: 0x0
	[JsonProperty("pb")]
	internal 上丕丂业丈丐七丆上 PriceBuy; //Field offset: 0x8
	[JsonProperty("pg")]
	internal 上丕丂业丈丐七丆上 PriceGift; //Field offset: 0x48
	[JsonProperty("sb")]
	internal 丑丑丗丂丝丗丕三专 SecondsBuy; //Field offset: 0x88
	[JsonProperty("sg")]
	internal 丑丑丗丂丝丗丕三专 SecondsGift; //Field offset: 0x90
	[JsonProperty("sf")]
	internal 丑丑丗丂丝丗丕三专 SecondsFree; //Field offset: 0x98
	[JsonProperty("ad")]
	private 丑丑丗丂丝丗丕三专 _availabilityDependent; //Field offset: 0xA0
	[JsonProperty("ne")]
	private 丑丑丗丂丝丗丕三专 _notifyOnEnd; //Field offset: 0xA8
	[JsonProperty("nt")]
	internal List<丑丑丗丂丝丗丕三专> NotifyTimesToEnd; //Field offset: 0xB0

	internal bool AvailabilityDependent
	{
		internal get { } //Length: 88
	}

	internal int Index
	{
		internal get { } //Length: 7
		internal set { } //Length: 29
	}

	internal bool NotifyOnEnd
	{
		internal get { } //Length: 88
	}

	internal bool get_AvailabilityDependent() { }

	internal int get_Index() { }

	internal bool get_NotifyOnEnd() { }

	internal void set_Index(int 丞丟丙丅下万丒丙七) { }

}
