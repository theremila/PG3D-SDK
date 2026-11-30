namespace Org.BouncyCastle.Asn1;

public class BerTaggedObjectParser : Asn1TaggedObjectParser, IAsn1Convertible
{
	private bool _constructed; //Field offset: 0x10
	private int _tagNumber; //Field offset: 0x14
	private Asn1StreamParser _parser; //Field offset: 0x18

	public bool IsConstructed
	{
		 get { } //Length: 5
	}

	public override int TagNo
	{
		 get { } //Length: 4
	}

	[Obsolete]
	internal BerTaggedObjectParser(int baseTag, int tagNumber, Stream contentStream) { }

	internal BerTaggedObjectParser(bool constructed, int tagNumber, Asn1StreamParser parser) { }

	public bool get_IsConstructed() { }

	public override int get_TagNo() { }

	public override IAsn1Convertible GetObjectParser(int tag, bool isExplicit) { }

	public override Asn1Object ToAsn1Object() { }

}
