namespace Org.BouncyCastle.Crypto.Tls;

public interface TlsServer : TlsPeer
{

	public CertificateRequest GetCertificateRequest() { }

	public CertificateStatus GetCertificateStatus() { }

	public TlsCredentials GetCredentials() { }

	public TlsKeyExchange GetKeyExchange() { }

	public NewSessionTicket GetNewSessionTicket() { }

	public int GetSelectedCipherSuite() { }

	public byte GetSelectedCompressionMethod() { }

	public IDictionary GetServerExtensions() { }

	public IList GetServerSupplementalData() { }

	public ProtocolVersion GetServerVersion() { }

	public void Init(TlsServerContext context) { }

	public void NotifyClientCertificate(Certificate clientCertificate) { }

	public void NotifyClientVersion(ProtocolVersion clientVersion) { }

	public void NotifyFallback(bool isFallback) { }

	public void NotifyOfferedCipherSuites(Int32[] offeredCipherSuites) { }

	public void NotifyOfferedCompressionMethods(Byte[] offeredCompressionMethods) { }

	public void ProcessClientExtensions(IDictionary clientExtensions) { }

	public void ProcessClientSupplementalData(IList clientSupplementalData) { }

}
