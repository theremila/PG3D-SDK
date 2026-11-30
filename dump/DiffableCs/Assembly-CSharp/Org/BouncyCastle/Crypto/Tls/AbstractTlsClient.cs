namespace Org.BouncyCastle.Crypto.Tls;

public abstract class AbstractTlsClient : AbstractTlsPeer, TlsClient, TlsPeer
{
	protected TlsCipherFactory mCipherFactory; //Field offset: 0x10
	protected TlsClientContext mContext; //Field offset: 0x18
	protected IList mSupportedSignatureAlgorithms; //Field offset: 0x20
	protected Int32[] mNamedCurves; //Field offset: 0x28
	protected Byte[] mClientECPointFormats; //Field offset: 0x30
	protected Byte[] mServerECPointFormats; //Field offset: 0x38
	protected int mSelectedCipherSuite; //Field offset: 0x40
	protected short mSelectedCompressionMethod; //Field offset: 0x44
	[CompilerGenerated]
	private List<String> <HostNames>k__BackingField; //Field offset: 0x48

	public override ProtocolVersion ClientHelloRecordLayerVersion
	{
		 get { } //Length: 20
	}

	public override ProtocolVersion ClientVersion
	{
		 get { } //Length: 79
	}

	public override List<String> HostNames
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public override bool IsFallback
	{
		 get { } //Length: 3
	}

	public override ProtocolVersion MinimumVersion
	{
		 get { } //Length: 79
	}

	public AbstractTlsClient() { }

	public AbstractTlsClient(TlsCipherFactory cipherFactory) { }

	protected override bool AllowUnexpectedServerExtension(int extensionType, Byte[] extensionData) { }

	protected override void CheckForUnexpectedServerExtension(IDictionary serverExtensions, int extensionType) { }

	public override ProtocolVersion get_ClientHelloRecordLayerVersion() { }

	public override ProtocolVersion get_ClientVersion() { }

	[CompilerGenerated]
	public override List<String> get_HostNames() { }

	public override bool get_IsFallback() { }

	public override ProtocolVersion get_MinimumVersion() { }

	public abstract TlsAuthentication GetAuthentication() { }

	public virtual TlsCipher GetCipher() { }

	public abstract Int32[] GetCipherSuites() { }

	public override IDictionary GetClientExtensions() { }

	public override IList GetClientSupplementalData() { }

	public virtual TlsCompression GetCompression() { }

	public override Byte[] GetCompressionMethods() { }

	public abstract TlsKeyExchange GetKeyExchange() { }

	public override TlsSession GetSessionToResume() { }

	public override void Init(TlsClientContext context) { }

	public override void NotifyNewSessionTicket(NewSessionTicket newSessionTicket) { }

	public override void NotifySelectedCipherSuite(int selectedCipherSuite) { }

	public override void NotifySelectedCompressionMethod(byte selectedCompressionMethod) { }

	public override void NotifyServerVersion(ProtocolVersion serverVersion) { }

	public override void NotifySessionID(Byte[] sessionID) { }

	public override void ProcessServerExtensions(IDictionary serverExtensions) { }

	public override void ProcessServerSupplementalData(IList serverSupplementalData) { }

	[CompilerGenerated]
	public override void set_HostNames(List<String> value) { }

}
