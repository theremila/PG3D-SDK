namespace PGCompany.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::SteamInapp (198), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal sealed class 丁丑丅丟丌专丞且业
{
	public sealed class 与丗丌东丘丁一丆且
	{
		[JsonProperty("ii")]
		internal int IndexID; //Field offset: 0x10
		[JsonProperty("l")]
		internal string localization; //Field offset: 0x18
		[JsonProperty("p")]
		internal Dictionary<String, 东丟丁丝一丌丟丂丛> prices; //Field offset: 0x20

		public 与丗丌东丘丁一丆且() { }

	}

	public sealed class 东丟丁丝一丌丟丂丛
	{
		[JsonProperty("v")]
		internal decimal price; //Field offset: 0x10
		[JsonProperty("r")]
		internal string currency; //Field offset: 0x20
		[JsonProperty("c")]
		internal string clientPrice; //Field offset: 0x28
		[JsonProperty("s")]
		internal int serverPrice; //Field offset: 0x30

		public 东丟丁丝一丌丟丂丛() { }

	}

	[JsonProperty("i")]
	internal Dictionary<String, 与丗丌东丘丁一丆且> inapps; //Field offset: 0x10

	public 丁丑丅丟丌专丞且业() { }

}
