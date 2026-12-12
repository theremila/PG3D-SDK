namespace PGCompany;

internal sealed class BuffData
{
	[JsonProperty("t")]
	internal OfferItemType Type; //Field offset: 0x10
	[JsonProperty("id")]
	internal string Id; //Field offset: 0x18
	[JsonProperty("sid")]
	private 丑丑丗丂丝丗丕三专 _indexContainer; //Field offset: 0x20
	[JsonProperty("p")]
	internal List<丟丕丆丑丞丏世丂万> Properties; //Field offset: 0x28

	internal int Index
	{
		internal get { } //Length: 11
		internal set { } //Length: 30
	}

	public BuffData() { }

	internal int get_Index() { }

	internal void set_Index(int 丞丟丙丅下万丒丙七) { }

}
