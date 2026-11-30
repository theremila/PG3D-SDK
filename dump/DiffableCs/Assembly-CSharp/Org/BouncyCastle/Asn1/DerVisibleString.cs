namespace Org.BouncyCastle.Asn1;

public class DerVisibleString : DerStringBase
{
	private readonly string str; //Field offset: 0x10

	public DerVisibleString(Byte[] str) { }

	public DerVisibleString(string str) { }

	protected virtual bool Asn1Equals(Asn1Object asn1Object) { }

	protected virtual int Asn1GetHashCode() { }

	internal virtual void Encode(DerOutputStream derOut) { }

	public static DerVisibleString GetInstance(object obj) { }

	public static DerVisibleString GetInstance(Asn1TaggedObject obj, bool explicitly) { }

	public Byte[] GetOctets() { }

	public virtual string GetString() { }

}
