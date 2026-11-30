namespace Org.BouncyCastle.Crypto.Tls;

public interface TlsClient : TlsPeer
{

	public ProtocolVersion ClientHelloRecordLayerVersion
	{
		 get { } //Length: 0
	}

	public ProtocolVersion ClientVersion
	{
		 get { } //Length: 0
	}

	public List<String> HostNames
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool IsFallback
	{
		 get { } //Length: 0
	}

	public ProtocolVersion get_ClientHelloRecordLayerVersion() { }

	public ProtocolVersion get_ClientVersion() { }

	public List<String> get_HostNames() { }

	public bool get_IsFallback() { }

	public TlsAuthentication GetAuthentication() { }

	public Int32[] GetCipherSuites() { }

	public IDictionary GetClientExtensions() { }

	public IList GetClientSupplementalData() { }

	public Byte[] GetCompressionMethods() { }

	public TlsKeyExchange GetKeyExchange() { }

	public TlsSession GetSessionToResume() { }

	public void Init(TlsClientContext context) { }

	public void NotifyNewSessionTicket(NewSessionTicket newSessionTicket) { }

	public void NotifySelectedCipherSuite(int selectedCipherSuite) { }

	public void NotifySelectedCompressionMethod(byte selectedCompressionMethod) { }

	public void NotifyServerVersion(ProtocolVersion selectedVersion) { }

	public void NotifySessionID(Byte[] sessionID) { }

	public void ProcessServerExtensions(IDictionary serverExtensions) { }

	public void ProcessServerSupplementalData(IList serverSupplementalData) { }

	public void set_HostNames(List<String> value) { }

}
