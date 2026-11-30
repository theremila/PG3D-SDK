namespace Org.BouncyCastle.Crypto.Tls;

public class TlsECDsaSigner : TlsDsaSigner
{

	protected virtual byte SignatureAlgorithm
	{
		 get { } //Length: 3
	}

	public TlsECDsaSigner() { }

	protected virtual IDsa CreateDsaImpl(byte hashAlgorithm) { }

	protected virtual byte get_SignatureAlgorithm() { }

	public virtual bool IsValidPublicKey(AsymmetricKeyParameter publicKey) { }

}
