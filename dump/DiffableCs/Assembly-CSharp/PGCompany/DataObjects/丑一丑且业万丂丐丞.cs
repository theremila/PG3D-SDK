namespace PGCompany.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::PersonalizedEventsForB (221), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
[丑丗丐丈下丂丑丕与(ConfigId::PersonalizedEvents (210), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal sealed class 丑一丑且业万丂丐丞
{
	public class 丒丝七丞丟下丏丙丈
	{
		[JsonProperty("e")]
		internal bool IsEnable; //Field offset: 0x10
		[JsonProperty("i")]
		internal 丁丕三丟业丟七专不 Id; //Field offset: 0x14
		[JsonProperty("sd")]
		internal DateTime StartDistributionDate; //Field offset: 0x20
		[JsonProperty("ed")]
		internal DateTime EndDistributionDate; //Field offset: 0x28
		[JsonProperty(PropertyName = "ex", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Expression; //Field offset: 0x30
		[JsonProperty(PropertyName = "gi", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int GroupId; //Field offset: 0x38

		public 丒丝七丞丟下丏丙丈() { }

	}

	[JsonProperty("s", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丒丝七丞丟下丏丙丈> Schedule; //Field offset: 0x10
	[JsonProperty("e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<专三上丄丌一丗丕丆> Events; //Field offset: 0x18

	public 丑一丑且业万丂丐丞() { }

}
