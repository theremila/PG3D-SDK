namespace PGCompany.HealthMetrics.Metrics;

public sealed class 丕业与丌业丏世丘丈 : 上下万一丌丗丝专丑, IDisposable
{
	internal enum 丞下丏丂丞丝丙丝丏 : int
	{
		None = 0,
		MatchmakingStart = 1,
		RoomFound = 2,
		RoomJoined = 3,
		MapLoadStart = 4,
		MapLoaded = 5,
		GameSceneActive = 6,
		GameSceneStarted = 7,
		GameStacksLoaded = 8,
		ResumeJoinedToMatchRoom = 9,
		FirstFrame = 10,
	}

	private bool 丁丅万世不丁东丅丗; //Field offset: 0x10
	private double 丄与且丏且丐一丛丄; //Field offset: 0x18
	private string 丏丛世东世丗丞七丟; //Field offset: 0x20
	private bool 世丞丅万丂与丐上丌; //Field offset: 0x28
	private readonly Dictionary<丞下丏丂丞丝丙丝丏, Int64> 丌三丐丅丆业丁丒下; //Field offset: 0x30
	private 丞下丏丂丞丝丙丝丏 丙丟丛丞丌丐丏丘丝; //Field offset: 0x38

	public override 丅三丑丂丟丛不丌上 丏丝丙不丄与下丞专
	{
		 get { } //Length: 6
	}

	public 丕业与丌业丏世丘丈() { }

	public override void Dispose() { }

	public void 万丄丘丌丂东下丌丌(丞下丏丂丞丝丙丝丏 上业丁丗且丝不丗丛) { }

	public override Dictionary<String, Object> 万丌一不丛丑丗且不() { }

	public void 丈万丝丂不丘丒丗丛() { }

	private static string 三一业七与丏专丝丘(丞下丏丂丞丝丙丝丏 上业丁丗且丝不丗丛) { }

	public override 丅三丑丂丟丛不丌上 丌丐丗丙丗丐下丗丄() { }

	public void 与七丛丁丏丘七丑丄(string 丁丗丄丂一丗万三一) { }

	private static string 丐丄丛三丕丞丄丒丏(Dictionary<String, Object> 世七七丄丆丌丈丂上) { }

	public override void 丘丂丐上丐与丒丑丑() { }

}
