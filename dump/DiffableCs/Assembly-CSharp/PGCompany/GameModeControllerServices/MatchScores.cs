namespace PGCompany.GameModeControllerServices;

public class MatchScores : PhotonEventBehaviour, 丌三业丗丞与丕下丅
{
	internal enum 丗专业上丛专且且下 : int
	{
		UpdatePlayerScore = 0,
		ResetAllScores = 1,
		UpdateTeamScore = 2,
	}

	internal Action<String, Int32> 下世丞丟丌下丟丈与; //Field offset: 0x30
	private Dictionary<String, Int32> 丅丈丞丞专丝业丈东; //Field offset: 0x38

	public MatchScores() { }

	public override bool OnEventFired(byte 东三丑丗丟丟丑丘与, Object[] 丐丂丑丁且上一三丟) { }

	internal int 丄下下丏丛丛丟丕丐(string 丘专丝丄一三不丁丂) { }

	private void 上与万丂丑丝丟丄丐(string 丘专丝丄一三不丁丂, int 丛东丌丒且且丟丙丗) { }

	protected override void 且不丝丒丏且不丏丄() { }

}
