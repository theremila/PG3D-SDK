namespace Org.BouncyCastle.Crypto.Tls;

public abstract class HandshakeType
{
	public const byte hello_request; //Field offset: 0x0
	public const byte client_hello; //Field offset: 0x0
	public const byte server_hello; //Field offset: 0x0
	public const byte certificate; //Field offset: 0x0
	public const byte server_key_exchange; //Field offset: 0x0
	public const byte certificate_request; //Field offset: 0x0
	public const byte server_hello_done; //Field offset: 0x0
	public const byte certificate_verify; //Field offset: 0x0
	public const byte client_key_exchange; //Field offset: 0x0
	public const byte finished; //Field offset: 0x0
	public const byte certificate_url; //Field offset: 0x0
	public const byte certificate_status; //Field offset: 0x0
	public const byte hello_verify_request; //Field offset: 0x0
	public const byte supplemental_data; //Field offset: 0x0
	public const byte session_ticket; //Field offset: 0x0

	protected HandshakeType() { }

}
