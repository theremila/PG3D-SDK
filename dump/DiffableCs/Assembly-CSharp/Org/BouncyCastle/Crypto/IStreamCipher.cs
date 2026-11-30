namespace Org.BouncyCastle.Crypto;

public interface IStreamCipher
{

	public string AlgorithmName
	{
		 get { } //Length: 0
	}

	public string get_AlgorithmName() { }

	public void Init(bool forEncryption, ICipherParameters parameters) { }

	public void ProcessBytes(Byte[] input, int inOff, int length, Byte[] output, int outOff) { }

	public void Reset() { }

	public byte ReturnByte(byte input) { }

}
