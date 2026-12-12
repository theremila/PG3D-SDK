namespace ExpOpenSystem;

[一七七丙丕丘丏东下(ConfigId::ExpOpen (116), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
[一七七丙丕丘丏东下(ConfigId::ExpOpenForB (176), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
public sealed class 丑丁丟专丟业丞万世
{
	[JsonProperty("id")]
	internal 丑丑丗丂丝丗丕三专 Id; //Field offset: 0x10
	[JsonProperty("esr")]
	internal 丑丑丗丂丝丗丕三专 MaxLevelRewardExp; //Field offset: 0x18
	[JsonProperty("sr", ItemConverterType = typeof(丏丝且三与东丆丏万))]
	internal List<上丕丂业丈丐七丆上> SpecialRewards; //Field offset: 0x20
	[JsonProperty("ie")]
	internal bool IsEnable; //Field offset: 0x28
	[JsonProperty("lol")]
	internal 丑丑丗丂丝丗丕三专 GameLoopLevelOpen; //Field offset: 0x2C
	[JsonProperty("eos")]
	internal List<丛且丕丘七专丕丞世> ExpOpenSettings; //Field offset: 0x38
	[JsonProperty("ms")]
	internal Dictionary<Int32, List`1<上丕丂业丈丐七丆上>> MigrationSettings; //Field offset: 0x40
	[JsonProperty("cs")]
	internal Dictionary<String, 丞丈万丆丕丁不丁丝> ContentSettings; //Field offset: 0x48

	public 丑丁丟专丟业丞万世() { }

	public static HashSet<String> 丕丐丅丈一丈丐三三(string 丛上丌丂丄丅业丁丐) { }

}
