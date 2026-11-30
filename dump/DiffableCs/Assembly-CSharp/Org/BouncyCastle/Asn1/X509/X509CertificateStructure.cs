namespace Org.BouncyCastle.Asn1.X509;

public class X509CertificateStructure : Asn1Encodable
{
	private readonly TbsCertificateStructure tbsCert; //Field offset: 0x10
	private readonly AlgorithmIdentifier sigAlgID; //Field offset: 0x18
	private readonly DerBitString sig; //Field offset: 0x20

	public Time EndDate
	{
		 get { } //Length: 27
	}

	public X509Name Issuer
	{
		 get { } //Length: 27
	}

	public DerInteger SerialNumber
	{
		 get { } //Length: 27
	}

	public DerBitString Signature
	{
		 get { } //Length: 5
	}

	public AlgorithmIdentifier SignatureAlgorithm
	{
		 get { } //Length: 5
	}

	public Time StartDate
	{
		 get { } //Length: 27
	}

	public X509Name Subject
	{
		 get { } //Length: 27
	}

	public SubjectPublicKeyInfo SubjectPublicKeyInfo
	{
		 get { } //Length: 27
	}

	public TbsCertificateStructure TbsCertificate
	{
		 get { } //Length: 5
	}

	public int Version
	{
		 get { } //Length: 122
	}

	public X509CertificateStructure(TbsCertificateStructure tbsCert, AlgorithmIdentifier sigAlgID, DerBitString sig) { }

	private X509CertificateStructure(Asn1Sequence seq) { }

	public Time get_EndDate() { }

	public X509Name get_Issuer() { }

	public DerInteger get_SerialNumber() { }

	public DerBitString get_Signature() { }

	public AlgorithmIdentifier get_SignatureAlgorithm() { }

	public Time get_StartDate() { }

	public X509Name get_Subject() { }

	public SubjectPublicKeyInfo get_SubjectPublicKeyInfo() { }

	public TbsCertificateStructure get_TbsCertificate() { }

	public int get_Version() { }

	public static X509CertificateStructure GetInstance(Asn1TaggedObject obj, bool explicitly) { }

	public static X509CertificateStructure GetInstance(object obj) { }

	public Byte[] GetSignatureOctets() { }

	public virtual Asn1Object ToAsn1Object() { }

}
