namespace PGCompany.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::TutorialTasks (195), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
[丑丗丐丈下丂丑丕与(ConfigId::TutorialTasksB (211), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal sealed class 丛一三与丘不丙三下
{
	public sealed class 丒东丘丁丁东丁七丁
	{
		[JsonProperty("s", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 Stage; //Field offset: 0x10
		[JsonProperty("i", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 Index; //Field offset: 0x18
		[DefaultValue(null)]
		[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Title; //Field offset: 0x20
		[DefaultValue(null)]
		[JsonProperty("d", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Description; //Field offset: 0x28
		[JsonProperty("tx", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Texture; //Field offset: 0x30
		[JsonProperty("ap", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal GameTaskActionSettings ActionSettings; //Field offset: 0x38
		[JsonProperty("ts", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 业丌丛丑丆三丁丙一 TransitionSettings; //Field offset: 0x40
		[JsonProperty("r", ItemConverterType = typeof(丒丒丙丘七不东丞丏))]
		internal List<丂七丙丟丛东丄丑丑> Rewards; //Field offset: 0x48

		public 丒东丘丁丁东丁七丁() { }

	}

	[JsonProperty("ts", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丒东丘丁丁东丁七丁> TaskSettings; //Field offset: 0x10

	public 丛一三与丘不丙三下() { }

}
