namespace Org.BouncyCastle.Asn1.Pkcs;

public class SignedData : Asn1Encodable
{
	private readonly DerInteger version; //Field offset: 0x10
	private readonly Asn1Set digestAlgorithms; //Field offset: 0x18
	private readonly ContentInfo contentInfo; //Field offset: 0x20
	private readonly Asn1Set certificates; //Field offset: 0x28
	private readonly Asn1Set crls; //Field offset: 0x30
	private readonly Asn1Set signerInfos; //Field offset: 0x38

	public Asn1Set Certificates
	{
		 get { } //Length: 5
	}

	public ContentInfo ContentInfo
	{
		 get { } //Length: 5
	}

	public Asn1Set Crls
	{
		 get { } //Length: 5
	}

	public Asn1Set DigestAlgorithms
	{
		 get { } //Length: 5
	}

	public Asn1Set SignerInfos
	{
		 get { } //Length: 5
	}

	public DerInteger Version
	{
		 get { } //Length: 5
	}

	public SignedData(DerInteger _version, Asn1Set _digestAlgorithms, ContentInfo _contentInfo, Asn1Set _certificates, Asn1Set _crls, Asn1Set _signerInfos) { }

	private SignedData(Asn1Sequence seq) { }

	public Asn1Set get_Certificates() { }

	public ContentInfo get_ContentInfo() { }

	public Asn1Set get_Crls() { }

	public Asn1Set get_DigestAlgorithms() { }

	public Asn1Set get_SignerInfos() { }

	public DerInteger get_Version() { }

	public static SignedData GetInstance(object obj) { }

	public virtual Asn1Object ToAsn1Object() { }

}
