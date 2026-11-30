namespace PGCompany.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::LocalNotification (118), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
[丑丗丐丈下丂丑丕与(ConfigId::LocalNotificationForB (228), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
public sealed class 丈丂丞七丈丕丘丟一
{
	[JsonProperty("cid")]
	internal 丁丕三丟业丟七专不 CountInDay; //Field offset: 0x10
	[JsonProperty("fs")]
	internal bool ShowFirstSystem; //Field offset: 0x18
	[JsonProperty("as")]
	internal bool ShowAllSystem; //Field offset: 0x19
	[JsonProperty("p")]
	internal List<丒丙东世万上与丗一> localNotificationParameters; //Field offset: 0x20
	[JsonProperty("lts")]
	internal 与丆东丞一丈丒三与 LongTermNotificationSettings; //Field offset: 0x28

	public 丈丂丞七丈丕丘丟一() { }

}
