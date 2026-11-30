namespace Org.BouncyCastle.Security;

public sealed class MacUtilities
{
	private static readonly IDictionary algorithms; //Field offset: 0x0

	private static MacUtilities() { }

	private MacUtilities() { }

	public static Byte[] CalculateMac(string algorithm, ICipherParameters cp, Byte[] input) { }

	public static Byte[] DoFinal(IMac mac) { }

	public static Byte[] DoFinal(IMac mac, Byte[] input) { }

	public static string GetAlgorithmName(DerObjectIdentifier oid) { }

	public static IMac GetMac(DerObjectIdentifier id) { }

	public static IMac GetMac(string algorithm) { }

}
