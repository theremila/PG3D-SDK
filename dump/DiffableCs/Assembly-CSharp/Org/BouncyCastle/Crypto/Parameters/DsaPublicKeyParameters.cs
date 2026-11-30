namespace Org.BouncyCastle.Crypto.Parameters;

public class DsaPublicKeyParameters : DsaKeyParameters
{
	private readonly BigInteger y; //Field offset: 0x20

	public BigInteger Y
	{
		 get { } //Length: 5
	}

	public DsaPublicKeyParameters(BigInteger y, DsaParameters parameters) { }

	public virtual bool Equals(object obj) { }

	protected bool Equals(DsaPublicKeyParameters other) { }

	public BigInteger get_Y() { }

	public virtual int GetHashCode() { }

}
