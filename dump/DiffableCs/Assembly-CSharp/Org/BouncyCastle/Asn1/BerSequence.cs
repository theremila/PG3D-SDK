namespace Org.BouncyCastle.Asn1;

public class BerSequence : DerSequence
{
	public static readonly BerSequence Empty; //Field offset: 0x0

	private static BerSequence() { }

	public BerSequence() { }

	public BerSequence(Asn1Encodable obj) { }

	public BerSequence(Asn1Encodable[] v) { }

	public BerSequence(Asn1EncodableVector v) { }

	internal virtual void Encode(DerOutputStream derOut) { }

	public static BerSequence FromVector(Asn1EncodableVector v) { }

}
