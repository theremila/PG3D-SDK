namespace Org.BouncyCastle.Asn1.X509;

public class X509Extension
{
	internal bool critical; //Field offset: 0x10
	internal Asn1OctetString value; //Field offset: 0x18

	public bool IsCritical
	{
		 get { } //Length: 5
	}

	public Asn1OctetString Value
	{
		 get { } //Length: 5
	}

	public X509Extension(DerBoolean critical, Asn1OctetString value) { }

	public X509Extension(bool critical, Asn1OctetString value) { }

	public static Asn1Object ConvertValueToObject(X509Extension ext) { }

	public virtual bool Equals(object obj) { }

	public bool get_IsCritical() { }

	public Asn1OctetString get_Value() { }

	public virtual int GetHashCode() { }

	public Asn1Encodable GetParsedValue() { }

}
