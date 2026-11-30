namespace Org.BouncyCastle.Asn1;

public class DerExternalParser : Asn1Encodable
{
	private readonly Asn1StreamParser _parser; //Field offset: 0x10

	public DerExternalParser(Asn1StreamParser parser) { }

	public IAsn1Convertible ReadObject() { }

	public virtual Asn1Object ToAsn1Object() { }

}
