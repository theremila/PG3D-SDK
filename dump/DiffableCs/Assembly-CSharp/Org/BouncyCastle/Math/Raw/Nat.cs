namespace Org.BouncyCastle.Math.Raw;

internal abstract class Nat
{
	private const ulong M; //Field offset: 0x0

	protected Nat() { }

	public static uint Add(int len, UInt32[] x, UInt32[] y, UInt32[] z) { }

	public static uint Add33At(int len, uint x, UInt32[] z, int zOff, int zPos) { }

	public static uint Add33At(int len, uint x, UInt32[] z, int zPos) { }

	public static uint Add33To(int len, uint x, UInt32[] z, int zOff) { }

	public static uint Add33To(int len, uint x, UInt32[] z) { }

	public static uint AddBothTo(int len, UInt32[] x, int xOff, UInt32[] y, int yOff, UInt32[] z, int zOff) { }

	public static uint AddBothTo(int len, UInt32[] x, UInt32[] y, UInt32[] z) { }

	public static uint AddDWordAt(int len, ulong x, UInt32[] z, int zPos) { }

	public static uint AddDWordAt(int len, ulong x, UInt32[] z, int zOff, int zPos) { }

	public static uint AddDWordTo(int len, ulong x, UInt32[] z) { }

	public static uint AddDWordTo(int len, ulong x, UInt32[] z, int zOff) { }

	public static uint AddTo(int len, UInt32[] x, UInt32[] z) { }

	public static uint AddTo(int len, UInt32[] x, int xOff, UInt32[] z, int zOff) { }

	public static uint AddWordAt(int len, uint x, UInt32[] z, int zPos) { }

	public static uint AddWordAt(int len, uint x, UInt32[] z, int zOff, int zPos) { }

	public static uint AddWordTo(int len, uint x, UInt32[] z) { }

	public static uint AddWordTo(int len, uint x, UInt32[] z, int zOff) { }

	public static void Copy(int len, UInt32[] x, UInt32[] z) { }

	public static UInt32[] Copy(int len, UInt32[] x) { }

	public static UInt32[] Create(int len) { }

	public static UInt64[] Create64(int len) { }

	public static int Dec(int len, UInt32[] x, UInt32[] z) { }

	public static int Dec(int len, UInt32[] z) { }

	public static int DecAt(int len, UInt32[] z, int zPos) { }

	public static int DecAt(int len, UInt32[] z, int zOff, int zPos) { }

	public static bool Eq(int len, UInt32[] x, UInt32[] y) { }

	public static UInt32[] FromBigInteger(int bits, BigInteger x) { }

	public static uint GetBit(UInt32[] x, int bit) { }

	public static bool Gte(int len, UInt32[] x, UInt32[] y) { }

	public static uint Inc(int len, UInt32[] z) { }

	public static uint Inc(int len, UInt32[] x, UInt32[] z) { }

	public static uint IncAt(int len, UInt32[] z, int zPos) { }

	public static uint IncAt(int len, UInt32[] z, int zOff, int zPos) { }

	public static bool IsOne(int len, UInt32[] x) { }

	public static bool IsZero(int len, UInt32[] x) { }

	public static void Mul(int len, UInt32[] x, UInt32[] y, UInt32[] zz) { }

	public static void Mul(int len, UInt32[] x, int xOff, UInt32[] y, int yOff, UInt32[] zz, int zzOff) { }

	public static uint Mul31BothAdd(int len, uint a, UInt32[] x, uint b, UInt32[] y, UInt32[] z, int zOff) { }

	public static uint MulWord(int len, uint x, UInt32[] y, UInt32[] z) { }

	public static uint MulWord(int len, uint x, UInt32[] y, int yOff, UInt32[] z, int zOff) { }

	public static uint MulWordAddTo(int len, uint x, UInt32[] y, int yOff, UInt32[] z, int zOff) { }

	public static uint MulWordDwordAddAt(int len, uint x, ulong y, UInt32[] z, int zPos) { }

	public static uint ShiftDownBit(int len, UInt32[] x, int xOff, uint c, UInt32[] z, int zOff) { }

	public static uint ShiftDownBit(int len, UInt32[] x, uint c, UInt32[] z) { }

	public static uint ShiftDownBit(int len, UInt32[] z, uint c) { }

	public static uint ShiftDownBit(int len, UInt32[] z, int zOff, uint c) { }

	public static uint ShiftDownBits(int len, UInt32[] z, int zOff, int bits, uint c) { }

	public static uint ShiftDownBits(int len, UInt32[] x, int xOff, int bits, uint c, UInt32[] z, int zOff) { }

	public static uint ShiftDownBits(int len, UInt32[] z, int bits, uint c) { }

	public static uint ShiftDownBits(int len, UInt32[] x, int bits, uint c, UInt32[] z) { }

	public static uint ShiftDownWord(int len, UInt32[] z, uint c) { }

	public static uint ShiftUpBit(int len, UInt32[] z, uint c) { }

	public static uint ShiftUpBit(int len, UInt32[] z, int zOff, uint c) { }

	public static uint ShiftUpBit(int len, UInt32[] x, uint c, UInt32[] z) { }

	public static uint ShiftUpBit(int len, UInt32[] x, int xOff, uint c, UInt32[] z, int zOff) { }

	public static ulong ShiftUpBit64(int len, UInt64[] x, int xOff, ulong c, UInt64[] z, int zOff) { }

	public static uint ShiftUpBits(int len, UInt32[] z, int bits, uint c) { }

	public static uint ShiftUpBits(int len, UInt32[] z, int zOff, int bits, uint c) { }

	public static uint ShiftUpBits(int len, UInt32[] x, int bits, uint c, UInt32[] z) { }

	public static uint ShiftUpBits(int len, UInt32[] x, int xOff, int bits, uint c, UInt32[] z, int zOff) { }

	public static ulong ShiftUpBits64(int len, UInt64[] z, int zOff, int bits, ulong c) { }

	public static ulong ShiftUpBits64(int len, UInt64[] x, int xOff, int bits, ulong c, UInt64[] z, int zOff) { }

	public static void Square(int len, UInt32[] x, int xOff, UInt32[] zz, int zzOff) { }

	public static void Square(int len, UInt32[] x, UInt32[] zz) { }

	public static uint SquareWordAdd(UInt32[] x, int xOff, int xPos, UInt32[] z, int zOff) { }

	public static uint SquareWordAdd(UInt32[] x, int xPos, UInt32[] z) { }

	public static int Sub(int len, UInt32[] x, UInt32[] y, UInt32[] z) { }

	public static int Sub(int len, UInt32[] x, int xOff, UInt32[] y, int yOff, UInt32[] z, int zOff) { }

	public static int Sub33At(int len, uint x, UInt32[] z, int zPos) { }

	public static int Sub33At(int len, uint x, UInt32[] z, int zOff, int zPos) { }

	public static int Sub33From(int len, uint x, UInt32[] z) { }

	public static int Sub33From(int len, uint x, UInt32[] z, int zOff) { }

	public static int SubBothFrom(int len, UInt32[] x, UInt32[] y, UInt32[] z) { }

	public static int SubBothFrom(int len, UInt32[] x, int xOff, UInt32[] y, int yOff, UInt32[] z, int zOff) { }

	public static int SubDWordAt(int len, ulong x, UInt32[] z, int zPos) { }

	public static int SubDWordAt(int len, ulong x, UInt32[] z, int zOff, int zPos) { }

	public static int SubDWordFrom(int len, ulong x, UInt32[] z, int zOff) { }

	public static int SubDWordFrom(int len, ulong x, UInt32[] z) { }

	public static int SubFrom(int len, UInt32[] x, UInt32[] z) { }

	public static int SubFrom(int len, UInt32[] x, int xOff, UInt32[] z, int zOff) { }

	public static int SubWordAt(int len, uint x, UInt32[] z, int zPos) { }

	public static int SubWordAt(int len, uint x, UInt32[] z, int zOff, int zPos) { }

	public static int SubWordFrom(int len, uint x, UInt32[] z) { }

	public static int SubWordFrom(int len, uint x, UInt32[] z, int zOff) { }

	public static BigInteger ToBigInteger(int len, UInt32[] x) { }

	public static void Zero(int len, UInt32[] z) { }

}
