namespace Org.BouncyCastle.Math.EC;

internal class LongArray
{
	private static readonly UInt16[] INTERLEAVE2_TABLE; //Field offset: 0x0
	private const string ZEROES; //Field offset: 0x0
	private static readonly Int32[] INTERLEAVE3_TABLE; //Field offset: 0x8
	private static readonly Int32[] INTERLEAVE4_TABLE; //Field offset: 0x10
	private static readonly Int32[] INTERLEAVE5_TABLE; //Field offset: 0x18
	private static readonly Int64[] INTERLEAVE7_TABLE; //Field offset: 0x20
	internal static readonly Byte[] BitLengths; //Field offset: 0x28
	private Int64[] m_ints; //Field offset: 0x10

	public int Length
	{
		 get { } //Length: 26
	}

	private static LongArray() { }

	public LongArray(BigInteger bigInt) { }

	public LongArray(int intLen) { }

	public LongArray(Int64[] ints) { }

	public LongArray(Int64[] ints, int off, int len) { }

	private static void Add(Int64[] x, int xOff, Int64[] y, int yOff, int count) { }

	private static void Add(Int64[] x, int xOff, Int64[] y, int yOff, Int64[] z, int zOff, int count) { }

	private static void AddBoth(Int64[] x, int xOff, Int64[] y1, int y1Off, Int64[] y2, int y2Off, int count) { }

	public LongArray AddOne() { }

	private void AddShiftedByBitsSafe(LongArray other, int otherDegree, int bits) { }

	public void AddShiftedByWords(LongArray other, int words) { }

	private static long AddShiftedDown(Int64[] x, int xOff, Int64[] y, int yOff, int count, int shift) { }

	private static long AddShiftedUp(Int64[] x, int xOff, Int64[] y, int yOff, int count, int shift) { }

	private static int BitLength(long w) { }

	public LongArray Copy() { }

	public int Degree() { }

	private int DegreeFrom(int limit) { }

	private static void Distribute(Int64[] x, int src, int dst1, int dst2, int count) { }

	public override bool Equals(LongArray other) { }

	public virtual bool Equals(object obj) { }

	private static void FlipBit(Int64[] buf, int off, int n) { }

	private static void FlipVector(Int64[] x, int xOff, Int64[] y, int yOff, int yLen, int bits) { }

	private static void FlipWord(Int64[] buf, int off, int bit, long word) { }

	public int get_Length() { }

	public virtual int GetHashCode() { }

	public int GetUsedLength() { }

	public int GetUsedLengthFrom(int from) { }

	private static void Interleave(Int64[] x, int xOff, Int64[] z, int zOff, int count, int width) { }

	private static long Interleave2_32to64(int x) { }

	private static long Interleave2_n(long x, int rounds) { }

	private static void Interleave2_n(Int64[] x, int xOff, Int64[] z, int zOff, int count, int rounds) { }

	private static long Interleave3(long x) { }

	private static void Interleave3(Int64[] x, int xOff, Int64[] z, int zOff, int count) { }

	private static long Interleave3_13to65(int x) { }

	private static long Interleave3_21to63(int x) { }

	private static long Interleave4_16to64(int x) { }

	private static long Interleave5(long x) { }

	private static void Interleave5(Int64[] x, int xOff, Int64[] z, int zOff, int count) { }

	private static long Interleave7(long x) { }

	private static void Interleave7(Int64[] x, int xOff, Int64[] z, int zOff, int count) { }

	public bool IsOne() { }

	public bool IsZero() { }

	public LongArray ModInverse(int m, Int32[] ks) { }

	public LongArray ModMultiply(LongArray other, int m, Int32[] ks) { }

	public LongArray ModMultiplyAlt(LongArray other, int m, Int32[] ks) { }

	public LongArray ModMultiplyLD(LongArray other, int m, Int32[] ks) { }

	public LongArray ModReduce(int m, Int32[] ks) { }

	public LongArray ModSquare(int m, Int32[] ks) { }

	public LongArray ModSquareN(int n, int m, Int32[] ks) { }

	public LongArray Multiply(LongArray other, int m, Int32[] ks) { }

	private static void MultiplyWord(long a, Int64[] b, int bLen, Int64[] c, int cOff) { }

	public void Reduce(int m, Int32[] ks) { }

	private static void ReduceBit(Int64[] buf, int off, int bit, int m, Int32[] ks) { }

	private static void ReduceBitWise(Int64[] buf, int off, int BitLength, int m, Int32[] ks) { }

	private static int ReduceInPlace(Int64[] buf, int off, int len, int m, Int32[] ks) { }

	private static LongArray ReduceResult(Int64[] buf, int off, int len, int m, Int32[] ks) { }

	private static void ReduceVectorWise(Int64[] buf, int off, int len, int words, int m, Int32[] ks) { }

	private static void ReduceWord(Int64[] buf, int off, int bit, long word, int m, Int32[] ks) { }

	private static void ReduceWordWise(Int64[] buf, int off, int len, int toBit, int m, Int32[] ks) { }

	private Int64[] ResizedInts(int newLen) { }

	private static long ShiftUp(Int64[] x, int xOff, Int64[] z, int zOff, int count, int shift) { }

	private static long ShiftUp(Int64[] x, int xOff, int count, int shift) { }

	public LongArray Square(int m, Int32[] ks) { }

	private static void SquareInPlace(Int64[] x, int xLen, int m, Int32[] ks) { }

	private static bool TestBit(Int64[] buf, int off, int n) { }

	public bool TestBitZero() { }

	public BigInteger ToBigInteger() { }

	public virtual string ToString() { }

}
