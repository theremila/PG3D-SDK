namespace Org.BouncyCastle.Crypto.Tls;

public abstract class ECPointFormat
{
	public const byte uncompressed; //Field offset: 0x0
	public const byte ansiX962_compressed_prime; //Field offset: 0x0
	public const byte ansiX962_compressed_char2; //Field offset: 0x0

	protected ECPointFormat() { }

}
