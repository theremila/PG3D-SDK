namespace Org.BouncyCastle.Crypto.Tls;

public class TlsDHKeyExchange : AbstractTlsKeyExchange
{
	protected TlsSigner mTlsSigner; //Field offset: 0x28
	protected DHParameters mDHParameters; //Field offset: 0x30
	protected AsymmetricKeyParameter mServerPublicKey; //Field offset: 0x38
	protected TlsAgreementCredentials mAgreementCredentials; //Field offset: 0x40
	protected DHPrivateKeyParameters mDHAgreePrivateKey; //Field offset: 0x48
	protected DHPublicKeyParameters mDHAgreePublicKey; //Field offset: 0x50

	protected override int MinimumPrimeBits
	{
		 get { } //Length: 6
	}

	public virtual bool RequiresServerKeyExchange
	{
		 get { } //Length: 23
	}

	public TlsDHKeyExchange(int keyExchange, IList supportedSignatureAlgorithms, DHParameters dhParameters) { }

	public virtual void GenerateClientKeyExchange(Stream output) { }

	public virtual Byte[] GeneratePremasterSecret() { }

	protected override int get_MinimumPrimeBits() { }

	public virtual bool get_RequiresServerKeyExchange() { }

	public virtual void Init(TlsContext context) { }

	public virtual void ProcessClientCertificate(Certificate clientCertificate) { }

	public virtual void ProcessClientCredentials(TlsCredentials clientCredentials) { }

	public virtual void ProcessClientKeyExchange(Stream input) { }

	public virtual void ProcessServerCertificate(Certificate serverCertificate) { }

	public virtual void SkipServerCredentials() { }

	public virtual void ValidateCertificateRequest(CertificateRequest certificateRequest) { }

	protected override DHParameters ValidateDHParameters(DHParameters parameters) { }

}
