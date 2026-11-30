namespace Org.BouncyCastle.Asn1;

public class BerBitString : DerBitString
{

	public BerBitString(Byte[] data, int padBits) { }

	public BerBitString(Byte[] data) { }

	public BerBitString(int namedBits) { }

	public BerBitString(Asn1Encodable obj) { }

	internal virtual void Encode(DerOutputStream derOut) { }

}
