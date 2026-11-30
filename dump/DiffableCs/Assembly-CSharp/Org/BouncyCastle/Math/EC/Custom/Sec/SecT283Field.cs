namespace Org.BouncyCastle.Math.EC.Custom.Sec;

internal class SecT283Field
{
	private const ulong M27; //Field offset: 0x0
	private const ulong M57; //Field offset: 0x0
	private static readonly UInt64[] ROOT_Z; //Field offset: 0x0

	private static SecT283Field() { }

	public SecT283Field() { }

	public static void Add(UInt64[] x, UInt64[] y, UInt64[] z) { }

	public static void AddExt(UInt64[] xx, UInt64[] yy, UInt64[] zz) { }

	public static void AddOne(UInt64[] x, UInt64[] z) { }

	public static UInt64[] FromBigInteger(BigInteger x) { }

	protected static void ImplCompactExt(UInt64[] zz) { }

	protected static void ImplExpand(UInt64[] x, UInt64[] z) { }

	protected static void ImplMultiply(UInt64[] x, UInt64[] y, UInt64[] zz) { }

	protected static void ImplMulw(ulong x, ulong y, UInt64[] z, int zOff) { }

	protected static void ImplSquare(UInt64[] x, UInt64[] zz) { }

	public static void Invert(UInt64[] x, UInt64[] z) { }

	public static void Multiply(UInt64[] x, UInt64[] y, UInt64[] z) { }

	public static void MultiplyAddToExt(UInt64[] x, UInt64[] y, UInt64[] zz) { }

	public static void Reduce(UInt64[] xx, UInt64[] z) { }

	public static void Reduce37(UInt64[] z, int zOff) { }

	public static void Sqrt(UInt64[] x, UInt64[] z) { }

	public static void Square(UInt64[] x, UInt64[] z) { }

	public static void SquareAddToExt(UInt64[] x, UInt64[] zz) { }

	public static void SquareN(UInt64[] x, int n, UInt64[] z) { }

	public static uint Trace(UInt64[] x) { }

}
