namespace Org.BouncyCastle.Asn1;

public class DerPrintableString : DerStringBase
{
	private readonly string str; //Field offset: 0x10

	public DerPrintableString(Byte[] str) { }

	public DerPrintableString(string str) { }

	public DerPrintableString(string str, bool validate) { }

	protected virtual bool Asn1Equals(Asn1Object asn1Object) { }

	internal virtual void Encode(DerOutputStream derOut) { }

	public static DerPrintableString GetInstance(object obj) { }

	public static DerPrintableString GetInstance(Asn1TaggedObject obj, bool isExplicit) { }

	public Byte[] GetOctets() { }

	public virtual string GetString() { }

	public static bool IsPrintableString(string str) { }

}
