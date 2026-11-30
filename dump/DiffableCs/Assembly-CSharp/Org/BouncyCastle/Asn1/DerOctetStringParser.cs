namespace Org.BouncyCastle.Asn1;

public class DerOctetStringParser : Asn1OctetStringParser, IAsn1Convertible
{
	private readonly DefiniteLengthInputStream stream; //Field offset: 0x10

	internal DerOctetStringParser(DefiniteLengthInputStream stream) { }

	public override Stream GetOctetStream() { }

	public override Asn1Object ToAsn1Object() { }

}
