namespace Org.BouncyCastle.Crypto.Tls;

public abstract class KeyExchangeAlgorithm
{
	public const int NULL; //Field offset: 0x0
	public const int SRP_DSS; //Field offset: 0x0
	public const int SRP; //Field offset: 0x0
	public const int ECDH_anon; //Field offset: 0x0
	public const int ECDHE_RSA; //Field offset: 0x0
	public const int ECDH_RSA; //Field offset: 0x0
	public const int ECDHE_ECDSA; //Field offset: 0x0
	public const int ECDH_ECDSA; //Field offset: 0x0
	public const int RSA_PSK; //Field offset: 0x0
	public const int DHE_PSK; //Field offset: 0x0
	public const int PSK; //Field offset: 0x0
	public const int SRP_RSA; //Field offset: 0x0
	public const int DH_anon_EXPORT; //Field offset: 0x0
	public const int DH_RSA_EXPORT; //Field offset: 0x0
	public const int DH_RSA; //Field offset: 0x0
	public const int DH_DSS_EXPORT; //Field offset: 0x0
	public const int DH_DSS; //Field offset: 0x0
	public const int DHE_RSA_EXPORT; //Field offset: 0x0
	public const int DHE_RSA; //Field offset: 0x0
	public const int DHE_DSS_EXPORT; //Field offset: 0x0
	public const int DHE_DSS; //Field offset: 0x0
	public const int RSA_EXPORT; //Field offset: 0x0
	public const int RSA; //Field offset: 0x0
	public const int DH_anon; //Field offset: 0x0
	public const int ECDHE_PSK; //Field offset: 0x0

	protected KeyExchangeAlgorithm() { }

}
