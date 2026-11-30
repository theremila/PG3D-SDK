namespace Org.BouncyCastle.Crypto.Parameters;

public class RsaPrivateCrtKeyParameters : RsaKeyParameters
{
	private readonly BigInteger e; //Field offset: 0x28
	private readonly BigInteger p; //Field offset: 0x30
	private readonly BigInteger q; //Field offset: 0x38
	private readonly BigInteger dP; //Field offset: 0x40
	private readonly BigInteger dQ; //Field offset: 0x48
	private readonly BigInteger qInv; //Field offset: 0x50

	public BigInteger DP
	{
		 get { } //Length: 5
	}

	public BigInteger DQ
	{
		 get { } //Length: 5
	}

	public BigInteger P
	{
		 get { } //Length: 5
	}

	public BigInteger PublicExponent
	{
		 get { } //Length: 5
	}

	public BigInteger Q
	{
		 get { } //Length: 5
	}

	public BigInteger QInv
	{
		 get { } //Length: 5
	}

	public RsaPrivateCrtKeyParameters(BigInteger modulus, BigInteger publicExponent, BigInteger privateExponent, BigInteger p, BigInteger q, BigInteger dP, BigInteger dQ, BigInteger qInv) { }

	public virtual bool Equals(object obj) { }

	public BigInteger get_DP() { }

	public BigInteger get_DQ() { }

	public BigInteger get_P() { }

	public BigInteger get_PublicExponent() { }

	public BigInteger get_Q() { }

	public BigInteger get_QInv() { }

	public virtual int GetHashCode() { }

	private static void ValidateValue(BigInteger x, string name, string desc) { }

}
