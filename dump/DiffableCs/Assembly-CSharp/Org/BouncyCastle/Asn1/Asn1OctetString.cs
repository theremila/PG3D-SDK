namespace Org.BouncyCastle.Asn1;

public abstract class Asn1OctetString : Asn1Object, Asn1OctetStringParser, IAsn1Convertible
{
	internal Byte[] str; //Field offset: 0x10

	public Asn1OctetStringParser Parser
	{
		 get { } //Length: 4
	}

	internal Asn1OctetString(Byte[] str) { }

	internal Asn1OctetString(Asn1Encodable obj) { }

	protected virtual bool Asn1Equals(Asn1Object asn1Object) { }

	protected virtual int Asn1GetHashCode() { }

	public Asn1OctetStringParser get_Parser() { }

	public static Asn1OctetString GetInstance(Asn1TaggedObject obj, bool isExplicit) { }

	public static Asn1OctetString GetInstance(object obj) { }

	public override Byte[] GetOctets() { }

	public override Stream GetOctetStream() { }

	public virtual string ToString() { }

}
