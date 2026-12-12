namespace PGCompany.InfoWindows.ReportSystem.Data;

internal sealed class ReportPlayerData
{
	[JsonProperty("l")]
	public int limit; //Field offset: 0x10
	[JsonProperty("c")]
	public ReportCountExpiration reportCount; //Field offset: 0x18
	[JsonProperty("r")]
	public List<ReportedPlayerExpiration> reports; //Field offset: 0x20

	public ReportPlayerData() { }

	public ReportPlayerData(int 丁丅丆丛丅丟丈世丁, ReportCountExpiration 丘且世七丞丒不且不, List<ReportedPlayerExpiration> 丑业业与世丑下且丈) { }

}
