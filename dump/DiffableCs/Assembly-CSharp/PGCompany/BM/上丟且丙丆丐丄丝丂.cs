namespace PGCompany.BM;

internal class 上丟且丙丆丐丄丝丂 : ICloneable
{
	public class 业丛丘且丒丑丄丈丛 : ICloneable, IEquatable<业丛丘且丒丑丄丈丛>
	{
		[JsonProperty("i")]
		internal int CellId; //Field offset: 0x10
		[JsonProperty("o")]
		internal bool Opened; //Field offset: 0x14
		[JsonConverter(typeof(丒丒丙丘七不东丞丏))]
		[JsonProperty("r")]
		internal 丂七丙丟丛东丄丑丑 Reward; //Field offset: 0x18
		[JsonConverter(typeof(丒丒丙丘七不东丞丏))]
		[JsonProperty("br")]
		internal 丂七丙丟丛东丄丑丑 BuildReward; //Field offset: 0x58
		[JsonConverter(typeof(丒丒丙丘七不东丞丏))]
		[JsonProperty("p")]
		internal 丂七丙丟丛东丄丑丑 Price; //Field offset: 0x98

		[Obsolete("this constructor only for serializator !!!", True)]
		internal 业丛丘且丒丑丄丈丛() { }

		internal 业丛丘且丒丑丄丈丛(int 丌世丙丂丝三专三丐, 丂七丙丟丛东丄丑丑 丐丄丗丑丗丁丆万丁, 丂七丙丟丛东丄丑丑 丘不与丁丟丛丌丝丙, 丂七丙丟丛东丄丑丑 丑与世丈专不丕丛丞) { }

		public override object Clone() { }

		public override bool Equals(业丛丘且丒丑丄丈丛 东丙丘丘万七且专丗) { }

		public virtual bool Equals(object 且丄丐丄丒丌东丙万) { }

		public virtual int GetHashCode() { }

		internal Dictionary<String, Object> 丛丂且丛且与丏七丄() { }

	}

	[JsonProperty("s")]
	internal int SeasonId; //Field offset: 0x10
	[JsonProperty("ws")]
	internal int ClanWarSeasonId; //Field offset: 0x14
	[JsonProperty("c")]
	internal Dictionary<Int32, 业丛丘且丒丑丄丈丛> Cells; //Field offset: 0x18
	[JsonProperty("rc")]
	internal 丁丕三丟业丟七专不 RefreshConter; //Field offset: 0x20

	public 上丟且丙丆丐丄丝丂() { }

	public override object Clone() { }

}
