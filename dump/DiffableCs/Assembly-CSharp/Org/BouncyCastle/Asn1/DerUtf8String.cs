namespace Org.BouncyCastle.Asn1;

public class DerUtf8String : DerStringBase
{
	private readonly string str; //Field offset: 0x10

	public DerUtf8String(Byte[] str) { }

	public DerUtf8String(string str) { }

	protected virtual bool Asn1Equals(Asn1Object asn1Object) { }

	internal virtual void Encode(DerOutputStream derOut) { }

	public static DerUtf8String GetInstance(object obj) { }

	public static DerUtf8String GetInstance(Asn1TaggedObject obj, bool isExplicit) { }

	public virtual string GetString() { }

}
