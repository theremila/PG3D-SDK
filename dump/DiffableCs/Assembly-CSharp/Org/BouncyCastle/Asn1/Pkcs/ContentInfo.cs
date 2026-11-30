namespace Org.BouncyCastle.Asn1.Pkcs;

public class ContentInfo : Asn1Encodable
{
	private readonly DerObjectIdentifier contentType; //Field offset: 0x10
	private readonly Asn1Encodable content; //Field offset: 0x18

	public Asn1Encodable Content
	{
		 get { } //Length: 5
	}

	public DerObjectIdentifier ContentType
	{
		 get { } //Length: 5
	}

	private ContentInfo(Asn1Sequence seq) { }

	public ContentInfo(DerObjectIdentifier contentType, Asn1Encodable content) { }

	public Asn1Encodable get_Content() { }

	public DerObjectIdentifier get_ContentType() { }

	public static ContentInfo GetInstance(object obj) { }

	public virtual Asn1Object ToAsn1Object() { }

}
