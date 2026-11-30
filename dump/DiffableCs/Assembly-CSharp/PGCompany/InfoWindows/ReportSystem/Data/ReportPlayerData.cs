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

	public ReportPlayerData(int 且丝丝丂丙上丟丁万, ReportCountExpiration 丑下下丆丗上东专丙, List<ReportedPlayerExpiration> 世上东万七丌丏万丈) { }

}
