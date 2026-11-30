namespace Org.BouncyCastle.Crypto.Tls;

public abstract class TlsProtocol
{
	public class HandshakeMessage : MemoryStream
	{

		internal HandshakeMessage(byte handshakeType) { }

		internal HandshakeMessage(byte handshakeType, int length) { }

		internal void Write(Byte[] data) { }

		internal void WriteToRecordStream(TlsProtocol protocol) { }

	}

	private static readonly string TLS_ERROR_MESSAGE; //Field offset: 0x0
	protected const short ADS_MODE_0_N_FIRSTONLY; //Field offset: 0x0
	protected const short ADS_MODE_0_N; //Field offset: 0x0
	protected const short ADS_MODE_1_Nsub1; //Field offset: 0x0
	protected const short CS_END; //Field offset: 0x0
	protected const short CS_SERVER_FINISHED; //Field offset: 0x0
	protected const short CS_SERVER_SESSION_TICKET; //Field offset: 0x0
	protected const short CS_CLIENT_FINISHED; //Field offset: 0x0
	protected const short CS_CERTIFICATE_VERIFY; //Field offset: 0x0
	protected const short CS_CLIENT_KEY_EXCHANGE; //Field offset: 0x0
	protected const short CS_CLIENT_CERTIFICATE; //Field offset: 0x0
	protected const short CS_SERVER_HELLO_DONE; //Field offset: 0x0
	protected const short CS_CERTIFICATE_REQUEST; //Field offset: 0x0
	protected const short CS_SERVER_KEY_EXCHANGE; //Field offset: 0x0
	protected const short CS_CERTIFICATE_STATUS; //Field offset: 0x0
	protected const short CS_SERVER_CERTIFICATE; //Field offset: 0x0
	protected const short CS_SERVER_SUPPLEMENTAL_DATA; //Field offset: 0x0
	protected const short CS_SERVER_HELLO; //Field offset: 0x0
	protected const short CS_CLIENT_HELLO; //Field offset: 0x0
	protected const short CS_START; //Field offset: 0x0
	protected const short CS_CLIENT_SUPPLEMENTAL_DATA; //Field offset: 0x0
	private ByteQueue mApplicationDataQueue; //Field offset: 0x10
	private ByteQueue mAlertQueue; //Field offset: 0x18
	private ByteQueue mHandshakeQueue; //Field offset: 0x20
	internal RecordStream mRecordStream; //Field offset: 0x28
	protected SecureRandom mSecureRandom; //Field offset: 0x30
	private TlsStream mTlsStream; //Field offset: 0x38
	private bool mClosed; //Field offset: 0x40
	private bool mFailedWithError; //Field offset: 0x41
	private bool mAppDataReady; //Field offset: 0x42
	private bool mAppDataSplitEnabled; //Field offset: 0x43
	private int mAppDataSplitMode; //Field offset: 0x44
	private Byte[] mExpectedVerifyData; //Field offset: 0x48
	protected TlsSession mTlsSession; //Field offset: 0x50
	protected SessionParameters mSessionParameters; //Field offset: 0x58
	protected SecurityParameters mSecurityParameters; //Field offset: 0x60
	protected Certificate mPeerCertificate; //Field offset: 0x68
	protected Int32[] mOfferedCipherSuites; //Field offset: 0x70
	protected Byte[] mOfferedCompressionMethods; //Field offset: 0x78
	protected IDictionary mClientExtensions; //Field offset: 0x80
	protected IDictionary mServerExtensions; //Field offset: 0x88
	protected short mConnectionState; //Field offset: 0x90
	protected bool mResumedSession; //Field offset: 0x92
	protected bool mReceivedChangeCipherSpec; //Field offset: 0x93
	protected bool mSecureRenegotiation; //Field offset: 0x94
	protected bool mAllowCertificateStatus; //Field offset: 0x95
	protected bool mExpectSessionTicket; //Field offset: 0x96
	protected bool mBlocking; //Field offset: 0x97
	protected ByteQueueStream mInputBuffers; //Field offset: 0x98
	protected ByteQueueStream mOutputBuffer; //Field offset: 0xA0

	protected abstract TlsContext Context
	{
		 get { } //Length: 0
	}

	internal abstract AbstractTlsContext ContextAdmin
	{
		internal get { } //Length: 0
	}

	public override bool IsClosed
	{
		 get { } //Length: 24
	}

	protected abstract TlsPeer Peer
	{
		 get { } //Length: 0
	}

	public override Stream Stream
	{
		 get { } //Length: 104
	}

	private static TlsProtocol() { }

	public TlsProtocol(SecureRandom secureRandom) { }

	public TlsProtocol(Stream stream, SecureRandom secureRandom) { }

	public TlsProtocol(Stream input, Stream output, SecureRandom secureRandom) { }

	protected private override int ApplicationDataAvailable() { }

	protected override void ApplyMaxFragmentLengthExtension() { }

	protected private static void AssertEmpty(MemoryStream buf) { }

	protected override void BlockForHandshake() { }

	protected override void CheckReceivedChangeCipherSpec(bool expected) { }

	protected override void CleanupHandshake() { }

	public override void Close() { }

	protected override void CompleteHandshake() { }

	protected private static Byte[] CreateRandomBlock(bool useGmtUnixTime, IRandomGenerator randomGenerator) { }

	protected private static Byte[] CreateRenegotiationInfo(Byte[] renegotiated_connection) { }

	protected override Byte[] CreateVerifyData(bool isServer) { }

	protected private static void EstablishMasterSecret(TlsContext context, TlsKeyExchange keyExchange) { }

	protected override void FailWithError(byte alertLevel, byte alertDescription, string message, Exception cause) { }

	protected private override void Flush() { }

	protected abstract TlsContext get_Context() { }

	internal abstract AbstractTlsContext get_ContextAdmin() { }

	public override bool get_IsClosed() { }

	protected abstract TlsPeer get_Peer() { }

	public override Stream get_Stream() { }

	public override int GetAvailableInputBytes() { }

	public override int GetAvailableOutputBytes() { }

	protected private static Byte[] GetCurrentPrfHash(TlsContext context, TlsHandshakeHash handshakeHash, Byte[] sslSender) { }

	protected private static int GetPrfAlgorithm(TlsContext context, int ciphersuite) { }

	protected override void HandleChangeCipherSpecMessage() { }

	protected override void HandleClose(bool user_canceled) { }

	protected abstract void HandleHandshakeMessage(byte type, Byte[] buf) { }

	protected override void HandleWarningMessage(byte description) { }

	protected override void InvalidateSession() { }

	public override void OfferInput(Byte[] input) { }

	public override void OfferOutput(Byte[] buffer, int offset, int length) { }

	private void ProcessAlert() { }

	private void ProcessApplicationData() { }

	private void ProcessChangeCipherSpec(Byte[] buf, int off, int len) { }

	protected override void ProcessFinishedMessage(MemoryStream buf) { }

	private void ProcessHandshake() { }

	protected override short ProcessMaxFragmentLengthExtension(IDictionary clientExtensions, IDictionary serverExtensions, byte alertDescription) { }

	protected private void ProcessRecord(byte protocol, Byte[] buf, int offset, int len) { }

	protected override void RaiseAlert(byte alertLevel, byte alertDescription, string message, Exception cause) { }

	protected override void RaiseWarning(byte alertDescription, string message) { }

	protected private override int ReadApplicationData(Byte[] buf, int offset, int len) { }

	protected private static IDictionary ReadExtensions(MemoryStream input) { }

	public override int ReadInput(Byte[] buffer, int offset, int length) { }

	public override int ReadOutput(Byte[] buffer, int offset, int length) { }

	protected private static IList ReadSupplementalDataMessage(MemoryStream input) { }

	protected override void RefuseRenegotiation() { }

	protected override void SafeReadRecord() { }

	protected override void SafeWriteRecord(byte type, Byte[] buf, int offset, int len) { }

	protected override void SendCertificateMessage(Certificate certificate) { }

	protected override void SendChangeCipherSpecMessage() { }

	protected override void SendFinishedMessage() { }

	protected override void SendSupplementalDataMessage(IList supplementalData) { }

	protected override void SetAppDataSplitMode(int appDataSplitMode) { }

	protected private override void WriteData(Byte[] buf, int offset, int len) { }

	protected private static void WriteExtensions(Stream output, IDictionary extensions) { }

	protected override void WriteHandshakeMessage(Byte[] buf, int off, int len) { }

	protected private static void WriteSelectedExtensions(Stream output, IDictionary extensions, bool selectEmpty) { }

	protected private static void WriteSupplementalData(Stream output, IList supplementalData) { }

}
