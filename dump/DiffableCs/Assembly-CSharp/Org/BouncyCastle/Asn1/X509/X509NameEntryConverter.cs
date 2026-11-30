namespace Org.BouncyCastle.Asn1.X509;

public abstract class X509NameEntryConverter
{

	protected X509NameEntryConverter() { }

	protected bool CanBePrintable(string str) { }

	protected Asn1Object ConvertHexEncoded(string hexString, int offset) { }

	public abstract Asn1Object GetConvertedValue(DerObjectIdentifier oid, string value) { }

}
