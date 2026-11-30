namespace PGCompany.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::HoldingPositions (122), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal class 丑丏且丝丕万丏上下
{
	public class 丒丈丒丝下丞丅丙丈
	{
		[JsonProperty("sl")]
		internal int spotLimit; //Field offset: 0x10
		[JsonProperty("lt")]
		internal int spotLifetime; //Field offset: 0x14
		[JsonProperty("cs")]
		internal bool spotComebackSpawn; //Field offset: 0x18
		[JsonProperty("ld")]
		internal int teamLoseDifference; //Field offset: 0x1C
		[JsonProperty("sd")]
		internal int spotSpawDelay; //Field offset: 0x20
		[JsonProperty("ct")]
		internal int spotCaptureTime; //Field offset: 0x24
		[JsonProperty("scs")]
		internal float spotCaptureSpeed; //Field offset: 0x28
		[JsonProperty("cc")]
		internal float spotCaptureCoeff; //Field offset: 0x2C
		[JsonProperty("cr")]
		internal bool enemySpotRollback; //Field offset: 0x30
		[JsonProperty("s")]
		internal float enemySpotRollbackCoeff; //Field offset: 0x34
		[JsonProperty("os")]
		internal bool playerOnSpot; //Field offset: 0x38
		[JsonProperty("ot")]
		internal bool oneTimeCapture; //Field offset: 0x39
		[JsonProperty("pc")]
		internal bool spotProgressCancel; //Field offset: 0x3A
		[JsonProperty("pct")]
		internal int spotProgressCancelTime; //Field offset: 0x3C
		[JsonProperty("act")]
		internal int spotAntiCaptureTime; //Field offset: 0x40
		[JsonProperty("acd")]
		internal int spotAntiCaptureDelay; //Field offset: 0x44
		[JsonProperty("sp")]
		internal int spotsPoint; //Field offset: 0x48
		[JsonProperty("pl")]
		internal int winPointLimit; //Field offset: 0x4C
		[JsonProperty("mt")]
		internal int matchTime; //Field offset: 0x50
		[JsonProperty("ltm")]
		internal bool largeTeams; //Field offset: 0x54

		public 丒丈丒丝下丞丅丙丈() { }

	}

	[JsonProperty("dn")]
	internal string defaultLoadout; //Field offset: 0x10
	[JsonProperty("l")]
	internal Dictionary<String, 丒丈丒丝下丞丅丙丈> loadouts; //Field offset: 0x18

	public 丑丏且丝丕万丏上下() { }

}
