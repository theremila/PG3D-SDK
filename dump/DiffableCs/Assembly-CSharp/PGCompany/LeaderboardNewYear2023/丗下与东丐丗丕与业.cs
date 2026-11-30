namespace PGCompany.LeaderboardNewYear2023;

[JsonObject(MemberSerialization::OptIn (1))]
internal sealed class 丗下与东丐丗丕与业
{
	[JsonProperty("pl")]
	internal 丁丕三丟业丟七专不 place; //Field offset: 0x10
	[JsonProperty("n")]
	internal string name; //Field offset: 0x18
	[JsonProperty("po")]
	internal 丁丕三丟业丟七专不 points; //Field offset: 0x20
	[JsonProperty("id")]
	internal int pixelId; //Field offset: 0x28
	[JsonProperty("pt")]
	internal 丁丕三丟业丟七专不 pointsTime; //Field offset: 0x2C
	[JsonProperty("max_po")]
	internal Nullable<丁丕三丟业丟七专不> maxPoints; //Field offset: 0x34
	[JsonProperty("lg")]
	internal Nullable<Int32> league; //Field offset: 0x40
	[JsonProperty("fr")]
	internal Nullable<Int32> frame; //Field offset: 0x48
	[JsonProperty("dy")]
	internal Nullable<Int32> dynamics; //Field offset: 0x50
	[JsonProperty("nb")]
	internal Nullable<Boolean> newBattler; //Field offset: 0x58
	[JsonProperty("spl")]
	internal Nullable<Int32> serverPlace; //Field offset: 0x5C

	internal int 七丏丒上丟丄丞东丛
	{
		internal get { } //Length: 78
	}

	public 丗下与东丐丗丕与业() { }

	public 丗下与东丐丗丕与业(丗下与东丐丗丕与业 丝丆丈丌丟丄丑下丌) { }

	internal int 三丏七丆丘不丙七丞() { }

	internal Nullable<Int32> 丌一且丌丕丟丄东业() { }

	[OnDeserialized]
	private void 丝业丝一与丕丞七丈(StreamingContext 丁与丆丞且丄七下与) { }

}
