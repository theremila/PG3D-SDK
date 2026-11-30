namespace Org.BouncyCastle.Crypto.Tls;

public abstract class AbstractTlsSigner : TlsSigner
{
	protected TlsContext mContext; //Field offset: 0x10

	protected AbstractTlsSigner() { }

	public override ISigner CreateSigner(AsymmetricKeyParameter privateKey) { }

	public abstract ISigner CreateSigner(SignatureAndHashAlgorithm algorithm, AsymmetricKeyParameter privateKey) { }

	public override ISigner CreateVerifyer(AsymmetricKeyParameter publicKey) { }

	public abstract ISigner CreateVerifyer(SignatureAndHashAlgorithm algorithm, AsymmetricKeyParameter publicKey) { }

	public override Byte[] GenerateRawSignature(AsymmetricKeyParameter privateKey, Byte[] md5AndSha1) { }

	public abstract Byte[] GenerateRawSignature(SignatureAndHashAlgorithm algorithm, AsymmetricKeyParameter privateKey, Byte[] hash) { }

	public override void Init(TlsContext context) { }

	public abstract bool IsValidPublicKey(AsymmetricKeyParameter publicKey) { }

	public override bool VerifyRawSignature(Byte[] sigBytes, AsymmetricKeyParameter publicKey, Byte[] md5AndSha1) { }

	public abstract bool VerifyRawSignature(SignatureAndHashAlgorithm algorithm, Byte[] sigBytes, AsymmetricKeyParameter publicKey, Byte[] hash) { }

}
