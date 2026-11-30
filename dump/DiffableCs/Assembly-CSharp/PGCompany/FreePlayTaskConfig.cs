namespace PGCompany;

internal class FreePlayTaskConfig
{
	public class TaskConfig
	{
		[JsonProperty("id")]
		private 丁丕三丟业丟七专不 _idContainer; //Field offset: 0x10
		[JsonProperty("d")]
		internal string Description; //Field offset: 0x18
		[JsonProperty("h")]
		internal int Hardness; //Field offset: 0x20
		[JsonProperty("cs")]
		internal GameConditionSettings ConditionSettings; //Field offset: 0x28
		[JsonProperty("ap")]
		internal GameTaskActionSettings ActionSettings; //Field offset: 0x30
		[JsonProperty("r")]
		internal int RewardPoints; //Field offset: 0x38
		[JsonProperty("rpb")]
		internal int RewardPixelBucks; //Field offset: 0x3C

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
	[JsonProperty("enabled")]
	public bool enabled; //Field offset: 0x18
	[JsonProperty("mat")]
	internal int maxActiveTask; //Field offset: 0x1C
	[JsonProperty("str")]
	internal int serverHourReset; //Field offset: 0x20
	[JsonProperty("matr")]
	internal int maxActiveTaskReset; //Field offset: 0x24
	[JsonProperty("matrvip")]
	internal int maxActiveTaskResetVip; //Field offset: 0x28
	[JsonProperty("swfc")]
	internal int startWeightForCategory; //Field offset: 0x2C
	[JsonProperty("dcat")]
	internal int decreaseValueForCategory; //Field offset: 0x30
	[JsonProperty("icat")]
	internal int increeaseValueForCategory; //Field offset: 0x34
	[JsonProperty("itor")]
	internal int intervalToReset; //Field offset: 0x38

	public FreePlayTaskConfig() { }

}
