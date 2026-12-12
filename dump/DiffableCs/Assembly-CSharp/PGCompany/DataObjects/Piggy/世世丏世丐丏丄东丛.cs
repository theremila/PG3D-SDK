namespace PGCompany.DataObjects.Piggy;

public sealed class 世世丏世丐丏丄东丛
{
	[JsonProperty("pt")]
	internal 丑丑丗丂丝丗丕三专 Cohort; //Field offset: 0x10
	[JsonProperty("cn")]
	internal string Name; //Field offset: 0x18
	[JsonProperty(PropertyName = "ca", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal List<丞与丛丅专丞世丘世> ConditionAttributeDatas; //Field offset: 0x20

	public 世世丏世丐丏丄东丛() { }

}
