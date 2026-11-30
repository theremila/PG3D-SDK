namespace Org.BouncyCastle.Utilities;

public abstract class BigIntegers
{
	private const int MaxIterations; //Field offset: 0x0

	protected BigIntegers() { }

	public static Byte[] AsUnsignedByteArray(BigInteger n) { }

	public static Byte[] AsUnsignedByteArray(int length, BigInteger n) { }

	public static BigInteger CreateRandomInRange(BigInteger min, BigInteger max, SecureRandom random) { }

}
