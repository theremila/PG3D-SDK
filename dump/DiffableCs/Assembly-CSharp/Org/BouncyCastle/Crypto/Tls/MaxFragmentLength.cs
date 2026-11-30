namespace Org.BouncyCastle.Crypto.Tls;

public abstract class MaxFragmentLength
{
	public const byte pow2_9; //Field offset: 0x0
	public const byte pow2_10; //Field offset: 0x0
	public const byte pow2_11; //Field offset: 0x0
	public const byte pow2_12; //Field offset: 0x0

	protected MaxFragmentLength() { }

	public static bool IsValid(byte maxFragmentLength) { }

}
