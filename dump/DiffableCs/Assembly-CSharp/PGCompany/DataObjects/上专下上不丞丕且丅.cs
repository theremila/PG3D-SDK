namespace PGCompany.DataObjects;

[一七七丙丕丘丏东下(ConfigId::TutorialTasks (195), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
[一七七丙丕丘丏东下(ConfigId::TutorialTasksB (211), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal sealed class 上专下上不丞丕且丅
{
	public sealed class 丆丛丏且且一丅东与
	{
		[JsonProperty("s", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 Stage; //Field offset: 0x10
		[JsonProperty("i", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丑丗丂丝丗丕三专 Index; //Field offset: 0x18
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
		internal 万丕丁世专三七丑下 TransitionSettings; //Field offset: 0x40
		[JsonProperty("r", ItemConverterType = typeof(丏丝且三与东丆丏万))]
		internal List<上丕丂业丈丐七丆上> Rewards; //Field offset: 0x48

		public 丆丛丏且且一丅东与() { }

	}

	[JsonProperty("ts", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丆丛丏且且一丅东与> TaskSettings; //Field offset: 0x10

	public 上专下上不丞丕且丅() { }

}
