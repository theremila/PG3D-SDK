namespace Org.BouncyCastle.Crypto.Modes;

public class SicBlockCipher : IBlockCipher
{
	private readonly IBlockCipher cipher; //Field offset: 0x10
	private readonly int blockSize; //Field offset: 0x18
	private readonly Byte[] counter; //Field offset: 0x20
	private readonly Byte[] counterOut; //Field offset: 0x28
	private Byte[] IV; //Field offset: 0x30

	public override string AlgorithmName
	{
		 get { } //Length: 100
	}

	public override bool IsPartialBlockOkay
	{
		 get { } //Length: 3
	}

	public SicBlockCipher(IBlockCipher cipher) { }

	public override string get_AlgorithmName() { }

	public override bool get_IsPartialBlockOkay() { }

	public override int GetBlockSize() { }

	public override IBlockCipher GetUnderlyingCipher() { }

	public override void Init(bool forEncryption, ICipherParameters parameters) { }

	public override int ProcessBlock(Byte[] input, int inOff, Byte[] output, int outOff) { }

	public override void Reset() { }

}
