namespace Org.BouncyCastle.Asn1.Ocsp;

public class OcspResponse : Asn1Encodable
{
	private readonly OcspResponseStatus responseStatus; //Field offset: 0x10
	private readonly ResponseBytes responseBytes; //Field offset: 0x18

	public ResponseBytes ResponseBytes
	{
		 get { } //Length: 5
	}

	public OcspResponseStatus ResponseStatus
	{
		 get { } //Length: 5
	}

	public OcspResponse(OcspResponseStatus responseStatus, ResponseBytes responseBytes) { }

	private OcspResponse(Asn1Sequence seq) { }

	public ResponseBytes get_ResponseBytes() { }

	public OcspResponseStatus get_ResponseStatus() { }

	public static OcspResponse GetInstance(Asn1TaggedObject obj, bool explicitly) { }

	public static OcspResponse GetInstance(object obj) { }

	public virtual Asn1Object ToAsn1Object() { }

}
