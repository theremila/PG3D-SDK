namespace Org.BouncyCastle.Crypto.Tls;

public abstract class ContentType
{
	public const byte change_cipher_spec; //Field offset: 0x0
	public const byte alert; //Field offset: 0x0
	public const byte handshake; //Field offset: 0x0
	public const byte application_data; //Field offset: 0x0
	public const byte heartbeat; //Field offset: 0x0

	protected ContentType() { }

}
