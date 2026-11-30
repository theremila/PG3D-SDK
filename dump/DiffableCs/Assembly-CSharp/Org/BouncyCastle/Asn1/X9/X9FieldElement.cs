namespace Org.BouncyCastle.Asn1.X9;

public class X9FieldElement : Asn1Encodable
{
	private ECFieldElement f; //Field offset: 0x10

	public ECFieldElement Value
	{
		 get { } //Length: 5
	}

	public X9FieldElement(ECFieldElement f) { }

	public X9FieldElement(BigInteger p, Asn1OctetString s) { }

	public X9FieldElement(int m, int k1, int k2, int k3, Asn1OctetString s) { }

	public ECFieldElement get_Value() { }

	public virtual Asn1Object ToAsn1Object() { }

}
