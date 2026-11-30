namespace Org.BouncyCastle.Crypto.Engines;

public class DesEngine : IBlockCipher
{
	internal const int BLOCK_SIZE; //Field offset: 0x0
	private static readonly Int16[] bytebit; //Field offset: 0x0
	private static readonly Int32[] bigbyte; //Field offset: 0x8
	private static readonly Byte[] pc1; //Field offset: 0x10
	private static readonly Byte[] totrot; //Field offset: 0x18
	private static readonly Byte[] pc2; //Field offset: 0x20
	private static readonly UInt32[] SP1; //Field offset: 0x28
	private static readonly UInt32[] SP2; //Field offset: 0x30
	private static readonly UInt32[] SP3; //Field offset: 0x38
	private static readonly UInt32[] SP4; //Field offset: 0x40
	private static readonly UInt32[] SP5; //Field offset: 0x48
	private static readonly UInt32[] SP6; //Field offset: 0x50
	private static readonly UInt32[] SP7; //Field offset: 0x58
	private static readonly UInt32[] SP8; //Field offset: 0x60
	private Int32[] workingKey; //Field offset: 0x10

	public override string AlgorithmName
	{
		 get { } //Length: 44
	}

	public override bool IsPartialBlockOkay
	{
		 get { } //Length: 3
	}

	private static DesEngine() { }

	public DesEngine() { }

	internal static void DesFunc(Int32[] wKey, Byte[] input, int inOff, Byte[] outBytes, int outOff) { }

	protected static Int32[] GenerateWorkingKey(bool encrypting, Byte[] key) { }

	public override string get_AlgorithmName() { }

	public override bool get_IsPartialBlockOkay() { }

	public override int GetBlockSize() { }

	public override Int32[] GetWorkingKey() { }

	public override void Init(bool forEncryption, ICipherParameters parameters) { }

	public override int ProcessBlock(Byte[] input, int inOff, Byte[] output, int outOff) { }

	public override void Reset() { }

}
