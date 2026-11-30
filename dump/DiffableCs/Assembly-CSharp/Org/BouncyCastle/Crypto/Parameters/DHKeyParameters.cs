namespace Org.BouncyCastle.Crypto.Parameters;

public class DHKeyParameters : AsymmetricKeyParameter
{
	private readonly DHParameters parameters; //Field offset: 0x18
	private readonly DerObjectIdentifier algorithmOid; //Field offset: 0x20

	public DerObjectIdentifier AlgorithmOid
	{
		 get { } //Length: 5
	}

	public DHParameters Parameters
	{
		 get { } //Length: 5
	}

	protected DHKeyParameters(bool isPrivate, DHParameters parameters) { }

	protected DHKeyParameters(bool isPrivate, DHParameters parameters, DerObjectIdentifier algorithmOid) { }

	public virtual bool Equals(object obj) { }

	protected bool Equals(DHKeyParameters other) { }

	public DerObjectIdentifier get_AlgorithmOid() { }

	public DHParameters get_Parameters() { }

	public virtual int GetHashCode() { }

}
