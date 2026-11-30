namespace Org.BouncyCastle.Crypto.Parameters;

public class DHPublicKeyParameters : DHKeyParameters
{
	private readonly BigInteger y; //Field offset: 0x28

	public BigInteger Y
	{
		 get { } //Length: 5
	}

	public DHPublicKeyParameters(BigInteger y, DHParameters parameters) { }

	public DHPublicKeyParameters(BigInteger y, DHParameters parameters, DerObjectIdentifier algorithmOid) { }

	public virtual bool Equals(object obj) { }

	protected bool Equals(DHPublicKeyParameters other) { }

	public BigInteger get_Y() { }

	public virtual int GetHashCode() { }

}
