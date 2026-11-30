namespace Org.BouncyCastle.Crypto;

public interface IBufferedCipher
{

	public string AlgorithmName
	{
		 get { } //Length: 0
	}

	public int DoFinal(Byte[] input, Byte[] output, int outOff) { }

	public int DoFinal(Byte[] input, int inOff, int length, Byte[] output, int outOff) { }

	public int DoFinal(Byte[] output, int outOff) { }

	public Byte[] DoFinal(Byte[] input, int inOff, int length) { }

	public Byte[] DoFinal() { }

	public Byte[] DoFinal(Byte[] input) { }

	public string get_AlgorithmName() { }

	public int GetBlockSize() { }

	public int GetOutputSize(int inputLen) { }

	public int GetUpdateOutputSize(int inputLen) { }

	public void Init(bool forEncryption, ICipherParameters parameters) { }

	public Byte[] ProcessByte(byte input) { }

	public int ProcessByte(byte input, Byte[] output, int outOff) { }

	public Byte[] ProcessBytes(Byte[] input, int inOff, int length) { }

	public int ProcessBytes(Byte[] input, Byte[] output, int outOff) { }

	public Byte[] ProcessBytes(Byte[] input) { }

	public int ProcessBytes(Byte[] input, int inOff, int length, Byte[] output, int outOff) { }

	public void Reset() { }

}
