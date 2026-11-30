namespace Org.BouncyCastle.Crypto.Tls;

public abstract class AbstractTlsKeyExchange : TlsKeyExchange
{
	protected readonly int mKeyExchange; //Field offset: 0x10
	protected IList mSupportedSignatureAlgorithms; //Field offset: 0x18
	protected TlsContext mContext; //Field offset: 0x20

	public override bool RequiresServerKeyExchange
	{
		 get { } //Length: 3
	}

	protected AbstractTlsKeyExchange(int keyExchange, IList supportedSignatureAlgorithms) { }

	public abstract void GenerateClientKeyExchange(Stream output) { }

	public abstract Byte[] GeneratePremasterSecret() { }

	public override Byte[] GenerateServerKeyExchange() { }

	public override bool get_RequiresServerKeyExchange() { }

	public override void Init(TlsContext context) { }

	protected override DigitallySigned ParseSignature(Stream input) { }

	public override void ProcessClientCertificate(Certificate clientCertificate) { }

	public abstract void ProcessClientCredentials(TlsCredentials clientCredentials) { }

	public override void ProcessClientKeyExchange(Stream input) { }

	public override void ProcessServerCertificate(Certificate serverCertificate) { }

	public override void ProcessServerCredentials(TlsCredentials serverCredentials) { }

	public override void ProcessServerKeyExchange(Stream input) { }

	public override void SkipClientCredentials() { }

	public abstract void SkipServerCredentials() { }

	public override void SkipServerKeyExchange() { }

	public abstract void ValidateCertificateRequest(CertificateRequest certificateRequest) { }

}
