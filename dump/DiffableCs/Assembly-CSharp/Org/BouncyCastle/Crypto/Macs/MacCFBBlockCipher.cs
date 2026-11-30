namespace Org.BouncyCastle.Crypto.Macs;

internal class MacCFBBlockCipher : IBlockCipher
{
	private Byte[] IV; //Field offset: 0x10
	private Byte[] cfbV; //Field offset: 0x18
	private Byte[] cfbOutV; //Field offset: 0x20
	private readonly int blockSize; //Field offset: 0x28
	private readonly IBlockCipher cipher; //Field offset: 0x30

	public override string AlgorithmName
	{
		 get { } //Length: 147
	}

	public override bool IsPartialBlockOkay
	{
		 get { } //Length: 3
	}

	public MacCFBBlockCipher(IBlockCipher cipher, int bitBlockSize) { }

	public override string get_AlgorithmName() { }

	public override bool get_IsPartialBlockOkay() { }

	public override int GetBlockSize() { }

	public void GetMacBlock(Byte[] mac) { }

	public override void Init(bool forEncryption, ICipherParameters parameters) { }

	public override int ProcessBlock(Byte[] input, int inOff, Byte[] outBytes, int outOff) { }

	public override void Reset() { }

}
