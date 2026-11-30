namespace Org.BouncyCastle.Crypto.Tls;

public class TlsECDHKeyExchange : AbstractTlsKeyExchange
{
	protected TlsSigner mTlsSigner; //Field offset: 0x28
	protected Int32[] mNamedCurves; //Field offset: 0x30
	protected Byte[] mClientECPointFormats; //Field offset: 0x38
	protected Byte[] mServerECPointFormats; //Field offset: 0x40
	protected AsymmetricKeyParameter mServerPublicKey; //Field offset: 0x48
	protected TlsAgreementCredentials mAgreementCredentials; //Field offset: 0x50
	protected ECPrivateKeyParameters mECAgreePrivateKey; //Field offset: 0x58
	protected ECPublicKeyParameters mECAgreePublicKey; //Field offset: 0x60

	public virtual bool RequiresServerKeyExchange
	{
		 get { } //Length: 21
	}

	public TlsECDHKeyExchange(int keyExchange, IList supportedSignatureAlgorithms, Int32[] namedCurves, Byte[] clientECPointFormats, Byte[] serverECPointFormats) { }

	public virtual void GenerateClientKeyExchange(Stream output) { }

	public virtual Byte[] GeneratePremasterSecret() { }

	public virtual Byte[] GenerateServerKeyExchange() { }

	public virtual bool get_RequiresServerKeyExchange() { }

	public virtual void Init(TlsContext context) { }

	public virtual void ProcessClientCertificate(Certificate clientCertificate) { }

	public virtual void ProcessClientCredentials(TlsCredentials clientCredentials) { }

	public virtual void ProcessClientKeyExchange(Stream input) { }

	public virtual void ProcessServerCertificate(Certificate serverCertificate) { }

	public virtual void ProcessServerKeyExchange(Stream input) { }

	public virtual void SkipServerCredentials() { }

	public virtual void ValidateCertificateRequest(CertificateRequest certificateRequest) { }

}
