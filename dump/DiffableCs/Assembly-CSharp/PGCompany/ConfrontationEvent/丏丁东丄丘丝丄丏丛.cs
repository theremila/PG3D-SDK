namespace PGCompany.ConfrontationEvent;

[JsonObject(MemberSerialization::OptIn (1))]
internal sealed class 丏丁东丄丘丝丄丏丛
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<String, String[]> <>9__9_0; //Field offset: 0x8
		public static Func<String[], ValueTuple`2<Int32, Int32>> <>9__9_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal String[] 丄丗丑丏且业丘丗东(string x) { }

		internal ValueTuple<Int32, Int32> 丙丑业专且丒世丐丛(String[] x) { }

	}

	[JsonProperty("m")]
	internal 与丁东一丛丕不丄丞 GameMode; //Field offset: 0x10
	[JsonProperty("pw")]
	private List<String> PointsWin; //Field offset: 0x18
	[JsonProperty("rw")]
	internal List<Int32> RewardWin; //Field offset: 0x20
	[JsonProperty("pl")]
	private List<String> PointsLoose; //Field offset: 0x28
	[JsonProperty("rl")]
	internal List<Int32> RewardLoose; //Field offset: 0x30
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"from", "to"})]
	private List<ValueTuple`2<Int32, Int32>> 且丞丏丑一丛丕丌丟; //Field offset: 0x38
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"from", "to"})]
	private List<ValueTuple`2<Int32, Int32>> 丞专不与世丝不丁丁; //Field offset: 0x40

	public 丏丁东丄丘丝丄丏丛() { }

	private List<ValueTuple`2<Int32, Int32>> 一丐丛一下丑丝下专(List<String> 丞世丟丐丄丆一不丞) { }

	internal List<ValueTuple`2<Int32, Int32>> 丆丛丂专丕丄丑东三() { }

	internal List<ValueTuple`2<Int32, Int32>> 丞丏与且丌且丘七丐() { }

}
