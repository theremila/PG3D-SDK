namespace Org.BouncyCastle.Crypto.Tls;

public abstract class CertChainType
{
	public const byte individual_certs; //Field offset: 0x0
	public const byte pkipath; //Field offset: 0x0

	protected CertChainType() { }

	public static bool IsValid(byte certChainType) { }

}
