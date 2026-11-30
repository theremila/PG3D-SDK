namespace Org.BouncyCastle.Utilities.IO.Pem;

public class PemReader
{
	private const string BeginString; //Field offset: 0x0
	private const string EndString; //Field offset: 0x0
	private readonly TextReader reader; //Field offset: 0x10

	public TextReader Reader
	{
		 get { } //Length: 5
	}

	public PemReader(TextReader reader) { }

	public TextReader get_Reader() { }

	private PemObject LoadObject(string type) { }

	public PemObject ReadPemObject() { }

}
