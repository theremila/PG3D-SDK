namespace PGCompany.DataObjects;

[一七七丙丕丘丏东下(ConfigId::SteamInapp (198), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal sealed class 业专丂丁丕丑东下丏
{
	public sealed class 丂且丞丌丄丙丕丂丒
	{
		[JsonProperty("v")]
		internal decimal price; //Field offset: 0x10
		[JsonProperty("r")]
		internal string currency; //Field offset: 0x20
		[JsonProperty("c")]
		internal string clientPrice; //Field offset: 0x28
		[JsonProperty("s")]
		internal int serverPrice; //Field offset: 0x30

		public 丂且丞丌丄丙丕丂丒() { }

	}

	public sealed class 业丕上上丄业世东丁
	{
		[JsonProperty("ii")]
		internal int IndexID; //Field offset: 0x10
		[JsonProperty("l")]
		internal string localization; //Field offset: 0x18
		[JsonProperty("p")]
		internal Dictionary<String, 丂且丞丌丄丙丕丂丒> prices; //Field offset: 0x20

		public 业丕上上丄业世东丁() { }

	}

	[JsonProperty("i")]
	internal Dictionary<String, 业丕上上丄业世东丁> inapps; //Field offset: 0x10

	public 业专丂丁丕丑东下丏() { }

}
