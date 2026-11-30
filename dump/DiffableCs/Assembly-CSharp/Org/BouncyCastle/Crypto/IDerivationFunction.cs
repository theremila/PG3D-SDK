namespace Org.BouncyCastle.Crypto;

public interface IDerivationFunction
{

	public IDigest Digest
	{
		 get { } //Length: 0
	}

	public int GenerateBytes(Byte[] output, int outOff, int length) { }

	public IDigest get_Digest() { }

	public void Init(IDerivationParameters parameters) { }

}
