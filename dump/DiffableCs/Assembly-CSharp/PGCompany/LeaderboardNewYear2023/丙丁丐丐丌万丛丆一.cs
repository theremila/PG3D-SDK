namespace PGCompany.LeaderboardNewYear2023;

[JsonObject(MemberSerialization::OptIn (1))]
internal sealed class 丙丁丐丐丌万丛丆一
{
	[JsonProperty("pl")]
	internal 丑丑丗丂丝丗丕三专 place; //Field offset: 0x10
	[JsonProperty("n")]
	internal string name; //Field offset: 0x18
	[JsonProperty("po")]
	internal 丑丑丗丂丝丗丕三专 points; //Field offset: 0x20
	[JsonProperty("id")]
	internal int pixelId; //Field offset: 0x28
	[JsonProperty("pt")]
	internal 丑丑丗丂丝丗丕三专 pointsTime; //Field offset: 0x2C
	[JsonProperty("max_po")]
	internal Nullable<丑丑丗丂丝丗丕三专> maxPoints; //Field offset: 0x34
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

	internal int 下七丈丝丗丕丙丂且
	{
		internal get { } //Length: 78
	}

	public 丙丁丐丐丌万丛丆一() { }

	public 丙丁丐丐丌万丛丆一(丙丁丐丐丌万丛丆一 一丐丈世丐世丙丙一) { }

	[OnDeserialized]
	private void 一丄下丌三丌丑丘丗(StreamingContext 丁丝七丟丅丑丁丛丌) { }

	internal Nullable<Int32> 与丌丗丝丂一丐丞丞() { }

	internal int 丒且丆丕丌七丟丆丘() { }

}
