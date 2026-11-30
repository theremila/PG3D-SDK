namespace Org.BouncyCastle.Crypto.Tls;

public class LegacyTlsAuthentication : TlsAuthentication
{
	protected ICertificateVerifyer verifyer; //Field offset: 0x10
	protected IClientCredentialsProvider credProvider; //Field offset: 0x18
	protected Uri TargetUri; //Field offset: 0x20

	public LegacyTlsAuthentication(Uri targetUri, ICertificateVerifyer verifyer, IClientCredentialsProvider prov) { }

	public override TlsCredentials GetClientCredentials(TlsContext context, CertificateRequest certificateRequest) { }

	public override void NotifyServerCertificate(Certificate serverCertificate) { }

}
