//Type is in global namespace

public class AGSPlayer
{
	private const string aliasKey; //Field offset: 0x0
	private const string playerIdKey; //Field offset: 0x0
	private const string avatarUrlKey; //Field offset: 0x0
	public readonly string alias; //Field offset: 0x10
	public readonly string playerId; //Field offset: 0x18
	public readonly string avatarUrl; //Field offset: 0x20

	private AGSPlayer(string alias, string playerId, string avatarUrl) { }

	public static AGSPlayer BlankPlayerWithID(string playerId) { }

	public static AGSPlayer fromHashtable(Hashtable playerDataAsHashtable) { }

	public static AGSPlayer GetBlankPlayer() { }

	public virtual string ToString() { }

}
