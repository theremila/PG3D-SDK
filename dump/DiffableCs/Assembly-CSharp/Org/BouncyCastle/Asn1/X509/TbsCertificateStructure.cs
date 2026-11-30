namespace Org.BouncyCastle.Asn1.X509;

public class TbsCertificateStructure : Asn1Encodable
{
	internal Asn1Sequence seq; //Field offset: 0x10
	internal DerInteger version; //Field offset: 0x18
	internal DerInteger serialNumber; //Field offset: 0x20
	internal AlgorithmIdentifier signature; //Field offset: 0x28
	internal X509Name issuer; //Field offset: 0x30
	internal Time startDate; //Field offset: 0x38
	internal Time endDate; //Field offset: 0x40
	internal X509Name subject; //Field offset: 0x48
	internal SubjectPublicKeyInfo subjectPublicKeyInfo; //Field offset: 0x50
	internal DerBitString issuerUniqueID; //Field offset: 0x58
	internal DerBitString subjectUniqueID; //Field offset: 0x60
	internal X509Extensions extensions; //Field offset: 0x68

	public Time EndDate
	{
		 get { } //Length: 5
	}

	public X509Extensions Extensions
	{
		 get { } //Length: 5
	}

	public X509Name Issuer
	{
		 get { } //Length: 5
	}

	public DerBitString IssuerUniqueID
	{
		 get { } //Length: 5
	}

	public DerInteger SerialNumber
	{
		 get { } //Length: 5
	}

	public AlgorithmIdentifier Signature
	{
		 get { } //Length: 5
	}

	public Time StartDate
	{
		 get { } //Length: 5
	}

	public X509Name Subject
	{
		 get { } //Length: 5
	}

	public SubjectPublicKeyInfo SubjectPublicKeyInfo
	{
		 get { } //Length: 5
	}

	public DerBitString SubjectUniqueID
	{
		 get { } //Length: 5
	}

	public int Version
	{
		 get { } //Length: 113
	}

	public DerInteger VersionNumber
	{
		 get { } //Length: 5
	}

	internal TbsCertificateStructure(Asn1Sequence seq) { }

	public Time get_EndDate() { }

	public X509Extensions get_Extensions() { }

	public X509Name get_Issuer() { }

	public DerBitString get_IssuerUniqueID() { }

	public DerInteger get_SerialNumber() { }

	public AlgorithmIdentifier get_Signature() { }

	public Time get_StartDate() { }

	public X509Name get_Subject() { }

	public SubjectPublicKeyInfo get_SubjectPublicKeyInfo() { }

	public DerBitString get_SubjectUniqueID() { }

	public int get_Version() { }

	public DerInteger get_VersionNumber() { }

	public static TbsCertificateStructure GetInstance(Asn1TaggedObject obj, bool explicitly) { }

	public static TbsCertificateStructure GetInstance(object obj) { }

	public virtual Asn1Object ToAsn1Object() { }

}
