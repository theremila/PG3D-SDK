namespace Org.BouncyCastle.Crypto.Tls;

public class TlsDssSigner : TlsDsaSigner
{

	protected virtual byte SignatureAlgorithm
	{
		 get { } //Length: 3
	}

	public TlsDssSigner() { }

	protected virtual IDsa CreateDsaImpl(byte hashAlgorithm) { }

	protected virtual byte get_SignatureAlgorithm() { }

	public virtual bool IsValidPublicKey(AsymmetricKeyParameter publicKey) { }

}
