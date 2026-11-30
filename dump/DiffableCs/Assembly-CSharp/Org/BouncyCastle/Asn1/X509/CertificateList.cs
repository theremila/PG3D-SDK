namespace Org.BouncyCastle.Asn1.X509;

public class CertificateList : Asn1Encodable
{
	private readonly TbsCertificateList tbsCertList; //Field offset: 0x10
	private readonly AlgorithmIdentifier sigAlgID; //Field offset: 0x18
	private readonly DerBitString sig; //Field offset: 0x20

	public X509Name Issuer
	{
		 get { } //Length: 27
	}

	public Time NextUpdate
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

	public TbsCertificateList TbsCertList
	{
		 get { } //Length: 5
	}

	public Time ThisUpdate
	{
		 get { } //Length: 27
	}

	public int Version
	{
		 get { } //Length: 122
	}

	private CertificateList(Asn1Sequence seq) { }

	public X509Name get_Issuer() { }

	public Time get_NextUpdate() { }

	public DerBitString get_Signature() { }

	public AlgorithmIdentifier get_SignatureAlgorithm() { }

	public TbsCertificateList get_TbsCertList() { }

	public Time get_ThisUpdate() { }

	public int get_Version() { }

	public static CertificateList GetInstance(Asn1TaggedObject obj, bool explicitly) { }

	public static CertificateList GetInstance(object obj) { }

	public IEnumerable GetRevokedCertificateEnumeration() { }

	public CrlEntry[] GetRevokedCertificates() { }

	public Byte[] GetSignatureOctets() { }

	public virtual Asn1Object ToAsn1Object() { }

}
