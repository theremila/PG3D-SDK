namespace Org.BouncyCastle.Crypto;

public interface IBlockCipher
{

	public string AlgorithmName
	{
		 get { } //Length: 0
	}

	public bool IsPartialBlockOkay
	{
		 get { } //Length: 0
	}

	public string get_AlgorithmName() { }

	public bool get_IsPartialBlockOkay() { }

	public int GetBlockSize() { }

	public void Init(bool forEncryption, ICipherParameters parameters) { }

	public int ProcessBlock(Byte[] inBuf, int inOff, Byte[] outBuf, int outOff) { }

	public void Reset() { }

}
