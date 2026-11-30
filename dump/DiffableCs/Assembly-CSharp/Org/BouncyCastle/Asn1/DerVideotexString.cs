namespace Org.BouncyCastle.Asn1;

public class DerVideotexString : DerStringBase
{
	private readonly Byte[] mString; //Field offset: 0x10

	public DerVideotexString(Byte[] encoding) { }

	protected virtual bool Asn1Equals(Asn1Object asn1Object) { }

	protected virtual int Asn1GetHashCode() { }

	internal virtual void Encode(DerOutputStream derOut) { }

	public static DerVideotexString GetInstance(object obj) { }

	public static DerVideotexString GetInstance(Asn1TaggedObject obj, bool isExplicit) { }

	public Byte[] GetOctets() { }

	public virtual string GetString() { }

}
