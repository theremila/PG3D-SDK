namespace Org.BouncyCastle.Asn1;

public class DerTaggedObject : Asn1TaggedObject
{

	public DerTaggedObject(int tagNo, Asn1Encodable obj) { }

	public DerTaggedObject(bool explicitly, int tagNo, Asn1Encodable obj) { }

	public DerTaggedObject(int tagNo) { }

	internal virtual void Encode(DerOutputStream derOut) { }

}
