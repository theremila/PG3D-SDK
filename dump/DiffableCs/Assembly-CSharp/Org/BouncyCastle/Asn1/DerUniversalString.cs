namespace Org.BouncyCastle.Asn1;

public class DerUniversalString : DerStringBase
{
	private static readonly Char[] table; //Field offset: 0x0
	private readonly Byte[] str; //Field offset: 0x10

	private static DerUniversalString() { }

	public DerUniversalString(Byte[] str) { }

	protected virtual bool Asn1Equals(Asn1Object asn1Object) { }

	internal virtual void Encode(DerOutputStream derOut) { }

	public static DerUniversalString GetInstance(object obj) { }

	public static DerUniversalString GetInstance(Asn1TaggedObject obj, bool isExplicit) { }

	public Byte[] GetOctets() { }

	public virtual string GetString() { }

}
