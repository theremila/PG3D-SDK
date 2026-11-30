namespace Org.BouncyCastle.Crypto.Tls;

public interface TlsCipherFactory
{

	public TlsCipher CreateCipher(TlsContext context, int encryptionAlgorithm, int macAlgorithm) { }

}
