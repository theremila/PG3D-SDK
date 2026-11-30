namespace Org.BouncyCastle.Asn1;

public interface Asn1TaggedObjectParser : IAsn1Convertible
{

	public int TagNo
	{
		 get { } //Length: 0
	}

	public int get_TagNo() { }

	public IAsn1Convertible GetObjectParser(int tag, bool isExplicit) { }

}
