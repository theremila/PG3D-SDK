namespace Org.BouncyCastle.Crypto.Modes;

public class CbcBlockCipher : IBlockCipher
{
	private Byte[] IV; //Field offset: 0x10
	private Byte[] cbcV; //Field offset: 0x18
	private Byte[] cbcNextV; //Field offset: 0x20
	private int blockSize; //Field offset: 0x28
	private IBlockCipher cipher; //Field offset: 0x30
	private bool encrypting; //Field offset: 0x38

	public override string AlgorithmName
	{
		 get { } //Length: 100
	}

	public override bool IsPartialBlockOkay
	{
		 get { } //Length: 3
	}

	public CbcBlockCipher(IBlockCipher cipher) { }

	private int DecryptBlock(Byte[] input, int inOff, Byte[] outBytes, int outOff) { }

	private int EncryptBlock(Byte[] input, int inOff, Byte[] outBytes, int outOff) { }

	public override string get_AlgorithmName() { }

	public override bool get_IsPartialBlockOkay() { }

	public override int GetBlockSize() { }

	public IBlockCipher GetUnderlyingCipher() { }

	public override void Init(bool forEncryption, ICipherParameters parameters) { }

	public override int ProcessBlock(Byte[] input, int inOff, Byte[] output, int outOff) { }

	public override void Reset() { }

}
