namespace PGCompany.InfoWindows.ReportSystem.Data;

internal class ReportedPlayerExpiration : ExpirationDataValue
{
	[JsonProperty("i")]
	public int playerId; //Field offset: 0x18
	[JsonProperty("r")]
	public 且丗丆丗丝上丞世丞 reportType; //Field offset: 0x1C
	[JsonProperty("a")]
	public bool isAi; //Field offset: 0x1D

	public ReportedPlayerExpiration(int 丙丁丆专丘丆与丌上, long 丛丌七丞丁专下七丘, 且丗丆丗丝上丞世丞 七丅下丐丆丒丞丛丄, bool 丄丅世专丏专丙丗丆) { }

}
