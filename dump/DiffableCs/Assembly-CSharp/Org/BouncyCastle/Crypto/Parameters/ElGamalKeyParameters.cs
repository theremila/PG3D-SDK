namespace Org.BouncyCastle.Crypto.Parameters;

public class ElGamalKeyParameters : AsymmetricKeyParameter
{
	private readonly ElGamalParameters parameters; //Field offset: 0x18

	public ElGamalParameters Parameters
	{
		 get { } //Length: 5
	}

	protected ElGamalKeyParameters(bool isPrivate, ElGamalParameters parameters) { }

	public virtual bool Equals(object obj) { }

	protected bool Equals(ElGamalKeyParameters other) { }

	public ElGamalParameters get_Parameters() { }

	public virtual int GetHashCode() { }

}
