namespace Org.BouncyCastle.Asn1;

public class DerSet : Asn1Set
{
	public static readonly DerSet Empty; //Field offset: 0x0

	private static DerSet() { }

	public DerSet() { }

	public DerSet(Asn1Encodable obj) { }

	public DerSet(Asn1Encodable[] v) { }

	public DerSet(Asn1EncodableVector v) { }

	internal DerSet(Asn1EncodableVector v, bool needsSorting) { }

	internal virtual void Encode(DerOutputStream derOut) { }

	public static DerSet FromVector(Asn1EncodableVector v) { }

	internal static DerSet FromVector(Asn1EncodableVector v, bool needsSorting) { }

}
