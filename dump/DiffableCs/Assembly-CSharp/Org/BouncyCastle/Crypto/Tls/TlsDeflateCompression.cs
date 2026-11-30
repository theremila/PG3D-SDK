namespace Org.BouncyCastle.Crypto.Tls;

public class TlsDeflateCompression : TlsCompression
{
	internal class DeflateOutputStream : ZOutputStream
	{

		public DeflateOutputStream(Stream output, ZStream z, bool compress) { }

		public virtual void Flush() { }

	}

	public const int LEVEL_NONE; //Field offset: 0x0
	public const int LEVEL_FASTEST; //Field offset: 0x0
	public const int LEVEL_SMALLEST; //Field offset: 0x0
	public const int LEVEL_DEFAULT; //Field offset: 0x0
	protected readonly ZStream zIn; //Field offset: 0x10
	protected readonly ZStream zOut; //Field offset: 0x18

	public TlsDeflateCompression() { }

	public TlsDeflateCompression(int level) { }

	public override Stream Compress(Stream output) { }

	public override Stream Decompress(Stream output) { }

}
