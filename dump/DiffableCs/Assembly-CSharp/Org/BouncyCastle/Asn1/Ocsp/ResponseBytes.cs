namespace Org.BouncyCastle.Asn1.Ocsp;

public class ResponseBytes : Asn1Encodable
{
	private readonly DerObjectIdentifier responseType; //Field offset: 0x10
	private readonly Asn1OctetString response; //Field offset: 0x18

	public Asn1OctetString Response
	{
		 get { } //Length: 5
	}

	public DerObjectIdentifier ResponseType
	{
		 get { } //Length: 5
	}

	public ResponseBytes(DerObjectIdentifier responseType, Asn1OctetString response) { }

	private ResponseBytes(Asn1Sequence seq) { }

	public Asn1OctetString get_Response() { }

	public DerObjectIdentifier get_ResponseType() { }

	public static ResponseBytes GetInstance(Asn1TaggedObject obj, bool explicitly) { }

	public static ResponseBytes GetInstance(object obj) { }

	public virtual Asn1Object ToAsn1Object() { }

}
