namespace Org.BouncyCastle.Crypto;

public interface IAsymmetricBlockCipher
{

	public string AlgorithmName
	{
		 get { } //Length: 0
	}

	public string get_AlgorithmName() { }

	public int GetInputBlockSize() { }

	public int GetOutputBlockSize() { }

	public void Init(bool forEncryption, ICipherParameters parameters) { }

	public Byte[] ProcessBlock(Byte[] inBuf, int inOff, int inLen) { }

}
