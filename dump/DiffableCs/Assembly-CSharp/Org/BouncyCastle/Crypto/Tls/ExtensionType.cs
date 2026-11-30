namespace Org.BouncyCastle.Crypto.Tls;

public abstract class ExtensionType
{
	public const int server_name; //Field offset: 0x0
	public const int session_ticket; //Field offset: 0x0
	public const int extended_master_secret; //Field offset: 0x0
	public const int encrypt_then_mac; //Field offset: 0x0
	public const int padding; //Field offset: 0x0
	public const int server_certificate_type; //Field offset: 0x0
	public const int client_certificate_type; //Field offset: 0x0
	public const int signed_certificate_timestamp; //Field offset: 0x0
	public const int status_request_v2; //Field offset: 0x0
	public const int application_layer_protocol_negotiation; //Field offset: 0x0
	public const int heartbeat; //Field offset: 0x0
	public const int use_srtp; //Field offset: 0x0
	public const int signature_algorithms; //Field offset: 0x0
	public const int srp; //Field offset: 0x0
	public const int ec_point_formats; //Field offset: 0x0
	public const int elliptic_curves; //Field offset: 0x0
	public const int supported_groups; //Field offset: 0x0
	public const int cert_type; //Field offset: 0x0
	public const int server_authz; //Field offset: 0x0
	public const int client_authz; //Field offset: 0x0
	public const int user_mapping; //Field offset: 0x0
	public const int status_request; //Field offset: 0x0
	public const int truncated_hmac; //Field offset: 0x0
	public const int trusted_ca_keys; //Field offset: 0x0
	public const int client_certificate_url; //Field offset: 0x0
	public const int max_fragment_length; //Field offset: 0x0
	public static readonly int negotiated_ff_dhe_groups; //Field offset: 0x0
	public const int renegotiation_info; //Field offset: 0x0

	private static ExtensionType() { }

	protected ExtensionType() { }

}
