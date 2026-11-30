namespace Org.BouncyCastle.Math.EC.Custom.Sec;

internal class SecP521R1Field
{
	internal static readonly UInt32[] P; //Field offset: 0x0
	private const int P16; //Field offset: 0x0

	private static SecP521R1Field() { }

	public SecP521R1Field() { }

	public static void Add(UInt32[] x, UInt32[] y, UInt32[] z) { }

	public static void AddOne(UInt32[] x, UInt32[] z) { }

	public static UInt32[] FromBigInteger(BigInteger x) { }

	public static void Half(UInt32[] x, UInt32[] z) { }

	protected static void ImplMultiply(UInt32[] x, UInt32[] y, UInt32[] zz) { }

	protected static void ImplSquare(UInt32[] x, UInt32[] zz) { }

	public static void Multiply(UInt32[] x, UInt32[] y, UInt32[] z) { }

	public static void Negate(UInt32[] x, UInt32[] z) { }

	public static void Reduce(UInt32[] xx, UInt32[] z) { }

	public static void Reduce23(UInt32[] z) { }

	public static void Square(UInt32[] x, UInt32[] z) { }

	public static void SquareN(UInt32[] x, int n, UInt32[] z) { }

	public static void Subtract(UInt32[] x, UInt32[] y, UInt32[] z) { }

	public static void Twice(UInt32[] x, UInt32[] z) { }

}
