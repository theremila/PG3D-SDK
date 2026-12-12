namespace PGCompany;

[JsonObject(MemberSerialization::OptIn (1))]
[一七七丙丕丘丏东下(ConfigId::TaskBook (50), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal class TaskBookConfig
{
	public class TaskConfig
	{
		[JsonProperty("id")]
		private 丑丑丗丂丝丗丕三专 _idContainer; //Field offset: 0x10
		[JsonProperty("d", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal string Description; //Field offset: 0x18
		[JsonConverter(typeof(世七丟丘丙丞丒丞丝))]
		[JsonProperty("ul", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal 丑丑丗丂丝丗丕三专 UnlockLevel; //Field offset: 0x20
		[JsonProperty("cs", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal GameConditionSettings ConditionSettings; //Field offset: 0x28
		[JsonProperty("ap", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal GameTaskActionSettings ActionSettings; //Field offset: 0x30
		[JsonProperty("ts", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal 万丕丁世专三七丑下 TransitionSettings; //Field offset: 0x38
		[JsonProperty("r", ItemConverterType = typeof(丏丝且三与东丆丏万))]
		internal List<上丕丂业丈丐七丆上> Rewards; //Field offset: 0x40

		[JsonIgnore]
		internal int Id
		{
			internal get { } //Length: 11
			internal set { } //Length: 30
		}

		public TaskConfig() { }

		internal int get_Id() { }

		internal void set_Id(int 丞丟丙丅下万丒丙七) { }

	}

	[JsonProperty("tasks")]
	internal Dictionary<String, List`1<TaskConfig>> Tasks; //Field offset: 0x10

	public TaskBookConfig() { }

}
