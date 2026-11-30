namespace Org.BouncyCastle.Crypto.Tls;

public interface TlsCompression
{

	public Stream Compress(Stream output) { }

	public Stream Decompress(Stream output) { }

}
