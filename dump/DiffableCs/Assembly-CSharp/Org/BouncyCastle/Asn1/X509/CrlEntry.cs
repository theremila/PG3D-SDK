namespace Org.BouncyCastle.Asn1.X509;

public class CrlEntry : Asn1Encodable
{
	internal Asn1Sequence seq; //Field offset: 0x10
	internal DerInteger userCertificate; //Field offset: 0x18
	internal Time revocationDate; //Field offset: 0x20
	internal X509Extensions crlEntryExtensions; //Field offset: 0x28

	public X509Extensions Extensions
	{
		 get { } //Length: 185
	}

	public Time RevocationDate
	{
		 get { } //Length: 5
	}

	public DerInteger UserCertificate
	{
		 get { } //Length: 5
	}

	public CrlEntry(Asn1Sequence seq) { }

	public X509Extensions get_Extensions() { }

	public Time get_RevocationDate() { }

	public DerInteger get_UserCertificate() { }

	public virtual Asn1Object ToAsn1Object() { }

}
