namespace PGCompany.DataObjects;

[一七七丙丕丘丏东下(ConfigId::Domination (161), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal class 东丐三丈丑丄三丞丏
{
	public class 丈业丙丅丒丝与丑与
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

		public 丈业丙丅丒丝与丑与() { }

	}

	[JsonProperty("dn")]
	internal string defaultLoadout; //Field offset: 0x10
	[JsonProperty("l")]
	internal Dictionary<String, 丈业丙丅丒丝与丑与> loadouts; //Field offset: 0x18

	public 东丐三丈丑丄三丞丏() { }

}
