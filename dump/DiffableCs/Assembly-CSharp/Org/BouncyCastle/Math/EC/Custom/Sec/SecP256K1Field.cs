namespace Org.BouncyCastle.Math.EC.Custom.Sec;

internal class SecP256K1Field
{
	internal static readonly UInt32[] P; //Field offset: 0x0
	private const uint P7; //Field offset: 0x0
	private const uint PExt15; //Field offset: 0x0
	private const uint PInv33; //Field offset: 0x0
	internal static readonly UInt32[] PExt; //Field offset: 0x8
	private static readonly UInt32[] PExtInv; //Field offset: 0x10

	private static SecP256K1Field() { }

	public SecP256K1Field() { }

	public static void Add(UInt32[] x, UInt32[] y, UInt32[] z) { }

	public static void AddExt(UInt32[] xx, UInt32[] yy, UInt32[] zz) { }

	public static void AddOne(UInt32[] x, UInt32[] z) { }

	public static UInt32[] FromBigInteger(BigInteger x) { }

	public static void Half(UInt32[] x, UInt32[] z) { }

	public static void Multiply(UInt32[] x, UInt32[] y, UInt32[] z) { }

	public static void MultiplyAddToExt(UInt32[] x, UInt32[] y, UInt32[] zz) { }

	public static void Negate(UInt32[] x, UInt32[] z) { }

	public static void Reduce(UInt32[] xx, UInt32[] z) { }

	public static void Reduce32(uint x, UInt32[] z) { }

	public static void Square(UInt32[] x, UInt32[] z) { }

	public static void SquareN(UInt32[] x, int n, UInt32[] z) { }

	public static void Subtract(UInt32[] x, UInt32[] y, UInt32[] z) { }

	public static void SubtractExt(UInt32[] xx, UInt32[] yy, UInt32[] zz) { }

	public static void Twice(UInt32[] x, UInt32[] z) { }

}
