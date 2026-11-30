namespace Org.BouncyCastle.Asn1;

public class BerOctetStringParser : Asn1OctetStringParser, IAsn1Convertible
{
	private readonly Asn1StreamParser _parser; //Field offset: 0x10

	internal BerOctetStringParser(Asn1StreamParser parser) { }

	public override Stream GetOctetStream() { }

	public override Asn1Object ToAsn1Object() { }

}
