namespace Org.BouncyCastle.Crypto;

public interface ISigner
{

	public string AlgorithmName
	{
		 get { } //Length: 0
	}

	public void BlockUpdate(Byte[] input, int inOff, int length) { }

	public Byte[] GenerateSignature() { }

	public string get_AlgorithmName() { }

	public void Init(bool forSigning, ICipherParameters parameters) { }

	public void Reset() { }

	public void Update(byte input) { }

	public bool VerifySignature(Byte[] signature) { }

}
