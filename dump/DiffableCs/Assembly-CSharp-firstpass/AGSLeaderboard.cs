//Type is in global namespace

public class AGSLeaderboard
{
	public string name; //Field offset: 0x10
	public string id; //Field offset: 0x18
	public string displayText; //Field offset: 0x20
	public string scoreFormat; //Field offset: 0x28
	public string imageUrl; //Field offset: 0x30

	public AGSLeaderboard() { }

	public static AGSLeaderboard fromHashtable(Hashtable hashtable) { }

	public static AGSLeaderboard GetBlankLeaderboard() { }

	public virtual string ToString() { }

}
