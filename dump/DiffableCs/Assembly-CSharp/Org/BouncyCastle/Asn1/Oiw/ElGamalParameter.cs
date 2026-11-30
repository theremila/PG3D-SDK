namespace Org.BouncyCastle.Asn1.Oiw;

public class ElGamalParameter : Asn1Encodable
{
	internal DerInteger p; //Field offset: 0x10
	internal DerInteger g; //Field offset: 0x18

	public BigInteger G
	{
		 get { } //Length: 29
	}

	public BigInteger P
	{
		 get { } //Length: 29
	}

	public ElGamalParameter(BigInteger p, BigInteger g) { }

	public ElGamalParameter(Asn1Sequence seq) { }

	public BigInteger get_G() { }

	public BigInteger get_P() { }

	public virtual Asn1Object ToAsn1Object() { }

}
