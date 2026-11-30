namespace Org.BouncyCastle.Asn1.X509;

public class SubjectPublicKeyInfo : Asn1Encodable
{
	private readonly AlgorithmIdentifier algID; //Field offset: 0x10
	private readonly DerBitString keyData; //Field offset: 0x18

	public AlgorithmIdentifier AlgorithmID
	{
		 get { } //Length: 5
	}

	public DerBitString PublicKeyData
	{
		 get { } //Length: 5
	}

	public SubjectPublicKeyInfo(AlgorithmIdentifier algID, Asn1Encodable publicKey) { }

	public SubjectPublicKeyInfo(AlgorithmIdentifier algID, Byte[] publicKey) { }

	private SubjectPublicKeyInfo(Asn1Sequence seq) { }

	public AlgorithmIdentifier get_AlgorithmID() { }

	public DerBitString get_PublicKeyData() { }

	public static SubjectPublicKeyInfo GetInstance(Asn1TaggedObject obj, bool explicitly) { }

	public static SubjectPublicKeyInfo GetInstance(object obj) { }

	public Asn1Object GetPublicKey() { }

	public virtual Asn1Object ToAsn1Object() { }

}
