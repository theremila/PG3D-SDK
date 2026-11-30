namespace Org.BouncyCastle.Crypto.Tls;

public interface IClientCredentialsProvider
{

	public TlsCredentials GetClientCredentials(TlsContext context, CertificateRequest certificateRequest) { }

}
