namespace Org.BouncyCastle.Asn1;

public class DerOctetString : Asn1OctetString
{

	public DerOctetString(Byte[] str) { }

	public DerOctetString(Asn1Encodable obj) { }

	internal virtual void Encode(DerOutputStream derOut) { }

	internal static void Encode(DerOutputStream derOut, Byte[] bytes, int offset, int length) { }

}
