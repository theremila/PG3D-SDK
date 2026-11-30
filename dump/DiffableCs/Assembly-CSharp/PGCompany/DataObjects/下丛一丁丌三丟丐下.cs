namespace PGCompany.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::RedLight (143), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal class 下丛一丁丌三丟丐下
{
	[JsonProperty("mt")]
	internal int matchTime; //Field offset: 0x10
	[JsonProperty("mxrt")]
	internal double maxRunningTime; //Field offset: 0x18
	[JsonProperty("mnrt")]
	internal double minRunningTime; //Field offset: 0x20
	[JsonProperty("mxst")]
	internal double maxStoppingTime; //Field offset: 0x28
	[JsonProperty("mnst")]
	internal double minStoppingTime; //Field offset: 0x30
	[JsonProperty("sdd")]
	internal double stoppingDamageDelay; //Field offset: 0x38
	[JsonProperty("da")]
	internal double damageAmount; //Field offset: 0x40
	[JsonProperty("df")]
	internal double damageFrequency; //Field offset: 0x48
	[JsonProperty("mntq")]
	internal int minTrapsPercent; //Field offset: 0x50
	[JsonProperty("mxtq")]
	internal int maxTrapsPercent; //Field offset: 0x54
	[JsonProperty("sc")]
	internal float speedCoef; //Field offset: 0x58
	[JsonProperty("jc")]
	internal float jumpCoef; //Field offset: 0x5C
	[JsonProperty("sst")]
	internal double stopSafeTime; //Field offset: 0x60
	[JsonProperty("ic")]
	internal double inertionCoef; //Field offset: 0x68

	public 下丛一丁丌三丟丐下() { }

}
