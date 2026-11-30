namespace PGCompany;

internal struct ClanStoreBuffSetting
{
	[JsonProperty("sid")]
	private 丁丕三丟业丟七专不 _indexContainer; //Field offset: 0x0
	[JsonProperty("pb")]
	internal 丂七丙丟丛东丄丑丑 PriceBuy; //Field offset: 0x8
	[JsonProperty("pg")]
	internal 丂七丙丟丛东丄丑丑 PriceGift; //Field offset: 0x48
	[JsonProperty("sb")]
	internal 丁丕三丟业丟七专不 SecondsBuy; //Field offset: 0x88
	[JsonProperty("sg")]
	internal 丁丕三丟业丟七专不 SecondsGift; //Field offset: 0x90
	[JsonProperty("sf")]
	internal 丁丕三丟业丟七专不 SecondsFree; //Field offset: 0x98
	[JsonProperty("ad")]
	private 丁丕三丟业丟七专不 _availabilityDependent; //Field offset: 0xA0
	[JsonProperty("ne")]
	private 丁丕三丟业丟七专不 _notifyOnEnd; //Field offset: 0xA8
	[JsonProperty("nt")]
	internal List<丁丕三丟业丟七专不> NotifyTimesToEnd; //Field offset: 0xB0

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

	internal void set_Index(int 丞丟丟上七丗不下丐) { }

}
