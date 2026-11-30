//Type is in global namespace

public class AGSLeaderboardPercentile
{
	private const string percentileKey; //Field offset: 0x0
	private const string scoreKey; //Field offset: 0x0
	private const string playerKey; //Field offset: 0x0
	public int percentile; //Field offset: 0x10
	public long score; //Field offset: 0x18
	public AGSPlayer player; //Field offset: 0x20

	public AGSLeaderboardPercentile() { }

	public static AGSLeaderboardPercentile fromHashTable(Hashtable percentilesHashtable) { }

	public virtual string ToString() { }

}
