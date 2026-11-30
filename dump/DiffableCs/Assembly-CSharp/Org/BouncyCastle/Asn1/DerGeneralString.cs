namespace Org.BouncyCastle.Asn1;

public class DerGeneralString : DerStringBase
{
	private readonly string str; //Field offset: 0x10

	public DerGeneralString(Byte[] str) { }

	public DerGeneralString(string str) { }

	protected virtual bool Asn1Equals(Asn1Object asn1Object) { }

	internal virtual void Encode(DerOutputStream derOut) { }

	public static DerGeneralString GetInstance(object obj) { }

	public static DerGeneralString GetInstance(Asn1TaggedObject obj, bool isExplicit) { }

	public Byte[] GetOctets() { }

	public virtual string GetString() { }

}
