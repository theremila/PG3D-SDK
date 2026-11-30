namespace Org.BouncyCastle.Asn1;

public abstract class Asn1Encodable : IAsn1Convertible
{
	public const string Der; //Field offset: 0x0
	public const string Ber; //Field offset: 0x0

	protected Asn1Encodable() { }

	public virtual bool Equals(object obj) { }

	public Byte[] GetDerEncoded() { }

	public Byte[] GetEncoded() { }

	public Byte[] GetEncoded(string encoding) { }

	public virtual int GetHashCode() { }

	public abstract Asn1Object ToAsn1Object() { }

}
