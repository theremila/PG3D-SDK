namespace Org.BouncyCastle.Crypto.Tls;

public class TlsClientProtocol : TlsProtocol
{
	protected TlsClient mTlsClient; //Field offset: 0xA8
	internal TlsClientContextImpl mTlsClientContext; //Field offset: 0xB0
	protected Byte[] mSelectedSessionID; //Field offset: 0xB8
	protected TlsKeyExchange mKeyExchange; //Field offset: 0xC0
	protected TlsAuthentication mAuthentication; //Field offset: 0xC8
	protected CertificateStatus mCertificateStatus; //Field offset: 0xD0
	protected CertificateRequest mCertificateRequest; //Field offset: 0xD8

	protected virtual TlsContext Context
	{
		 get { } //Length: 8
	}

	internal virtual AbstractTlsContext ContextAdmin
	{
		internal get { } //Length: 8
	}

	protected virtual TlsPeer Peer
	{
		 get { } //Length: 8
	}

	public TlsClientProtocol(Stream stream, SecureRandom secureRandom) { }

	public TlsClientProtocol(Stream input, Stream output, SecureRandom secureRandom) { }

	public TlsClientProtocol(SecureRandom secureRandom) { }

	protected virtual void CleanupHandshake() { }

	public override void Connect(TlsClient tlsClient) { }

	protected virtual TlsContext get_Context() { }

	internal virtual AbstractTlsContext get_ContextAdmin() { }

	protected virtual TlsPeer get_Peer() { }

	protected virtual void HandleHandshakeMessage(byte type, Byte[] data) { }

	protected override void HandleSupplementalData(IList serverSupplementalData) { }

	protected override void ReceiveNewSessionTicketMessage(MemoryStream buf) { }

	protected override void ReceiveServerHelloMessage(MemoryStream buf) { }

	protected override void SendCertificateVerifyMessage(DigitallySigned certificateVerify) { }

	protected override void SendClientHelloMessage() { }

	protected override void SendClientKeyExchangeMessage() { }

}
