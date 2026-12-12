namespace PGCompany.BM;

internal class 七丑且丛丕下上丅且 : ICloneable
{
	public class 丌丌丛且万且丙业丝 : ICloneable, IEquatable<丌丌丛且万且丙业丝>
	{
		[JsonProperty("i")]
		internal int CellId; //Field offset: 0x10
		[JsonProperty("o")]
		internal bool Opened; //Field offset: 0x14
		[JsonConverter(typeof(丏丝且三与东丆丏万))]
		[JsonProperty("r")]
		internal 上丕丂业丈丐七丆上 Reward; //Field offset: 0x18
		[JsonConverter(typeof(丏丝且三与东丆丏万))]
		[JsonProperty("br")]
		internal 上丕丂业丈丐七丆上 BuildReward; //Field offset: 0x58
		[JsonConverter(typeof(丏丝且三与东丆丏万))]
		[JsonProperty("p")]
		internal 上丕丂业丈丐七丆上 Price; //Field offset: 0x98

		[Obsolete("this constructor only for serializator !!!", True)]
		internal 丌丌丛且万且丙业丝() { }

		internal 丌丌丛且万且丙业丝(int 丟专丈丗丏不下业丕, 上丕丂业丈丐七丆上 与丟丒下上世丒丗上, 上丕丂业丈丐七丆上 一丞丁七上丈丏丑丄, 上丕丂业丈丐七丆上 丈丁不丟丅丙丌丄业) { }

		public override object Clone() { }

		public override bool Equals(丌丌丛且万且丙业丝 丙丁不下下丅东丄三) { }

		public virtual bool Equals(object 丕世上丌丆丌丑丆且) { }

		public virtual int GetHashCode() { }

		internal Dictionary<String, Object> 丘丆丙丐丈七业不丏() { }

	}

	[JsonProperty("s")]
	internal int SeasonId; //Field offset: 0x10
	[JsonProperty("ws")]
	internal int ClanWarSeasonId; //Field offset: 0x14
	[JsonProperty("c")]
	internal Dictionary<Int32, 丌丌丛且万且丙业丝> Cells; //Field offset: 0x18
	[JsonProperty("rc")]
	internal 丑丑丗丂丝丗丕三专 RefreshConter; //Field offset: 0x20

	public 七丑且丛丕下上丅且() { }

	public override object Clone() { }

}
