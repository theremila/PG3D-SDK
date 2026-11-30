namespace Org.BouncyCastle.Crypto.Parameters;

public class DHPrivateKeyParameters : DHKeyParameters
{
	private readonly BigInteger x; //Field offset: 0x28

	public BigInteger X
	{
		 get { } //Length: 5
	}

	public DHPrivateKeyParameters(BigInteger x, DHParameters parameters) { }

	public DHPrivateKeyParameters(BigInteger x, DHParameters parameters, DerObjectIdentifier algorithmOid) { }

	public virtual bool Equals(object obj) { }

	protected bool Equals(DHPrivateKeyParameters other) { }

	public BigInteger get_X() { }

	public virtual int GetHashCode() { }

}
