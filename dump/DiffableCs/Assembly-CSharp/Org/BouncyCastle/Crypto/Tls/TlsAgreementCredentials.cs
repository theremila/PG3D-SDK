namespace Org.BouncyCastle.Crypto.Tls;

public interface TlsAgreementCredentials : TlsCredentials
{

	public Byte[] GenerateAgreement(AsymmetricKeyParameter peerPublicKey) { }

}
