namespace Org.BouncyCastle.Crypto.Parameters;

public class RsaKeyParameters : AsymmetricKeyParameter
{
	private readonly BigInteger modulus; //Field offset: 0x18
	private readonly BigInteger exponent; //Field offset: 0x20

	public BigInteger Exponent
	{
		 get { } //Length: 5
	}

	public BigInteger Modulus
	{
		 get { } //Length: 5
	}

	public RsaKeyParameters(bool isPrivate, BigInteger modulus, BigInteger exponent) { }

	public virtual bool Equals(object obj) { }

	public BigInteger get_Exponent() { }

	public BigInteger get_Modulus() { }

	public virtual int GetHashCode() { }

}
