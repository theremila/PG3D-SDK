namespace Org.BouncyCastle.Asn1.X509;

public class RsaPublicKeyStructure : Asn1Encodable
{
	private BigInteger modulus; //Field offset: 0x10
	private BigInteger publicExponent; //Field offset: 0x18

	public BigInteger Modulus
	{
		 get { } //Length: 5
	}

	public BigInteger PublicExponent
	{
		 get { } //Length: 5
	}

	public RsaPublicKeyStructure(BigInteger modulus, BigInteger publicExponent) { }

	private RsaPublicKeyStructure(Asn1Sequence seq) { }

	public BigInteger get_Modulus() { }

	public BigInteger get_PublicExponent() { }

	public static RsaPublicKeyStructure GetInstance(Asn1TaggedObject obj, bool explicitly) { }

	public static RsaPublicKeyStructure GetInstance(object obj) { }

	public virtual Asn1Object ToAsn1Object() { }

}
