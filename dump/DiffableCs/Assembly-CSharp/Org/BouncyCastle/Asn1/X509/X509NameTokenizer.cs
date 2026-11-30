namespace Org.BouncyCastle.Asn1.X509;

public class X509NameTokenizer
{
	private string value; //Field offset: 0x10
	private int index; //Field offset: 0x18
	private char separator; //Field offset: 0x1C
	private StringBuilder buffer; //Field offset: 0x20

	public X509NameTokenizer(string oid) { }

	public X509NameTokenizer(string oid, char separator) { }

	public bool HasMoreTokens() { }

	public string NextToken() { }

}
