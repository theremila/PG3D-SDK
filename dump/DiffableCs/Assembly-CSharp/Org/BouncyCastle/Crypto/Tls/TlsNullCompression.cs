namespace Org.BouncyCastle.Crypto.Tls;

public class TlsNullCompression : TlsCompression
{

	public TlsNullCompression() { }

	public override Stream Compress(Stream output) { }

	public override Stream Decompress(Stream output) { }

}
