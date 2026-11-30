namespace Org.BouncyCastle.Crypto.Tls;

public class DefaultTlsCipherFactory : AbstractTlsCipherFactory
{

	public DefaultTlsCipherFactory() { }

	protected override IAeadBlockCipher CreateAeadBlockCipher_Aes_Ccm() { }

	protected override IAeadBlockCipher CreateAeadBlockCipher_Aes_Gcm() { }

	protected override IAeadBlockCipher CreateAeadBlockCipher_Aes_Ocb() { }

	protected override IAeadBlockCipher CreateAeadBlockCipher_Camellia_Gcm() { }

	protected override IBlockCipher CreateAesBlockCipher() { }

	protected override TlsBlockCipher CreateAESCipher(TlsContext context, int cipherKeySize, int macAlgorithm) { }

	protected override IBlockCipher CreateAesEngine() { }

	protected override IBlockCipher CreateCamelliaBlockCipher() { }

	protected override TlsBlockCipher CreateCamelliaCipher(TlsContext context, int cipherKeySize, int macAlgorithm) { }

	protected override IBlockCipher CreateCamelliaEngine() { }

	protected override TlsCipher CreateChaCha20Poly1305(TlsContext context) { }

	public virtual TlsCipher CreateCipher(TlsContext context, int encryptionAlgorithm, int macAlgorithm) { }

	protected override TlsAeadCipher CreateCipher_Aes_Ccm(TlsContext context, int cipherKeySize, int macSize) { }

	protected override TlsAeadCipher CreateCipher_Aes_Gcm(TlsContext context, int cipherKeySize, int macSize) { }

	protected override TlsAeadCipher CreateCipher_Aes_Ocb(TlsContext context, int cipherKeySize, int macSize) { }

	protected override TlsAeadCipher CreateCipher_Camellia_Gcm(TlsContext context, int cipherKeySize, int macSize) { }

	protected override IBlockCipher CreateDesEdeBlockCipher() { }

	protected override TlsBlockCipher CreateDesEdeCipher(TlsContext context, int macAlgorithm) { }

	protected override IDigest CreateHMacDigest(int macAlgorithm) { }

	protected override TlsNullCipher CreateNullCipher(TlsContext context, int macAlgorithm) { }

	protected override TlsStreamCipher CreateRC4Cipher(TlsContext context, int cipherKeySize, int macAlgorithm) { }

	protected override IStreamCipher CreateRC4StreamCipher() { }

	protected override IBlockCipher CreateSeedBlockCipher() { }

	protected override TlsBlockCipher CreateSeedCipher(TlsContext context, int macAlgorithm) { }

}
