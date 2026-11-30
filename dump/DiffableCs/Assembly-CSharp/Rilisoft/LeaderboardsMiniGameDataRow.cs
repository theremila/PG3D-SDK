namespace Rilisoft;

public class LeaderboardsMiniGameDataRow
{
	[JsonProperty("i", NullValueHandling = NullValueHandling::Ignore (1))]
	public int Id; //Field offset: 0x10
	[JsonProperty("n", NullValueHandling = NullValueHandling::Ignore (1))]
	public string PlayerName; //Field offset: 0x18
	[JsonProperty("l", NullValueHandling = NullValueHandling::Ignore (1))]
	public int Rank; //Field offset: 0x20
	[JsonProperty("s", NullValueHandling = NullValueHandling::Ignore (1))]
	public int Scores; //Field offset: 0x24

	public LeaderboardsMiniGameDataRow() { }

}
