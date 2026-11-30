namespace Org.BouncyCastle.Crypto;

public interface ISignatureFactory
{

	public object AlgorithmDetails
	{
		 get { } //Length: 0
	}

	public IStreamCalculator CreateCalculator() { }

	public object get_AlgorithmDetails() { }

}
