namespace Org.BouncyCastle.Crypto.Tls;

public interface TlsEncryptionCredentials : TlsCredentials
{

	public Byte[] DecryptPreMasterSecret(Byte[] encryptedPreMasterSecret) { }

}
