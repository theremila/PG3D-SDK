namespace Org.BouncyCastle.Asn1;

public class DerBmpString : DerStringBase
{
	private readonly string str; //Field offset: 0x10

	public DerBmpString(Byte[] str) { }

	public DerBmpString(string str) { }

	protected virtual bool Asn1Equals(Asn1Object asn1Object) { }

	internal virtual void Encode(DerOutputStream derOut) { }

	public static DerBmpString GetInstance(object obj) { }

	public static DerBmpString GetInstance(Asn1TaggedObject obj, bool isExplicit) { }

	public virtual string GetString() { }

}
