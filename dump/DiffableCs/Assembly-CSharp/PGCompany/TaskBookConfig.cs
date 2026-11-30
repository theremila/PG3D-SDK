namespace PGCompany;

[JsonObject(MemberSerialization::OptIn (1))]
[丑丗丐丈下丂丑丕与(ConfigId::TaskBook (50), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal class TaskBookConfig
{
	public class TaskConfig
	{
		[JsonProperty("id")]
		private 丁丕三丟业丟七专不 _idContainer; //Field offset: 0x10
		[JsonProperty("d", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal string Description; //Field offset: 0x18
		[JsonConverter(typeof(丅世丂丁万丁万丟丘))]
		[JsonProperty("ul", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal 丁丕三丟业丟七专不 UnlockLevel; //Field offset: 0x20
		[JsonProperty("cs", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal GameConditionSettings ConditionSettings; //Field offset: 0x28
		[JsonProperty("ap", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal GameTaskActionSettings ActionSettings; //Field offset: 0x30
		[JsonProperty("ts", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal 业丌丛丑丆三丁丙一 TransitionSettings; //Field offset: 0x38
		[JsonProperty("r", ItemConverterType = typeof(丒丒丙丘七不东丞丏))]
		internal List<丂七丙丟丛东丄丑丑> Rewards; //Field offset: 0x40

		[JsonIgnore]
		internal int Id
		{
			internal get { } //Length: 11
			internal set { } //Length: 30
		}

		public TaskConfig() { }

		internal int get_Id() { }

		internal void set_Id(int 丞丟丟上七丗不下丐) { }

	}

	[JsonProperty("tasks")]
	internal Dictionary<String, List`1<TaskConfig>> Tasks; //Field offset: 0x10

	public TaskBookConfig() { }

}
