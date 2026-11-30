namespace Org.BouncyCastle.Crypto.Parameters;

public class DesParameters : KeyParameter
{
	public const int DesKeyLength; //Field offset: 0x0
	private const int N_DES_WEAK_KEYS; //Field offset: 0x0
	private static readonly Byte[] DES_weak_keys; //Field offset: 0x0

	private static DesParameters() { }

	public DesParameters(Byte[] key) { }

	public DesParameters(Byte[] key, int keyOff, int keyLen) { }

	public static bool IsWeakKey(Byte[] key, int offset) { }

	public static bool IsWeakKey(Byte[] key) { }

	public static byte SetOddParity(byte b) { }

	public static void SetOddParity(Byte[] bytes) { }

	public static void SetOddParity(Byte[] bytes, int off, int len) { }

}
