namespace Org.BouncyCastle.Math.EC.Custom.Sec;

internal class SecT571Field
{
	private const ulong M59; //Field offset: 0x0
	private const ulong RM; //Field offset: 0x0
	private static readonly UInt64[] ROOT_Z; //Field offset: 0x0

	private static SecT571Field() { }

	public SecT571Field() { }

	public static void Add(UInt64[] x, UInt64[] y, UInt64[] z) { }

	private static void Add(UInt64[] x, int xOff, UInt64[] y, int yOff, UInt64[] z, int zOff) { }

	private static void AddBothTo(UInt64[] x, int xOff, UInt64[] y, int yOff, UInt64[] z, int zOff) { }

	public static void AddExt(UInt64[] xx, UInt64[] yy, UInt64[] zz) { }

	public static void AddOne(UInt64[] x, UInt64[] z) { }

	public static UInt64[] FromBigInteger(BigInteger x) { }

	protected static void ImplMultiply(UInt64[] x, UInt64[] y, UInt64[] zz) { }

	protected static void ImplMulwAcc(UInt64[] xs, ulong y, UInt64[] z, int zOff) { }

	protected static void ImplSquare(UInt64[] x, UInt64[] zz) { }

	public static void Invert(UInt64[] x, UInt64[] z) { }

	public static void Multiply(UInt64[] x, UInt64[] y, UInt64[] z) { }

	public static void MultiplyAddToExt(UInt64[] x, UInt64[] y, UInt64[] zz) { }

	public static void Reduce(UInt64[] xx, UInt64[] z) { }

	public static void Reduce5(UInt64[] z, int zOff) { }

	public static void Sqrt(UInt64[] x, UInt64[] z) { }

	public static void Square(UInt64[] x, UInt64[] z) { }

	public static void SquareAddToExt(UInt64[] x, UInt64[] zz) { }

	public static void SquareN(UInt64[] x, int n, UInt64[] z) { }

	public static uint Trace(UInt64[] x) { }

}
