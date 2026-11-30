namespace Org.BouncyCastle.Crypto;

public interface IWrapper
{

	public string AlgorithmName
	{
		 get { } //Length: 0
	}

	public string get_AlgorithmName() { }

	public void Init(bool forWrapping, ICipherParameters parameters) { }

	public Byte[] Unwrap(Byte[] input, int inOff, int length) { }

	public Byte[] Wrap(Byte[] input, int inOff, int length) { }

}
