namespace PGCompany;

internal class ModulesContainer
{
	public class 且丂丕丕专丁丘丈丏
	{
		[JsonProperty("l")]
		internal 丑丑丗丂丝丗丕三专 Level; //Field offset: 0x10
		[JsonProperty("c")]
		internal 丑丑丗丂丝丗丕三专 Capacity; //Field offset: 0x18
		[JsonProperty("w")]
		internal Dictionary<ItemRarity, List`1<丑丑丗丂丝丗丕三专>> Weights; //Field offset: 0x20

		public 且丂丕丕专丁丘丈丏() { }

	}

	public class 业丕丏万丙且丐世丟
	{
		public class 不不东丗且丐上丗丄
		{
			[JsonProperty(PropertyName = "t", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
			internal ModuleType Type; //Field offset: 0x10
			[JsonProperty(PropertyName = "c", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
			internal ModuleCategory Category; //Field offset: 0x14

			public 不不东丗且丐上丗丄() { }

		}

		[JsonProperty("m")]
		internal List<不不东丗且丐上丗丄> Modules; //Field offset: 0x10
		[JsonProperty("g")]
		internal string Gadget; //Field offset: 0x18

		internal bool 下丐东丕丐丆丄丏丏
		{
			internal get { } //Length: 77
		}

		internal string 且三丄三丐一七丑七
		{
			internal get { } //Length: 185
		}

		internal List<丞丙丄不东丘下丕丆> 丞丌三丝丌三丒丆与
		{
			internal get { } //Length: 801
		}

		public 业丕丏万丙且丐世丟() { }

		internal bool 且丄丈丑丛丈丟丏丂() { }

		internal string 丕丂丌七不丑万丌丒() { }

		internal List<丞丙丄不东丘下丕丆> 丙下丄不上丑丝上丂() { }

	}

	[JsonProperty("modules")]
	internal List<ModuleDataV1> Modules_v1; //Field offset: 0x10
	[JsonProperty("modules_v2")]
	internal List<ModuleData> Modules_v2; //Field offset: 0x18
	[JsonProperty("storage")]
	internal List<东与丕丕丙丞丌丛且> Storages; //Field offset: 0x20
	[JsonProperty("energy")]
	internal List<且丂丕丕专丁丘丈丏> Energyes; //Field offset: 0x28
	[JsonProperty("common")]
	internal 专丏一东丁丐丂专丄 CommonSettings; //Field offset: 0x30
	[JsonProperty("migrate")]
	internal GenerationPropertyes MigrateProperties; //Field offset: 0x38
	[JsonProperty("sets")]
	internal List<业丕丏万丙且丐世丟> Sets; //Field offset: 0x40

	public ModulesContainer() { }

}
