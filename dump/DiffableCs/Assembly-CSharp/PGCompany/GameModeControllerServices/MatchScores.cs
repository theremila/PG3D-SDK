namespace PGCompany.GameModeControllerServices;

public class MatchScores : PhotonEventBehaviour, 三上丏丆东丙下丂丐
{
	internal enum 丁上且丏丕东丆丟不 : int
	{
		UpdatePlayerScore = 0,
		ResetAllScores = 1,
		UpdateTeamScore = 2,
	}

	internal Action<String, Int32> 七且丄与丕丄一丑丒; //Field offset: 0x30
	private Dictionary<String, Int32> 丆三丆丞丙丆业专丑; //Field offset: 0x38

	public MatchScores() { }

	public override bool OnEventFired(byte 丏丛七专三丕丆世一, Object[] 丌丗与丈丂下丂丛七) { }

	private void 丆丏不不丐万七丌与(string 丞且丗万丞专丂丟丁, int 丞世丁丌东专丑丈与) { }

	protected override void 丈与下专丈东下丘丒() { }

	internal int 与且丆专下丒丅丟业(string 丞且丗万丞专丂丟丁) { }

}
