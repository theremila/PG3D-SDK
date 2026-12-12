namespace PGCompany.DataObjects;

[一七七丙丕丘丏东下(ConfigId::PersonalizedEvents (210), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
[一七七丙丕丘丏东下(ConfigId::PersonalizedEventsForB (221), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal sealed class 丆丟丕东丈丛一与不
{
	public class 丌丆丏丆丙且丞丟一
	{
		[JsonProperty("e")]
		internal bool IsEnable; //Field offset: 0x10
		[JsonProperty("i")]
		internal 丑丑丗丂丝丗丕三专 Id; //Field offset: 0x14
		[JsonProperty("sd")]
		internal DateTime StartDistributionDate; //Field offset: 0x20
		[JsonProperty("ed")]
		internal DateTime EndDistributionDate; //Field offset: 0x28
		[JsonProperty(PropertyName = "ex", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Expression; //Field offset: 0x30
		[JsonProperty(PropertyName = "gi", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int GroupId; //Field offset: 0x38

		public 丌丆丏丆丙且丞丟一() { }

	}

	[JsonProperty("s", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丌丆丏丆丙且丞丟一> Schedule; //Field offset: 0x10
	[JsonProperty("e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丏不万丙丒丙丒与丑> Events; //Field offset: 0x18

	public 丆丟丕东丈丛一与不() { }

}
