namespace Org.BouncyCastle.Crypto.Parameters;

public class ECPublicKeyParameters : ECKeyParameters
{
	private readonly ECPoint q; //Field offset: 0x30

	public ECPoint Q
	{
		 get { } //Length: 5
	}

	public ECPublicKeyParameters(ECPoint q, ECDomainParameters parameters) { }

	[Obsolete("Use version with explicit 'algorithm' parameter")]
	public ECPublicKeyParameters(ECPoint q, DerObjectIdentifier publicKeyParamSet) { }

	public ECPublicKeyParameters(string algorithm, ECPoint q, ECDomainParameters parameters) { }

	public ECPublicKeyParameters(string algorithm, ECPoint q, DerObjectIdentifier publicKeyParamSet) { }

	public virtual bool Equals(object obj) { }

	protected bool Equals(ECPublicKeyParameters other) { }

	public ECPoint get_Q() { }

	public virtual int GetHashCode() { }

}
