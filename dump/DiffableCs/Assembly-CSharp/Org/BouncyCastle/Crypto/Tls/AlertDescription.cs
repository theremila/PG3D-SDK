namespace Org.BouncyCastle.Crypto.Tls;

public abstract class AlertDescription
{
	public const byte close_notify; //Field offset: 0x0
	public const byte bad_certificate_hash_value; //Field offset: 0x0
	public const byte bad_certificate_status_response; //Field offset: 0x0
	public const byte unrecognized_name; //Field offset: 0x0
	public const byte certificate_unobtainable; //Field offset: 0x0
	public const byte unsupported_extension; //Field offset: 0x0
	public const byte no_renegotiation; //Field offset: 0x0
	public const byte user_canceled; //Field offset: 0x0
	public const byte internal_error; //Field offset: 0x0
	public const byte insufficient_security; //Field offset: 0x0
	public const byte protocol_version; //Field offset: 0x0
	public const byte export_restriction; //Field offset: 0x0
	public const byte decrypt_error; //Field offset: 0x0
	public const byte decode_error; //Field offset: 0x0
	public const byte unknown_psk_identity; //Field offset: 0x0
	public const byte access_denied; //Field offset: 0x0
	public const byte illegal_parameter; //Field offset: 0x0
	public const byte certificate_unknown; //Field offset: 0x0
	public const byte certificate_expired; //Field offset: 0x0
	public const byte certificate_revoked; //Field offset: 0x0
	public const byte unsupported_certificate; //Field offset: 0x0
	public const byte bad_certificate; //Field offset: 0x0
	public const byte no_certificate; //Field offset: 0x0
	public const byte handshake_failure; //Field offset: 0x0
	public const byte decompression_failure; //Field offset: 0x0
	public const byte record_overflow; //Field offset: 0x0
	public const byte decryption_failed; //Field offset: 0x0
	public const byte bad_record_mac; //Field offset: 0x0
	public const byte unexpected_message; //Field offset: 0x0
	public const byte unknown_ca; //Field offset: 0x0
	public const byte inappropriate_fallback; //Field offset: 0x0

	protected AlertDescription() { }

	public static string GetName(byte alertDescription) { }

	public static string GetText(byte alertDescription) { }

}
