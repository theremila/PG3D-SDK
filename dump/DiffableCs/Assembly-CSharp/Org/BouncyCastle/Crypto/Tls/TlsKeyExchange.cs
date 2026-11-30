namespace Org.BouncyCastle.Crypto.Tls;

public interface TlsKeyExchange
{

	public bool RequiresServerKeyExchange
	{
		 get { } //Length: 0
	}

	public void GenerateClientKeyExchange(Stream output) { }

	public Byte[] GeneratePremasterSecret() { }

	public Byte[] GenerateServerKeyExchange() { }

	public bool get_RequiresServerKeyExchange() { }

	public void Init(TlsContext context) { }

	public void ProcessClientCertificate(Certificate clientCertificate) { }

	public void ProcessClientCredentials(TlsCredentials clientCredentials) { }

	public void ProcessClientKeyExchange(Stream input) { }

	public void ProcessServerCertificate(Certificate serverCertificate) { }

	public void ProcessServerCredentials(TlsCredentials serverCredentials) { }

	public void ProcessServerKeyExchange(Stream input) { }

	public void SkipClientCredentials() { }

	public void SkipServerCredentials() { }

	public void SkipServerKeyExchange() { }

	public void ValidateCertificateRequest(CertificateRequest certificateRequest) { }

}
