namespace Org.BouncyCastle.Asn1;

public class OidTokenizer
{
	private string oid; //Field offset: 0x10
	private int index; //Field offset: 0x18

	public bool HasMoreTokens
	{
		 get { } //Length: 8
	}

	public OidTokenizer(string oid) { }

	public bool get_HasMoreTokens() { }

	public string NextToken() { }

}
