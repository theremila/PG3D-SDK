namespace Org.BouncyCastle.Crypto.Tls;

public class AlwaysValidVerifyer : ICertificateVerifyer
{

	public AlwaysValidVerifyer() { }

	public override bool IsValid(Uri targetUri, X509CertificateStructure[] certs) { }

}
