namespace Org.BouncyCastle.Math;

public class BigInteger
{
	internal static readonly Int32[][] primeLists; //Field offset: 0x0
	private const int BytesPerInt; //Field offset: 0x0
	private const int chunk16; //Field offset: 0x0
	private const int chunk10; //Field offset: 0x0
	private const int chunk8; //Field offset: 0x0
	private const int chunk2; //Field offset: 0x0
	private const int BitsPerInt; //Field offset: 0x0
	private const int BitsPerByte; //Field offset: 0x0
	private const ulong UIMASK; //Field offset: 0x0
	private const long IMASK; //Field offset: 0x0
	internal static readonly Int32[] primeProducts; //Field offset: 0x8
	private static readonly Int32[] ZeroMagnitude; //Field offset: 0x10
	private static readonly Byte[] ZeroEncoding; //Field offset: 0x18
	private static readonly BigInteger[] SMALL_CONSTANTS; //Field offset: 0x20
	public static readonly BigInteger Zero; //Field offset: 0x28
	public static readonly BigInteger One; //Field offset: 0x30
	public static readonly BigInteger Two; //Field offset: 0x38
	public static readonly BigInteger Three; //Field offset: 0x40
	public static readonly BigInteger Ten; //Field offset: 0x48
	private static readonly Byte[] BitLengthTable; //Field offset: 0x50
	private static readonly BigInteger radix2; //Field offset: 0x58
	private static readonly BigInteger radix2E; //Field offset: 0x60
	private static readonly BigInteger radix8; //Field offset: 0x68
	private static readonly BigInteger radix8E; //Field offset: 0x70
	private static readonly BigInteger radix10; //Field offset: 0x78
	private static readonly BigInteger radix10E; //Field offset: 0x80
	private static readonly BigInteger radix16; //Field offset: 0x88
	private static readonly BigInteger radix16E; //Field offset: 0x90
	private static readonly SecureRandom RandomSource; //Field offset: 0x98
	private static readonly Int32[] ExpWindowThresholds; //Field offset: 0xA0
	private Int32[] magnitude; //Field offset: 0x10
	private int sign; //Field offset: 0x18
	private int nBits; //Field offset: 0x1C
	private int nBitLength; //Field offset: 0x20
	private int mQuote; //Field offset: 0x24

	public int BitCount
	{
		 get { } //Length: 329
	}

	public int BitLength
	{
		 get { } //Length: 135
	}

	public int IntValue
	{
		 get { } //Length: 75
	}

	public long LongValue
	{
		 get { } //Length: 114
	}

	public int SignValue
	{
		 get { } //Length: 4
	}

	private static BigInteger() { }

	private BigInteger(int signum, Int32[] mag, bool checkMag) { }

	public BigInteger(string value) { }

	public BigInteger(string str, int radix) { }

	public BigInteger(Byte[] bytes) { }

	public BigInteger(Byte[] bytes, int offset, int length) { }

	public BigInteger(int sign, Byte[] bytes) { }

	public BigInteger(int sign, Byte[] bytes, int offset, int length) { }

	public BigInteger(int sizeInBits, Random random) { }

	public BigInteger(int bitLength, int certainty, Random random) { }

	public BigInteger Abs() { }

	public BigInteger Add(BigInteger value) { }

	private static Int32[] AddMagnitudes(Int32[] a, Int32[] b) { }

	private BigInteger AddToMagnitude(Int32[] magToAdd) { }

	public BigInteger And(BigInteger value) { }

	public BigInteger AndNot(BigInteger val) { }

	private static void AppendZeroExtendedString(StringBuilder sb, string s, int minLength) { }

	internal static BigInteger Arbitrary(int sizeInBits) { }

	public static int BitCnt(int i) { }

	internal static int BitLen(int w) { }

	private static int CalcBitLength(int sign, int indx, Int32[] mag) { }

	private bool CheckProbablePrime(int certainty, Random random, bool randomlySelected) { }

	public BigInteger ClearBit(int n) { }

	private static int CompareNoLeadingZeroes(int xIndx, Int32[] x, int yIndx, Int32[] y) { }

	public int CompareTo(object obj) { }

	public int CompareTo(BigInteger value) { }

	private static int CompareTo(int xIndx, Int32[] x, int yIndx, Int32[] y) { }

	private static BigInteger CreateUValueOf(ulong value) { }

	private static BigInteger CreateValueOf(long value) { }

	private static int CreateWindowEntry(int mult, int zeroes) { }

	private Int32[] Divide(Int32[] x, Int32[] y) { }

	public BigInteger Divide(BigInteger val) { }

	public BigInteger[] DivideAndRemainder(BigInteger val) { }

	private BigInteger DivideWords(int w) { }

	private static Int32[] doSubBigLil(Int32[] bigMag, Int32[] lilMag) { }

	public virtual bool Equals(object obj) { }

	private static BigInteger ExtEuclid(BigInteger a, BigInteger b, out BigInteger u1Out) { }

	public BigInteger FlipBit(int n) { }

	private BigInteger FlipExistingBit(int n) { }

	public BigInteger Gcd(BigInteger value) { }

	public int get_BitCount() { }

	public int get_BitLength() { }

	public int get_IntValue() { }

	public long get_LongValue() { }

	public int get_SignValue() { }

	private static int GetByteLength(int nBits) { }

	public virtual int GetHashCode() { }

	public int GetLowestSetBit() { }

	private int GetLowestSetBitMaskFirst(int firstWordMask) { }

	private int GetMQuote() { }

	private static Int32[] GetWindowList(Int32[] mag, int extraBits) { }

	private BigInteger Inc() { }

	private bool IsEqualMagnitude(BigInteger x) { }

	internal bool IsProbablePrime(int certainty, bool randomlySelected) { }

	public bool IsProbablePrime(int certainty) { }

	private Int32[] LastNBits(int n) { }

	private static Int32[] MakeMagnitude(Byte[] bytes, int offset, int length) { }

	public BigInteger Max(BigInteger value) { }

	public BigInteger Min(BigInteger value) { }

	public BigInteger Mod(BigInteger m) { }

	public BigInteger ModInverse(BigInteger m) { }

	private static int ModInverse32(int d) { }

	private static long ModInverse64(long d) { }

	private BigInteger ModInversePow2(BigInteger m) { }

	public BigInteger ModPow(BigInteger e, BigInteger m) { }

	private static BigInteger ModPowBarrett(BigInteger b, BigInteger e, BigInteger m) { }

	private static BigInteger ModPowMonty(BigInteger b, BigInteger e, BigInteger m, bool convert) { }

	private static void MontgomeryReduce(Int32[] x, Int32[] m, uint mDash) { }

	public BigInteger Multiply(BigInteger val) { }

	private static Int32[] Multiply(Int32[] x, Int32[] y, Int32[] z) { }

	private static void MultiplyMonty(Int32[] a, Int32[] x, Int32[] y, Int32[] m, uint mDash, bool smallMontyModulus) { }

	private static uint MultiplyMontyNIsOne(uint x, uint y, uint m, uint mDash) { }

	public BigInteger Negate() { }

	public BigInteger NextProbablePrime() { }

	public BigInteger Not() { }

	public BigInteger Or(BigInteger value) { }

	public BigInteger Pow(int exp) { }

	public static BigInteger ProbablePrime(int bitLength, Random random) { }

	private bool QuickPow2Check() { }

	public bool RabinMillerTest(int certainty, Random random) { }

	internal bool RabinMillerTest(int certainty, Random random, bool randomlySelected) { }

	private static BigInteger ReduceBarrett(BigInteger x, BigInteger m, BigInteger mr, BigInteger yu) { }

	private int Remainder(int m) { }

	public BigInteger Remainder(BigInteger n) { }

	private static Int32[] Remainder(Int32[] x, Int32[] y) { }

	private BigInteger RemainderWords(int w) { }

	public BigInteger SetBit(int n) { }

	private static Int32[] ShiftLeft(Int32[] mag, int n) { }

	public BigInteger ShiftLeft(int n) { }

	private static int ShiftLeftOneInPlace(Int32[] x, int carry) { }

	public BigInteger ShiftRight(int n) { }

	private static void ShiftRightInPlace(int start, Int32[] mag, int n) { }

	private static void ShiftRightOneInPlace(int start, Int32[] mag) { }

	public BigInteger Square() { }

	private static Int32[] Square(Int32[] w, Int32[] x) { }

	private static void SquareMonty(Int32[] a, Int32[] x, Int32[] m, uint mDash, bool smallMontyModulus) { }

	public BigInteger Subtract(BigInteger n) { }

	private static Int32[] Subtract(int xStart, Int32[] x, int yStart, Int32[] y) { }

	public bool TestBit(int n) { }

	private Byte[] ToByteArray(bool unsigned) { }

	public Byte[] ToByteArray() { }

	public Byte[] ToByteArrayUnsigned() { }

	public string ToString(int radix) { }

	public virtual string ToString() { }

	public static BigInteger ValueOf(long value) { }

	public BigInteger Xor(BigInteger value) { }

	private static void ZeroOut(Int32[] x) { }

}
