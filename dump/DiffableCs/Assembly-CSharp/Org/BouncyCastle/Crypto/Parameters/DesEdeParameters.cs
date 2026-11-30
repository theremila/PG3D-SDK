namespace Org.BouncyCastle.Crypto.Parameters;

public class DesEdeParameters : DesParameters
{
	public const int DesEdeKeyLength; //Field offset: 0x0

	public DesEdeParameters(Byte[] key) { }

	public DesEdeParameters(Byte[] key, int keyOff, int keyLen) { }

	private static Byte[] FixKey(Byte[] key, int keyOff, int keyLen) { }

	public static bool IsReal2Key(Byte[] key, int offset) { }

	public static bool IsReal3Key(Byte[] key, int offset) { }

	public static bool IsRealEdeKey(Byte[] key, int offset) { }

	public static bool IsWeakKey(Byte[] key, int offset, int length) { }

	public static bool IsWeakKey(Byte[] key, int offset) { }

	public static bool IsWeakKey(Byte[] key) { }

}
