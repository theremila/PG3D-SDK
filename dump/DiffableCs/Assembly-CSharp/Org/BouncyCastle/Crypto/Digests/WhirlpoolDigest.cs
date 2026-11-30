namespace Org.BouncyCastle.Crypto.Digests;

public sealed class WhirlpoolDigest : IDigest, IMemoable
{
	private const int BYTE_LENGTH; //Field offset: 0x0
	private const int DIGEST_LENGTH_BYTES; //Field offset: 0x0
	private const int ROUNDS; //Field offset: 0x0
	private const int REDUCTION_POLYNOMIAL; //Field offset: 0x0
	private static readonly Int32[] SBOX; //Field offset: 0x0
	private const int BITCOUNT_ARRAY_SIZE; //Field offset: 0x0
	private static readonly Int64[] C0; //Field offset: 0x8
	private static readonly Int64[] C1; //Field offset: 0x10
	private static readonly Int64[] C2; //Field offset: 0x18
	private static readonly Int64[] C3; //Field offset: 0x20
	private static readonly Int64[] C4; //Field offset: 0x28
	private static readonly Int64[] C5; //Field offset: 0x30
	private static readonly Int64[] C6; //Field offset: 0x38
	private static readonly Int64[] C7; //Field offset: 0x40
	private static readonly Int16[] EIGHT; //Field offset: 0x48
	private readonly Int64[] _rc; //Field offset: 0x10
	private Byte[] _buffer; //Field offset: 0x18
	private int _bufferPos; //Field offset: 0x20
	private Int16[] _bitCount; //Field offset: 0x28
	private Int64[] _hash; //Field offset: 0x30
	private Int64[] _K; //Field offset: 0x38
	private Int64[] _L; //Field offset: 0x40
	private Int64[] _block; //Field offset: 0x48
	private Int64[] _state; //Field offset: 0x50

	public override string AlgorithmName
	{
		 get { } //Length: 44
	}

	private static WhirlpoolDigest() { }

	public WhirlpoolDigest() { }

	public WhirlpoolDigest(WhirlpoolDigest originalDigest) { }

	public override void BlockUpdate(Byte[] input, int inOff, int length) { }

	private static long bytesToLongFromBuffer(Byte[] buffer, int startPos) { }

	private static void convertLongToByteArray(long inputLong, Byte[] outputArray, int offSet) { }

	public override IMemoable Copy() { }

	private Byte[] copyBitLength() { }

	public override int DoFinal(Byte[] output, int outOff) { }

	private void finish() { }

	public override string get_AlgorithmName() { }

	public override int GetByteLength() { }

	public override int GetDigestSize() { }

	private void increment() { }

	private static int maskWithReductionPolynomial(int input) { }

	private static long packIntoLong(int b7, int b6, int b5, int b4, int b3, int b2, int b1, int b0) { }

	private void processBlock() { }

	private void processFilledBuffer() { }

	public override void Reset() { }

	public override void Reset(IMemoable other) { }

	public override void Update(byte input) { }

}
