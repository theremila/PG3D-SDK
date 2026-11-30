namespace Org.BouncyCastle.Crypto.Engines;

public class SkipjackEngine : IBlockCipher
{
	private const int BLOCK_SIZE; //Field offset: 0x0
	private static readonly Int16[] ftable; //Field offset: 0x0
	private Int32[] key0; //Field offset: 0x10
	private Int32[] key1; //Field offset: 0x18
	private Int32[] key2; //Field offset: 0x20
	private Int32[] key3; //Field offset: 0x28
	private bool encrypting; //Field offset: 0x30

	public override string AlgorithmName
	{
		 get { } //Length: 44
	}

	public override bool IsPartialBlockOkay
	{
		 get { } //Length: 3
	}

	private static SkipjackEngine() { }

	public SkipjackEngine() { }

	public override int DecryptBlock(Byte[] input, int inOff, Byte[] outBytes, int outOff) { }

	public override int EncryptBlock(Byte[] input, int inOff, Byte[] outBytes, int outOff) { }

	private int G(int k, int w) { }

	public override string get_AlgorithmName() { }

	public override bool get_IsPartialBlockOkay() { }

	public override int GetBlockSize() { }

	private int H(int k, int w) { }

	public override void Init(bool forEncryption, ICipherParameters parameters) { }

	public override int ProcessBlock(Byte[] input, int inOff, Byte[] output, int outOff) { }

	public override void Reset() { }

}
