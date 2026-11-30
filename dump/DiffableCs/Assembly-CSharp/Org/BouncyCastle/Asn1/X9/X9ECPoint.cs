namespace Org.BouncyCastle.Asn1.X9;

public class X9ECPoint : Asn1Encodable
{
	private readonly Asn1OctetString encoding; //Field offset: 0x10
	private ECCurve c; //Field offset: 0x18
	private ECPoint p; //Field offset: 0x20

	public bool IsPointCompressed
	{
		 get { } //Length: 93
	}

	public ECPoint Point
	{
		 get { } //Length: 147
	}

	public X9ECPoint(ECPoint p) { }

	public X9ECPoint(ECPoint p, bool compressed) { }

	public X9ECPoint(ECCurve c, Byte[] encoding) { }

	public X9ECPoint(ECCurve c, Asn1OctetString s) { }

	public bool get_IsPointCompressed() { }

	public ECPoint get_Point() { }

	public Byte[] GetPointEncoding() { }

	public virtual Asn1Object ToAsn1Object() { }

}
