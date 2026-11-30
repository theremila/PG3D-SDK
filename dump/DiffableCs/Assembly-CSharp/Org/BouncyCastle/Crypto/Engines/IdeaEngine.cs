namespace Org.BouncyCastle.Crypto.Engines;

public class IdeaEngine : IBlockCipher
{
	private const int BLOCK_SIZE; //Field offset: 0x0
	private static readonly int MASK; //Field offset: 0x0
	private static readonly int BASE; //Field offset: 0x4
	private Int32[] workingKey; //Field offset: 0x10

	public override string AlgorithmName
	{
		 get { } //Length: 44
	}

	public override bool IsPartialBlockOkay
	{
		 get { } //Length: 3
	}

	private static IdeaEngine() { }

	public IdeaEngine() { }

	private int AddInv(int x) { }

	private int BytesToWord(Byte[] input, int inOff) { }

	private Int32[] ExpandKey(Byte[] uKey) { }

	private Int32[] GenerateWorkingKey(bool forEncryption, Byte[] userKey) { }

	public override string get_AlgorithmName() { }

	public override bool get_IsPartialBlockOkay() { }

	public override int GetBlockSize() { }

	private void IdeaFunc(Int32[] workingKey, Byte[] input, int inOff, Byte[] outBytes, int outOff) { }

	public override void Init(bool forEncryption, ICipherParameters parameters) { }

	private Int32[] InvertKey(Int32[] inKey) { }

	private int Mul(int x, int y) { }

	private int MulInv(int x) { }

	public override int ProcessBlock(Byte[] input, int inOff, Byte[] output, int outOff) { }

	public override void Reset() { }

	private void WordToBytes(int word, Byte[] outBytes, int outOff) { }

}
