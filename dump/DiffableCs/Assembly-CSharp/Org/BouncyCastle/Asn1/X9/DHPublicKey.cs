namespace Org.BouncyCastle.Asn1.X9;

public class DHPublicKey : Asn1Encodable
{
	private readonly DerInteger y; //Field offset: 0x10

	public DerInteger Y
	{
		 get { } //Length: 5
	}

	public DHPublicKey(DerInteger y) { }

	public DerInteger get_Y() { }

	public static DHPublicKey GetInstance(Asn1TaggedObject obj, bool isExplicit) { }

	public static DHPublicKey GetInstance(object obj) { }

	public virtual Asn1Object ToAsn1Object() { }

}
