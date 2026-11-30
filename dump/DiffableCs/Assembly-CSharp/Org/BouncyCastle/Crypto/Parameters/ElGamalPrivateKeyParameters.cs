namespace Org.BouncyCastle.Crypto.Parameters;

public class ElGamalPrivateKeyParameters : ElGamalKeyParameters
{
	private readonly BigInteger x; //Field offset: 0x20

	public BigInteger X
	{
		 get { } //Length: 5
	}

	public ElGamalPrivateKeyParameters(BigInteger x, ElGamalParameters parameters) { }

	public virtual bool Equals(object obj) { }

	protected bool Equals(ElGamalPrivateKeyParameters other) { }

	public BigInteger get_X() { }

	public virtual int GetHashCode() { }

}
