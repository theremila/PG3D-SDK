namespace Org.BouncyCastle.Crypto.Tls;

public interface TlsSigner
{

	public ISigner CreateSigner(AsymmetricKeyParameter privateKey) { }

	public ISigner CreateSigner(SignatureAndHashAlgorithm algorithm, AsymmetricKeyParameter privateKey) { }

	public ISigner CreateVerifyer(AsymmetricKeyParameter publicKey) { }

	public ISigner CreateVerifyer(SignatureAndHashAlgorithm algorithm, AsymmetricKeyParameter publicKey) { }

	public Byte[] GenerateRawSignature(AsymmetricKeyParameter privateKey, Byte[] md5AndSha1) { }

	public Byte[] GenerateRawSignature(SignatureAndHashAlgorithm algorithm, AsymmetricKeyParameter privateKey, Byte[] hash) { }

	public void Init(TlsContext context) { }

	public bool IsValidPublicKey(AsymmetricKeyParameter publicKey) { }

	public bool VerifyRawSignature(Byte[] sigBytes, AsymmetricKeyParameter publicKey, Byte[] md5AndSha1) { }

	public bool VerifyRawSignature(SignatureAndHashAlgorithm algorithm, Byte[] sigBytes, AsymmetricKeyParameter publicKey, Byte[] hash) { }

}
