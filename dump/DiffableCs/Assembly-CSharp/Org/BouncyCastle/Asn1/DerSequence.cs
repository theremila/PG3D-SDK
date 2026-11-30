namespace Org.BouncyCastle.Asn1;

public class DerSequence : Asn1Sequence
{
	public static readonly DerSequence Empty; //Field offset: 0x0

	private static DerSequence() { }

	public DerSequence() { }

	public DerSequence(Asn1Encodable obj) { }

	public DerSequence(Asn1Encodable[] v) { }

	public DerSequence(Asn1EncodableVector v) { }

	internal virtual void Encode(DerOutputStream derOut) { }

	public static DerSequence FromVector(Asn1EncodableVector v) { }

}
