namespace Org.BouncyCastle.Crypto.Tls;

public interface ICertificateVerifyer
{

	public bool IsValid(Uri targetUri, X509CertificateStructure[] certs) { }

}
