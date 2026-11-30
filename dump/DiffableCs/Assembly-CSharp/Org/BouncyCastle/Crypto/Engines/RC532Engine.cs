namespace Org.BouncyCastle.Crypto.Engines;

public class RC532Engine : IBlockCipher
{
	private static readonly int P32; //Field offset: 0x0
	private static readonly int Q32; //Field offset: 0x4
	private int _noRounds; //Field offset: 0x10
	private Int32[] _S; //Field offset: 0x18
	private bool forEncryption; //Field offset: 0x20

	public override string AlgorithmName
	{
		 get { } //Length: 44
	}

	public override bool IsPartialBlockOkay
	{
		 get { } //Length: 3
	}

	private static RC532Engine() { }

	public RC532Engine() { }

	private int BytesToWord(Byte[] src, int srcOff) { }

	private int DecryptBlock(Byte[] input, int inOff, Byte[] outBytes, int outOff) { }

	private int EncryptBlock(Byte[] input, int inOff, Byte[] outBytes, int outOff) { }

	public override string get_AlgorithmName() { }

	public override bool get_IsPartialBlockOkay() { }

	public override int GetBlockSize() { }

	public override void Init(bool forEncryption, ICipherParameters parameters) { }

	public override int ProcessBlock(Byte[] input, int inOff, Byte[] output, int outOff) { }

	public override void Reset() { }

	private int RotateLeft(int x, int y) { }

	private int RotateRight(int x, int y) { }

	private void SetKey(Byte[] key) { }

	private void WordToBytes(int word, Byte[] dst, int dstOff) { }

}
