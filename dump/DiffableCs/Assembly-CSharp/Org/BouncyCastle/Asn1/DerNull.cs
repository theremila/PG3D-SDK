namespace Org.BouncyCastle.Asn1;

public class DerNull : Asn1Null
{
	public static readonly DerNull Instance; //Field offset: 0x0
	private Byte[] zeroBytes; //Field offset: 0x10

	private static DerNull() { }

	[Obsolete("Use static Instance object")]
	public DerNull() { }

	protected private DerNull(int dummy) { }

	protected virtual bool Asn1Equals(Asn1Object asn1Object) { }

	protected virtual int Asn1GetHashCode() { }

	internal virtual void Encode(DerOutputStream derOut) { }

}
