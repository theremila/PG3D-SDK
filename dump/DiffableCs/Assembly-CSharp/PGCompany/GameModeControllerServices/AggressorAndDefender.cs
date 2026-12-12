namespace PGCompany.GameModeControllerServices;

public class AggressorAndDefender : PhotonEventBehaviour, 丌三业丗丞与丕下丅
{
	public enum 丌丗业丝丗丘丙丞七 : byte
	{
		Neutral = 0,
		Aggressor = 1,
		Defender = 2,
	}

	public struct 丐丂不丁丁专丛丟业
	{
		internal 丌丗业丝丗丘丙丞七 丌丗业丝丗丘丙丞七; //Field offset: 0x0
		internal double 丌丑丈且三丄业丐万; //Field offset: 0x8

		internal 丐丂不丁丁专丛丟业(丌丗业丝丗丘丙丞七 上丈丂丒丒丆丑丝东, double 丟专丛丞丘一丙丏且) { }

	}

	private enum 丗专业上丛专且且下 : int
	{
		UpdateStatus = 0,
	}

	internal static Action<String, 丐丂不丁丁专丛丟业> 且丗丂且丟丅丂丏专; //Field offset: 0x0
	private readonly Dictionary<String, 丐丂不丁丁专丛丟业> 丟七丅东丄丂七丝与; //Field offset: 0x30

	public AggressorAndDefender() { }

	public override bool OnEventFired(byte 东三丑丗丟丟丑丘与, Object[] 丐丂丑丁且上一三丟) { }

	private void 丂业丐丆万万丂专丝(string 丘丁丟一一专丏下三, 丌丗业丝丗丘丙丞七 丛东丘丂三东丕一丐, double 丟专丛丞丘一丙丏且) { }

	internal 丐丂不丁丁专丛丟业 业丂丈七万丕丈与丗(string 丘丁丟一一专丏下三) { }

}
