namespace Org.BouncyCastle.Asn1.Pkcs;

public class DHParameter : Asn1Encodable
{
	internal DerInteger p; //Field offset: 0x10
	internal DerInteger g; //Field offset: 0x18
	internal DerInteger l; //Field offset: 0x20

	public BigInteger G
	{
		 get { } //Length: 29
	}

	public BigInteger L
	{
		 get { } //Length: 21
	}

	public BigInteger P
	{
		 get { } //Length: 29
	}

	public DHParameter(BigInteger p, BigInteger g, int l) { }

	public DHParameter(Asn1Sequence seq) { }

	public BigInteger get_G() { }

	public BigInteger get_L() { }

	public BigInteger get_P() { }

	public virtual Asn1Object ToAsn1Object() { }

}
