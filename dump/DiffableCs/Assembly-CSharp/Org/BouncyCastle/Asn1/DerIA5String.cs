namespace Org.BouncyCastle.Asn1;

public class DerIA5String : DerStringBase
{
	private readonly string str; //Field offset: 0x10

	public DerIA5String(Byte[] str) { }

	public DerIA5String(string str) { }

	public DerIA5String(string str, bool validate) { }

	protected virtual bool Asn1Equals(Asn1Object asn1Object) { }

	protected virtual int Asn1GetHashCode() { }

	internal virtual void Encode(DerOutputStream derOut) { }

	public static DerIA5String GetInstance(object obj) { }

	public static DerIA5String GetInstance(Asn1TaggedObject obj, bool isExplicit) { }

	public Byte[] GetOctets() { }

	public virtual string GetString() { }

	public static bool IsIA5String(string str) { }

}
