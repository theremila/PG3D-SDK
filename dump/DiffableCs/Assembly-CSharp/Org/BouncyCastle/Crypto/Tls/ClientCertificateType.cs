namespace Org.BouncyCastle.Crypto.Tls;

public abstract class ClientCertificateType
{
	public const byte rsa_sign; //Field offset: 0x0
	public const byte dss_sign; //Field offset: 0x0
	public const byte rsa_fixed_dh; //Field offset: 0x0
	public const byte dss_fixed_dh; //Field offset: 0x0
	public const byte rsa_ephemeral_dh_RESERVED; //Field offset: 0x0
	public const byte dss_ephemeral_dh_RESERVED; //Field offset: 0x0
	public const byte fortezza_dms_RESERVED; //Field offset: 0x0
	public const byte ecdsa_sign; //Field offset: 0x0
	public const byte rsa_fixed_ecdh; //Field offset: 0x0
	public const byte ecdsa_fixed_ecdh; //Field offset: 0x0

	protected ClientCertificateType() { }

}
