namespace Org.BouncyCastle.Asn1;

public class DerNumericString : DerStringBase
{
	private readonly string str; //Field offset: 0x10

	public DerNumericString(Byte[] str) { }

	public DerNumericString(string str) { }

	public DerNumericString(string str, bool validate) { }

	protected virtual bool Asn1Equals(Asn1Object asn1Object) { }

	internal virtual void Encode(DerOutputStream derOut) { }

	public static DerNumericString GetInstance(object obj) { }

	public static DerNumericString GetInstance(Asn1TaggedObject obj, bool isExplicit) { }

	public Byte[] GetOctets() { }

	public virtual string GetString() { }

	public static bool IsNumericString(string str) { }

}
