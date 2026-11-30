namespace PGCompany.InfoWindows.ReportSystem.Data;

internal class ReportedPlayerExpiration : ExpirationDataValue
{
	[JsonProperty("i")]
	public int playerId; //Field offset: 0x18
	[JsonProperty("r")]
	public 丂与丌丌七丏丒万七 reportType; //Field offset: 0x1C
	[JsonProperty("a")]
	public bool isAi; //Field offset: 0x1D

	public ReportedPlayerExpiration(int 丞丘下三丗且七丄丏, long 丆丁上三丂万丕与下, 丂与丌丌七丏丒万七 专下一丛丙丌东丁丅, bool 丝三丝丏丌丏丝丕与) { }

}
