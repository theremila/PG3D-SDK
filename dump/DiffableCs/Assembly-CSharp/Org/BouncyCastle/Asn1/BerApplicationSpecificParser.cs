namespace Org.BouncyCastle.Asn1;

public class BerApplicationSpecificParser : IAsn1ApplicationSpecificParser, IAsn1Convertible
{
	private readonly int tag; //Field offset: 0x10
	private readonly Asn1StreamParser parser; //Field offset: 0x18

	internal BerApplicationSpecificParser(int tag, Asn1StreamParser parser) { }

	public override IAsn1Convertible ReadObject() { }

	public override Asn1Object ToAsn1Object() { }

}
