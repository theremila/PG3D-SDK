namespace PGCompany.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::Domination (161), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal class 丈不丘丕专丂丘万万
{
	public class 且丝丂丄丟一丙下丞
	{
		[JsonProperty("ct")]
		internal int spotCaptureTime; //Field offset: 0x10
		[JsonProperty("scs")]
		internal float spotCaptureSpeed; //Field offset: 0x14
		[JsonProperty("cc")]
		internal float spotCaptureCoeff; //Field offset: 0x18
		[JsonProperty("cr")]
		internal bool enemySpotRollback; //Field offset: 0x1C
		[JsonProperty("s")]
		internal float enemySpotRollbackCoeff; //Field offset: 0x20
		[JsonProperty("epb")]
		internal bool enemyPointBlock; //Field offset: 0x24
		[JsonProperty("pc")]
		internal bool spotProgressCancel; //Field offset: 0x25
		[JsonProperty("pct")]
		internal int spotProgressCancelTime; //Field offset: 0x28
		[JsonProperty("pco")]
		internal int pointCaptureOvertime; //Field offset: 0x2C
		[JsonProperty("meo")]
		internal int matchEndOvertime; //Field offset: 0x30
		[JsonProperty("mt")]
		internal int matchTime; //Field offset: 0x34

		public 且丝丂丄丟一丙下丞() { }

	}

	[JsonProperty("dn")]
	internal string defaultLoadout; //Field offset: 0x10
	[JsonProperty("l")]
	internal Dictionary<String, 且丝丂丄丟一丙下丞> loadouts; //Field offset: 0x18

	public 丈不丘丕专丂丘万万() { }

}
