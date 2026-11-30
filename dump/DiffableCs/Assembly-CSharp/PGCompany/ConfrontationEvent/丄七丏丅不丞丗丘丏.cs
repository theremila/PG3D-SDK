namespace PGCompany.ConfrontationEvent;

internal sealed class 丄七丏丅不丞丗丘丏
{
	[JsonProperty("i")]
	internal int Id; //Field offset: 0x10
	[JsonProperty("d")]
	internal DateTime Date; //Field offset: 0x18
	[JsonProperty("p")]
	internal int Percent; //Field offset: 0x20
	[JsonProperty("po")]
	internal int Points; //Field offset: 0x24
	[CanBeNull]
	[JsonProperty("r")]
	internal List<丂七丙丟丛东丄丑丑> Items; //Field offset: 0x28

	public 丄七丏丅不丞丗丘丏() { }

}
