namespace Org.BouncyCastle.Crypto.Parameters;

public class ECPrivateKeyParameters : ECKeyParameters
{
	private readonly BigInteger d; //Field offset: 0x30

	public BigInteger D
	{
		 get { } //Length: 5
	}

	public ECPrivateKeyParameters(BigInteger d, ECDomainParameters parameters) { }

	[Obsolete("Use version with explicit 'algorithm' parameter")]
	public ECPrivateKeyParameters(BigInteger d, DerObjectIdentifier publicKeyParamSet) { }

	public ECPrivateKeyParameters(string algorithm, BigInteger d, ECDomainParameters parameters) { }

	public ECPrivateKeyParameters(string algorithm, BigInteger d, DerObjectIdentifier publicKeyParamSet) { }

	public virtual bool Equals(object obj) { }

	protected bool Equals(ECPrivateKeyParameters other) { }

	public BigInteger get_D() { }

	public virtual int GetHashCode() { }

}
