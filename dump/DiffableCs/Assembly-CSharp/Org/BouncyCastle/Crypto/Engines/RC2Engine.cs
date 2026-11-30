namespace Org.BouncyCastle.Crypto.Engines;

public class RC2Engine : IBlockCipher
{
	private static readonly Byte[] piTable; //Field offset: 0x0
	private const int BLOCK_SIZE; //Field offset: 0x0
	private Int32[] workingKey; //Field offset: 0x10
	private bool encrypting; //Field offset: 0x18

	public override string AlgorithmName
	{
		 get { } //Length: 44
	}

	public override bool IsPartialBlockOkay
	{
		 get { } //Length: 3
	}

	private static RC2Engine() { }

	public RC2Engine() { }

	private void DecryptBlock(Byte[] input, int inOff, Byte[] outBytes, int outOff) { }

	private void EncryptBlock(Byte[] input, int inOff, Byte[] outBytes, int outOff) { }

	private Int32[] GenerateWorkingKey(Byte[] key, int bits) { }

	public override string get_AlgorithmName() { }

	public override bool get_IsPartialBlockOkay() { }

	public override int GetBlockSize() { }

	public override void Init(bool forEncryption, ICipherParameters parameters) { }

	public override int ProcessBlock(Byte[] input, int inOff, Byte[] output, int outOff) { }

	public override void Reset() { }

	private int RotateWordLeft(int x, int y) { }

}
