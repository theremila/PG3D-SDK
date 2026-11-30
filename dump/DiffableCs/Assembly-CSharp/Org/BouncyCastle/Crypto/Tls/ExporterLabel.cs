namespace Org.BouncyCastle.Crypto.Tls;

public abstract class ExporterLabel
{
	public const string client_finished; //Field offset: 0x0
	public const string server_finished; //Field offset: 0x0
	public const string master_secret; //Field offset: 0x0
	public const string key_expansion; //Field offset: 0x0
	public const string client_EAP_encryption; //Field offset: 0x0
	public const string ttls_keying_material; //Field offset: 0x0
	public const string ttls_challenge; //Field offset: 0x0
	public const string dtls_srtp; //Field offset: 0x0
	public static readonly string extended_master_secret; //Field offset: 0x0

	private static ExporterLabel() { }

	protected ExporterLabel() { }

}
