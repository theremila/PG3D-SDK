namespace Org.BouncyCastle.Crypto.Tls;

public class AbstractTlsCipherFactory : TlsCipherFactory
{

	public AbstractTlsCipherFactory() { }

	public override TlsCipher CreateCipher(TlsContext context, int encryptionAlgorithm, int macAlgorithm) { }

}
