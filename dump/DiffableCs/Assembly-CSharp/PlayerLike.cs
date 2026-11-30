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
	internal 下东下东丌丆世一丄 likeType; //Field offset: 0x28

	[JsonConstructor]
	internal PlayerLike(string 专世丅丝专不丗丂丆, string 丂与丐丗丒丆东丗且, long 东丂不丟丞丙丐世专, 下东下东丌丆世一丄 丄与下丐丗丒丌世不) { }

}
