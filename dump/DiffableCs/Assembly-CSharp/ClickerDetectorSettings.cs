//Type is in global namespace

internal class ClickerDetectorSettings
{
	[JsonProperty("e")]
	[SerializeField]
	internal bool enable; //Field offset: 0x10
	[JsonProperty("mr")]
	[SerializeField]
	internal float maxRating; //Field offset: 0x14
	[JsonProperty("wr")]
	[SerializeField]
	internal float warningRating; //Field offset: 0x18
	[JsonProperty("pe")]
	[SerializeField]
	internal bool enablePattern; //Field offset: 0x1C
	[JsonProperty("pl")]
	[SerializeField]
	internal int lengthPatternButtonPress; //Field offset: 0x20
	[JsonProperty("pml")]
	[SerializeField]
	internal int maxLenListButtonsPress; //Field offset: 0x24
	[JsonProperty("pw")]
	[SerializeField]
	internal float weightPattern; //Field offset: 0x28
	[JsonProperty("de")]
	[SerializeField]
	internal bool enableDistance; //Field offset: 0x2C
	[JsonProperty("dle")]
	[SerializeField]
	internal bool enableDistanceLoop; //Field offset: 0x2D
	[JsonProperty("dlt")]
	[SerializeField]
	internal float loopDistanceTime; //Field offset: 0x30
	[JsonProperty("dms")]
	[SerializeField]
	internal float minSpeed; //Field offset: 0x34
	[JsonProperty("dms2")]
	[SerializeField]
	internal float minSpeedDoubleCoef; //Field offset: 0x38
	[JsonProperty("dmsi")]
	[SerializeField]
	internal float minSpeedInvertCoef; //Field offset: 0x3C
	[JsonProperty("dw")]
	[SerializeField]
	internal float weightLowDistanceInMatch; //Field offset: 0x40
	[JsonProperty("dwl")]
	[SerializeField]
	internal float weightLowDistanceInLoop; //Field offset: 0x44
	[JsonProperty("ie")]
	[SerializeField]
	internal bool enableIntensity; //Field offset: 0x48
	[JsonProperty("it")]
	[SerializeField]
	internal float timeDetectIntensityPressButtons; //Field offset: 0x4C
	[JsonProperty("ic")]
	[SerializeField]
	internal int minCountPressButtonsForDetect; //Field offset: 0x50
	[JsonProperty("ith")]
	[SerializeField]
	internal float thresholdDetectIntensityPressButtons; //Field offset: 0x54
	[JsonProperty("ithi")]
	[SerializeField]
	internal float thresholdInvertDetectIntensityPressButtonst; //Field offset: 0x58
	[JsonProperty("iw")]
	[SerializeField]
	internal float weightIntensityPressButtons; //Field offset: 0x5C

	public ClickerDetectorSettings() { }

}
