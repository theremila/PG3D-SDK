namespace Org.BouncyCastle.Crypto.Tls;

public interface TlsSignerCredentials : TlsCredentials
{

	public SignatureAndHashAlgorithm SignatureAndHashAlgorithm
	{
		 get { } //Length: 0
	}

	public Byte[] GenerateCertificateSignature(Byte[] hash) { }

	public SignatureAndHashAlgorithm get_SignatureAndHashAlgorithm() { }

}
