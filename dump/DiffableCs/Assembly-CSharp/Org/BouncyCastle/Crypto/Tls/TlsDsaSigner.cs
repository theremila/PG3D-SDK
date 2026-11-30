namespace Org.BouncyCastle.Crypto.Tls;

public abstract class TlsDsaSigner : AbstractTlsSigner
{

	protected abstract byte SignatureAlgorithm
	{
		 get { } //Length: 0
	}

	protected TlsDsaSigner() { }

	protected abstract IDsa CreateDsaImpl(byte hashAlgorithm) { }

	public virtual ISigner CreateSigner(SignatureAndHashAlgorithm algorithm, AsymmetricKeyParameter privateKey) { }

	public virtual ISigner CreateVerifyer(SignatureAndHashAlgorithm algorithm, AsymmetricKeyParameter publicKey) { }

	public virtual Byte[] GenerateRawSignature(SignatureAndHashAlgorithm algorithm, AsymmetricKeyParameter privateKey, Byte[] hash) { }

	protected abstract byte get_SignatureAlgorithm() { }

	protected override ICipherParameters MakeInitParameters(bool forSigning, ICipherParameters cp) { }

	protected override ISigner MakeSigner(SignatureAndHashAlgorithm algorithm, bool raw, bool forSigning, ICipherParameters cp) { }

	public virtual bool VerifyRawSignature(SignatureAndHashAlgorithm algorithm, Byte[] sigBytes, AsymmetricKeyParameter publicKey, Byte[] hash) { }

}
