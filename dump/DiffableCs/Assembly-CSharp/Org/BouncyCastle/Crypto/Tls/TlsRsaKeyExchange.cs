namespace Org.BouncyCastle.Crypto.Tls;

public class TlsRsaKeyExchange : AbstractTlsKeyExchange
{
	protected AsymmetricKeyParameter mServerPublicKey; //Field offset: 0x28
	protected RsaKeyParameters mRsaServerPublicKey; //Field offset: 0x30
	protected TlsEncryptionCredentials mServerCredentials; //Field offset: 0x38
	protected Byte[] mPremasterSecret; //Field offset: 0x40

	public TlsRsaKeyExchange(IList supportedSignatureAlgorithms) { }

	public virtual void GenerateClientKeyExchange(Stream output) { }

	public virtual Byte[] GeneratePremasterSecret() { }

	public virtual void ProcessClientCredentials(TlsCredentials clientCredentials) { }

	public virtual void ProcessClientKeyExchange(Stream input) { }

	public virtual void ProcessServerCertificate(Certificate serverCertificate) { }

	public virtual void ProcessServerCredentials(TlsCredentials serverCredentials) { }

	public virtual void SkipServerCredentials() { }

	public virtual void ValidateCertificateRequest(CertificateRequest certificateRequest) { }

	protected override RsaKeyParameters ValidateRsaPublicKey(RsaKeyParameters key) { }

}
