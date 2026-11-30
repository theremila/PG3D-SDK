namespace Photon.SocketServer.Numeric;

internal class BigInteger
{
	public static readonly Int32[] primesBelow2000; //Field offset: 0x0
	private UInt32[] data; //Field offset: 0x10
	public int dataLength; //Field offset: 0x18

	private static BigInteger() { }

	public BigInteger(UInt32[] inData) { }

	public BigInteger(Byte[] inData) { }

	public BigInteger() { }

	public BigInteger(long value) { }

	public BigInteger(BigInteger bi) { }

	private BigInteger BarrettReduction(BigInteger x, BigInteger n, BigInteger constant) { }

	public int bitCount() { }

	public virtual bool Equals(object o) { }

	public static BigInteger GenerateRandom(int bits) { }

	public void genRandomBits(int bits, Random rand) { }

	public Byte[] GetBytes() { }

	public virtual int GetHashCode() { }

	public BigInteger ModPow(BigInteger exp, BigInteger n) { }

	private static void multiByteDivide(BigInteger bi1, BigInteger bi2, BigInteger outQuotient, BigInteger outRemainder) { }

	public static BigInteger op_Addition(BigInteger bi1, BigInteger bi2) { }

	public static BigInteger op_Division(BigInteger bi1, BigInteger bi2) { }

	public static bool op_Equality(BigInteger bi1, BigInteger bi2) { }

	public static bool op_GreaterThan(BigInteger bi1, BigInteger bi2) { }

	public static bool op_GreaterThanOrEqual(BigInteger bi1, BigInteger bi2) { }

	public static BigInteger op_Implicit(long value) { }

	public static BigInteger op_Implicit(int value) { }

	public static BigInteger op_LeftShift(BigInteger bi1, int shiftVal) { }

	public static bool op_LessThan(BigInteger bi1, BigInteger bi2) { }

	public static BigInteger op_Modulus(BigInteger bi1, BigInteger bi2) { }

	public static BigInteger op_Multiply(BigInteger bi1, BigInteger bi2) { }

	public static BigInteger op_Subtraction(BigInteger bi1, BigInteger bi2) { }

	public static BigInteger op_UnaryNegation(BigInteger bi1) { }

	private static int shiftLeft(UInt32[] buffer, int shiftVal) { }

	private static int shiftRight(UInt32[] buffer, int shiftVal) { }

	private static void singleByteDivide(BigInteger bi1, BigInteger bi2, BigInteger outQuotient, BigInteger outRemainder) { }

	public virtual string ToString() { }

	public string ToString(int radix) { }

}
