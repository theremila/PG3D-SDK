namespace PGCompany;

internal class ModulesContainer
{
	public class 丈东三丁丒丈丕丛丏
	{
		public class 万丅一丅丗丗专丌丁
		{
			[JsonProperty(PropertyName = "t", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
			internal ModuleType Type; //Field offset: 0x10
			[JsonProperty(PropertyName = "c", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
			internal ModuleCategory Category; //Field offset: 0x14

			public 万丅一丅丗丗专丌丁() { }

		}

		[JsonProperty("m")]
		internal List<万丅一丅丗丗专丌丁> Modules; //Field offset: 0x10
		[JsonProperty("g")]
		internal string Gadget; //Field offset: 0x18

		internal bool 一业万业丄业丕丙丞
		{
			internal get { } //Length: 77
		}

		internal List<且丑一丄丄丁丌丆丕> 不下丆丘丐丌丅丙下
		{
			internal get { } //Length: 801
		}

		internal string 丏丄丞一丕丝且与丝
		{
			internal get { } //Length: 185
		}

		public 丈东三丁丒丈丕丛丏() { }

		internal string 上丈七专丙丘丗专丑() { }

		internal bool 丑业丂丕东下万丄与() { }

		internal List<且丑一丄丄丁丌丆丕> 专丁且丑万丆丁丌世() { }

	}

	public class 丗丞万丂且东丕丏丗
	{
		[JsonProperty("l")]
		internal 丁丕三丟业丟七专不 Level; //Field offset: 0x10
		[JsonProperty("c")]
		internal 丁丕三丟业丟七专不 Capacity; //Field offset: 0x18
		[JsonProperty("w")]
		internal Dictionary<ItemRarity, List`1<丁丕三丟业丟七专不>> Weights; //Field offset: 0x20

		public 丗丞万丂且东丕丏丗() { }

	}

	[JsonProperty("modules")]
	internal List<ModuleDataV1> Modules_v1; //Field offset: 0x10
	[JsonProperty("modules_v2")]
	internal List<ModuleData> Modules_v2; //Field offset: 0x18
	[JsonProperty("storage")]
	internal List<不下丛丝上丙丘丁万> Storages; //Field offset: 0x20
	[JsonProperty("energy")]
	internal List<丗丞万丂且东丕丏丗> Energyes; //Field offset: 0x28
	[JsonProperty("common")]
	internal 丟丆丌丗上丏丛丁丅 CommonSettings; //Field offset: 0x30
	[JsonProperty("migrate")]
	internal GenerationPropertyes MigrateProperties; //Field offset: 0x38
	[JsonProperty("sets")]
	internal List<丈东三丁丒丈丕丛丏> Sets; //Field offset: 0x40

	public ModulesContainer() { }

}
