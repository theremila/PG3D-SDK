namespace PGCompany.DataObjects;

internal sealed class 丕专不丛丕丂丈丕丝
{
	[JsonProperty("cpid")]
	internal string CharPresetID; //Field offset: 0x10
	[JsonProperty("clis")]
	internal List<String> CharList; //Field offset: 0x18
	[JsonProperty("clim")]
	internal List<Int32> CharLimit; //Field offset: 0x20

	public 丕专不丛丕丂丈丕丝() { }

}
