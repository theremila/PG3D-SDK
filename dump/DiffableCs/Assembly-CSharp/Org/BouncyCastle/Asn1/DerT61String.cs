namespace Org.BouncyCastle.Asn1;

public class DerT61String : DerStringBase
{
	private readonly string str; //Field offset: 0x10

	public DerT61String(Byte[] str) { }

	public DerT61String(string str) { }

	protected virtual bool Asn1Equals(Asn1Object asn1Object) { }

	internal virtual void Encode(DerOutputStream derOut) { }

	public static DerT61String GetInstance(object obj) { }

	public static DerT61String GetInstance(Asn1TaggedObject obj, bool isExplicit) { }

	public Byte[] GetOctets() { }

	public virtual string GetString() { }

}
