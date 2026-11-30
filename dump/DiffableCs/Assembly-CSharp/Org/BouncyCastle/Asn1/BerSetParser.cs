namespace Org.BouncyCastle.Asn1;

public class BerSetParser : Asn1SetParser, IAsn1Convertible
{
	private readonly Asn1StreamParser _parser; //Field offset: 0x10

	internal BerSetParser(Asn1StreamParser parser) { }

	public override IAsn1Convertible ReadObject() { }

	public override Asn1Object ToAsn1Object() { }

}
