namespace PGCompany.GameModeControllerServices;

public class AggressorAndDefender : PhotonEventBehaviour, 三上丏丆东丙下丂丐
{
	private enum 丁上且丏丕东丆丟不 : int
	{
		UpdateStatus = 0,
	}

	public enum 下丞丘丂丄丘与不丆 : byte
	{
		Neutral = 0,
		Aggressor = 1,
		Defender = 2,
	}

	public struct 丞丙且丂丕七且业丝
	{
		internal 下丞丘丂丄丘与不丆 下丞丘丂丄丘与不丆; //Field offset: 0x0
		internal double 东丂与丘万丗丘万丁; //Field offset: 0x8

		internal 丞丙且丂丕七且业丝(下丞丘丂丄丘与不丆 专丂丘与下丕专一东, double 专不业丆丑丞丝七三) { }

	}

	internal static Action<String, 丞丙且丂丕七且业丝> 七丐丕丒下丗一丟三; //Field offset: 0x0
	private readonly Dictionary<String, 丞丙且丂丕七且业丝> 东上丗丁且丄上丘丏; //Field offset: 0x30

	public AggressorAndDefender() { }

	public override bool OnEventFired(byte 丏丛七专三丕丆世一, Object[] 丌丗与丈丂下丂丛七) { }

	internal 丞丙且丂丕七且业丝 下丕且丅丂丗丙且丆(string 不丄丙万丒世丆丐七) { }

	private void 不丗一下丐丌丞万丒(string 不丄丙万丒世丆丐七, 下丞丘丂丄丘与不丆 下丙东丞丈上下丟七, double 专不业丆丑丞丝七三) { }

}
