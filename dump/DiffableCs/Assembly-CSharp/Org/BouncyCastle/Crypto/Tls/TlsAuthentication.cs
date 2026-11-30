namespace Org.BouncyCastle.Crypto.Tls;

public interface TlsAuthentication
{

	public TlsCredentials GetClientCredentials(TlsContext context, CertificateRequest certificateRequest) { }

	public void NotifyServerCertificate(Certificate serverCertificate) { }

}
