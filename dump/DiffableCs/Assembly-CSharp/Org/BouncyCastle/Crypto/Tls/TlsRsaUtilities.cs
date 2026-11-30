namespace Org.BouncyCastle.Crypto.Tls;

public abstract class TlsRsaUtilities
{

	protected TlsRsaUtilities() { }

	public static Byte[] GenerateEncryptedPreMasterSecret(TlsContext context, RsaKeyParameters rsaServerPublicKey, Stream output) { }

	public static Byte[] SafeDecryptPreMasterSecret(TlsContext context, RsaKeyParameters rsaServerPrivateKey, Byte[] encryptedPreMasterSecret) { }

}
