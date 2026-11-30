namespace Org.BouncyCastle.Asn1.X509;

public class DigestInfo : Asn1Encodable
{
	private readonly Byte[] digest; //Field offset: 0x10
	private readonly AlgorithmIdentifier algID; //Field offset: 0x18

	public AlgorithmIdentifier AlgorithmID
	{
		 get { } //Length: 5
	}

	public DigestInfo(AlgorithmIdentifier algID, Byte[] digest) { }

	private DigestInfo(Asn1Sequence seq) { }

	public AlgorithmIdentifier get_AlgorithmID() { }

	public Byte[] GetDigest() { }

	public static DigestInfo GetInstance(Asn1TaggedObject obj, bool explicitly) { }

	public static DigestInfo GetInstance(object obj) { }

	public virtual Asn1Object ToAsn1Object() { }

}
