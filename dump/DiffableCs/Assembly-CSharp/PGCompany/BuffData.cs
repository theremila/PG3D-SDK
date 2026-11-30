namespace PGCompany;

internal sealed class BuffData
{
	[JsonProperty("t")]
	internal OfferItemType Type; //Field offset: 0x10
	[JsonProperty("id")]
	internal string Id; //Field offset: 0x18
	[JsonProperty("sid")]
	private 丁丕三丟业丟七专不 _indexContainer; //Field offset: 0x20
	[JsonProperty("p")]
	internal List<丝万专丙丈上丏丞上> Properties; //Field offset: 0x28

	internal int Index
	{
		internal get { } //Length: 11
		internal set { } //Length: 30
	}

	public BuffData() { }

	internal int get_Index() { }

	internal void set_Index(int 丞丟丟上七丗不下丐) { }

}
