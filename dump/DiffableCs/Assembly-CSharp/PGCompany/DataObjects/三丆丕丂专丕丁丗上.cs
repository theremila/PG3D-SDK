namespace PGCompany.DataObjects;

internal sealed class 三丆丕丂专丕丁丗上
{
	[JsonProperty("i")]
	internal 丑丑丗丂丝丗丕三专 Id; //Field offset: 0x10
	[JsonProperty("l")]
	internal string Label; //Field offset: 0x18
	[JsonProperty("e")]
	internal bool IsEnable; //Field offset: 0x20
	[JsonProperty("st")]
	internal DateTime StartTime; //Field offset: 0x28
	[JsonProperty("et")]
	internal DateTime EndTime; //Field offset: 0x30
	[JsonProperty("p")]
	internal 丑丑丗丂丝丗丕三专 Priority; //Field offset: 0x38
	[JsonProperty("pr")]
	internal string Prefab; //Field offset: 0x40
	[JsonProperty("gs")]
	internal string GuiStyle; //Field offset: 0x48
	[JsonProperty("im")]
	internal string Image; //Field offset: 0x50
	[JsonProperty("tt1")]
	internal string TextTitle1; //Field offset: 0x58
	[JsonProperty("ts1")]
	internal string TextSubTitle1; //Field offset: 0x60
	[JsonProperty("td1")]
	internal string TextDescr1; //Field offset: 0x68
	[JsonProperty("tt2")]
	internal string TextTitle2; //Field offset: 0x70
	[JsonProperty("ts2")]
	internal string TextSubTitle2; //Field offset: 0x78
	[JsonProperty("td2")]
	internal string TextDescr2; //Field offset: 0x80
	[JsonProperty("ex")]
	internal string Expression; //Field offset: 0x88
	[JsonProperty("ir", ItemConverterType = typeof(丏丝且三与东丆丏万))]
	internal List<上丕丂业丈丐七丆上> ItemReward; //Field offset: 0x90

	public 三丆丕丂专丕丁丗上() { }

}
