namespace Org.BouncyCastle.Math.EC.Custom.Djb;

internal class Curve25519Field
{
	internal static readonly UInt32[] P; //Field offset: 0x0
	private const uint P7; //Field offset: 0x0
	private const uint PInv; //Field offset: 0x0
	private static readonly UInt32[] PExt; //Field offset: 0x8

	private static Curve25519Field() { }

	public Curve25519Field() { }

	public static void Add(UInt32[] x, UInt32[] y, UInt32[] z) { }

	public static void AddExt(UInt32[] xx, UInt32[] yy, UInt32[] zz) { }

	public static void AddOne(UInt32[] x, UInt32[] z) { }

	private static uint AddPExtTo(UInt32[] zz) { }

	private static uint AddPTo(UInt32[] z) { }

	public static UInt32[] FromBigInteger(BigInteger x) { }

	public static void Half(UInt32[] x, UInt32[] z) { }

	public static void Multiply(UInt32[] x, UInt32[] y, UInt32[] z) { }

	public static void MultiplyAddToExt(UInt32[] x, UInt32[] y, UInt32[] zz) { }

	public static void Negate(UInt32[] x, UInt32[] z) { }

	public static void Reduce(UInt32[] xx, UInt32[] z) { }

	public static void Reduce27(uint x, UInt32[] z) { }

	public static void Square(UInt32[] x, UInt32[] z) { }

	public static void SquareN(UInt32[] x, int n, UInt32[] z) { }

	private static int SubPExtFrom(UInt32[] zz) { }

	private static int SubPFrom(UInt32[] z) { }

	public static void Subtract(UInt32[] x, UInt32[] y, UInt32[] z) { }

	public static void SubtractExt(UInt32[] xx, UInt32[] yy, UInt32[] zz) { }

	public static void Twice(UInt32[] x, UInt32[] z) { }

}
