namespace Org.BouncyCastle.Crypto;

public interface IDigest
{

	public string AlgorithmName
	{
		 get { } //Length: 0
	}

	public void BlockUpdate(Byte[] input, int inOff, int length) { }

	public int DoFinal(Byte[] output, int outOff) { }

	public string get_AlgorithmName() { }

	public int GetByteLength() { }

	public int GetDigestSize() { }

	public void Reset() { }

	public void Update(byte input) { }

}
