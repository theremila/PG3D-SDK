namespace Org.BouncyCastle.Asn1;

public class BerSet : DerSet
{
	public static readonly BerSet Empty; //Field offset: 0x0

	private static BerSet() { }

	public BerSet() { }

	public BerSet(Asn1Encodable obj) { }

	public BerSet(Asn1EncodableVector v) { }

	internal BerSet(Asn1EncodableVector v, bool needsSorting) { }

	internal virtual void Encode(DerOutputStream derOut) { }

	public static BerSet FromVector(Asn1EncodableVector v) { }

	internal static BerSet FromVector(Asn1EncodableVector v, bool needsSorting) { }

}
