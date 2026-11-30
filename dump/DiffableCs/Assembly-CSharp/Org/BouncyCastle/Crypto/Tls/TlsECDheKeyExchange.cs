namespace Org.BouncyCastle.Crypto.Tls;

public class TlsECDheKeyExchange : TlsECDHKeyExchange
{
	protected TlsSignerCredentials mServerCredentials; //Field offset: 0x68

	public TlsECDheKeyExchange(int keyExchange, IList supportedSignatureAlgorithms, Int32[] namedCurves, Byte[] clientECPointFormats, Byte[] serverECPointFormats) { }

	public virtual Byte[] GenerateServerKeyExchange() { }

	protected override ISigner InitVerifyer(TlsSigner tlsSigner, SignatureAndHashAlgorithm algorithm, SecurityParameters securityParameters) { }

	public virtual void ProcessClientCredentials(TlsCredentials clientCredentials) { }

	public virtual void ProcessServerCredentials(TlsCredentials serverCredentials) { }

	public virtual void ProcessServerKeyExchange(Stream input) { }

	public virtual void ValidateCertificateRequest(CertificateRequest certificateRequest) { }

}
