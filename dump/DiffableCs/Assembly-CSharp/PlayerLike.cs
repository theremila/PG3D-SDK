//Type is in global namespace

internal class PlayerLike
{
	[JsonProperty("pId")]
	internal string playerId; //Field offset: 0x10
	[JsonProperty("pName")]
	internal string playerName; //Field offset: 0x18
	[JsonProperty("timeToDel")]
	internal long timeToDelete; //Field offset: 0x20
	[JsonProperty("lType")]
	internal 丙下且东万下与且万 likeType; //Field offset: 0x28

	[JsonConstructor]
	internal PlayerLike(string 三丒丗丙丂一下万万, string 与业世丗不丕丌丆丐, long 不下丝七丂丂丁丄丗, 丙下且东万下与且万 东丅业且丒丄丅下东) { }

}
