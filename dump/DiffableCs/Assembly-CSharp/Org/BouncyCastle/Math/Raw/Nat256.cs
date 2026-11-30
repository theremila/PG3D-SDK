namespace Org.BouncyCastle.Math.Raw;

internal abstract class Nat256
{
	private const ulong M; //Field offset: 0x0

	protected Nat256() { }

	public static uint Add(UInt32[] x, UInt32[] y, UInt32[] z) { }

	public static uint Add(UInt32[] x, int xOff, UInt32[] y, int yOff, UInt32[] z, int zOff) { }

	public static uint AddBothTo(UInt32[] x, UInt32[] y, UInt32[] z) { }

	public static uint AddBothTo(UInt32[] x, int xOff, UInt32[] y, int yOff, UInt32[] z, int zOff) { }

	public static uint AddTo(UInt32[] x, UInt32[] z) { }

	public static uint AddTo(UInt32[] x, int xOff, UInt32[] z, int zOff, uint cIn) { }

	public static uint AddToEachOther(UInt32[] u, int uOff, UInt32[] v, int vOff) { }

	public static void Copy(UInt32[] x, UInt32[] z) { }

	public static void Copy64(UInt64[] x, UInt64[] z) { }

	public static UInt32[] Create() { }

	public static UInt64[] Create64() { }

	public static UInt32[] CreateExt() { }

	public static UInt64[] CreateExt64() { }

	public static bool Diff(UInt32[] x, int xOff, UInt32[] y, int yOff, UInt32[] z, int zOff) { }

	public static bool Eq(UInt32[] x, UInt32[] y) { }

	public static bool Eq64(UInt64[] x, UInt64[] y) { }

	public static UInt32[] FromBigInteger(BigInteger x) { }

	public static UInt64[] FromBigInteger64(BigInteger x) { }

	public static uint GetBit(UInt32[] x, int bit) { }

	public static bool Gte(UInt32[] x, UInt32[] y) { }

	public static bool Gte(UInt32[] x, int xOff, UInt32[] y, int yOff) { }

	public static bool IsOne(UInt32[] x) { }

	public static bool IsOne64(UInt64[] x) { }

	public static bool IsZero(UInt32[] x) { }

	public static bool IsZero64(UInt64[] x) { }

	public static void Mul(UInt32[] x, UInt32[] y, UInt32[] zz) { }

	public static void Mul(UInt32[] x, int xOff, UInt32[] y, int yOff, UInt32[] zz, int zzOff) { }

	public static ulong Mul33Add(uint w, UInt32[] x, int xOff, UInt32[] y, int yOff, UInt32[] z, int zOff) { }

	public static uint Mul33DWordAdd(uint x, ulong y, UInt32[] z, int zOff) { }

	public static uint Mul33WordAdd(uint x, uint y, UInt32[] z, int zOff) { }

	public static uint MulAddTo(UInt32[] x, UInt32[] y, UInt32[] zz) { }

	public static uint MulAddTo(UInt32[] x, int xOff, UInt32[] y, int yOff, UInt32[] zz, int zzOff) { }

	public static uint MulByWord(uint x, UInt32[] z) { }

	public static uint MulByWordAddTo(uint x, UInt32[] y, UInt32[] z) { }

	public static uint MulWord(uint x, UInt32[] y, UInt32[] z, int zOff) { }

	public static uint MulWordAddTo(uint x, UInt32[] y, int yOff, UInt32[] z, int zOff) { }

	public static uint MulWordDwordAdd(uint x, ulong y, UInt32[] z, int zOff) { }

	public static void Square(UInt32[] x, int xOff, UInt32[] zz, int zzOff) { }

	public static void Square(UInt32[] x, UInt32[] zz) { }

	public static int Sub(UInt32[] x, UInt32[] y, UInt32[] z) { }

	public static int Sub(UInt32[] x, int xOff, UInt32[] y, int yOff, UInt32[] z, int zOff) { }

	public static int SubBothFrom(UInt32[] x, UInt32[] y, UInt32[] z) { }

	public static int SubFrom(UInt32[] x, UInt32[] z) { }

	public static int SubFrom(UInt32[] x, int xOff, UInt32[] z, int zOff) { }

	public static BigInteger ToBigInteger(UInt32[] x) { }

	public static BigInteger ToBigInteger64(UInt64[] x) { }

	public static void Zero(UInt32[] z) { }

}
