namespace Org.BouncyCastle.Crypto.Engines;

public class SeedEngine : IBlockCipher
{
	private const int BlockSize; //Field offset: 0x0
	private static readonly UInt32[] SS0; //Field offset: 0x0
	private static readonly UInt32[] SS1; //Field offset: 0x8
	private static readonly UInt32[] SS2; //Field offset: 0x10
	private static readonly UInt32[] SS3; //Field offset: 0x18
	private static readonly UInt32[] KC; //Field offset: 0x20
	private Int32[] wKey; //Field offset: 0x10
	private bool forEncryption; //Field offset: 0x18

	public override string AlgorithmName
	{
		 get { } //Length: 44
	}

	public override bool IsPartialBlockOkay
	{
		 get { } //Length: 3
	}

	private static SeedEngine() { }

	public SeedEngine() { }

	private long bytesToLong(Byte[] src, int srcOff) { }

	private Int32[] createWorkingKey(Byte[] inKey) { }

	private int extractW0(long lVal) { }

	private int extractW1(long lVal) { }

	private long F(int ki0, int ki1, long r) { }

	private int G(int x) { }

	public override string get_AlgorithmName() { }

	public override bool get_IsPartialBlockOkay() { }

	public override int GetBlockSize() { }

	public override void Init(bool forEncryption, ICipherParameters parameters) { }

	private void longToBytes(Byte[] dest, int destOff, long value) { }

	private int phaseCalc1(int r0, int ki0, int r1, int ki1) { }

	private int phaseCalc2(int r0, int ki0, int r1, int ki1) { }

	public override int ProcessBlock(Byte[] inBuf, int inOff, Byte[] outBuf, int outOff) { }

	public override void Reset() { }

	private long rotateLeft8(long x) { }

	private long rotateRight8(long x) { }

}
