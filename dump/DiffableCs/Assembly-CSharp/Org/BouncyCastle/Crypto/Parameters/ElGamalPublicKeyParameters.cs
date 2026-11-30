namespace Org.BouncyCastle.Crypto.Parameters;

public class ElGamalPublicKeyParameters : ElGamalKeyParameters
{
	private readonly BigInteger y; //Field offset: 0x20

	public BigInteger Y
	{
		 get { } //Length: 5
	}

	public ElGamalPublicKeyParameters(BigInteger y, ElGamalParameters parameters) { }

	public virtual bool Equals(object obj) { }

	protected bool Equals(ElGamalPublicKeyParameters other) { }

	public BigInteger get_Y() { }

	public virtual int GetHashCode() { }

}
