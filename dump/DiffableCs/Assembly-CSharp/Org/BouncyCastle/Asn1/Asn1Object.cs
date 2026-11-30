namespace Org.BouncyCastle.Asn1;

public abstract class Asn1Object : Asn1Encodable
{

	protected Asn1Object() { }

	protected abstract bool Asn1Equals(Asn1Object asn1Object) { }

	protected abstract int Asn1GetHashCode() { }

	internal bool CallAsn1Equals(Asn1Object obj) { }

	internal int CallAsn1GetHashCode() { }

	internal abstract void Encode(DerOutputStream derOut) { }

	public static Asn1Object FromByteArray(Byte[] data) { }

	public static Asn1Object FromStream(Stream inStr) { }

	public virtual Asn1Object ToAsn1Object() { }

}
