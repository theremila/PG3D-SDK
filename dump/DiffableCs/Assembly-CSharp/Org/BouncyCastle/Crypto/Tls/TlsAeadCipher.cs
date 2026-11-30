namespace Org.BouncyCastle.Crypto.Tls;

public class TlsAeadCipher : TlsCipher
{
	public const int NONCE_RFC5288; //Field offset: 0x0
	internal const int NONCE_DRAFT_CHACHA20_POLY1305; //Field offset: 0x0
	protected readonly TlsContext context; //Field offset: 0x10
	protected readonly int macSize; //Field offset: 0x18
	protected readonly int record_iv_length; //Field offset: 0x1C
	protected readonly IAeadBlockCipher encryptCipher; //Field offset: 0x20
	protected readonly IAeadBlockCipher decryptCipher; //Field offset: 0x28
	protected readonly Byte[] encryptImplicitNonce; //Field offset: 0x30
	protected readonly Byte[] decryptImplicitNonce; //Field offset: 0x38
	protected readonly int nonceMode; //Field offset: 0x40

	public TlsAeadCipher(TlsContext context, IAeadBlockCipher clientWriteCipher, IAeadBlockCipher serverWriteCipher, int cipherKeySize, int macSize) { }

	internal TlsAeadCipher(TlsContext context, IAeadBlockCipher clientWriteCipher, IAeadBlockCipher serverWriteCipher, int cipherKeySize, int macSize, int nonceMode) { }

	public override Byte[] DecodeCiphertext(long seqNo, byte type, Byte[] ciphertext, int offset, int len) { }

	public override Byte[] EncodePlaintext(long seqNo, byte type, Byte[] plaintext, int offset, int len) { }

	protected override Byte[] GetAdditionalData(long seqNo, byte type, int len) { }

	public override int GetPlaintextLimit(int ciphertextLimit) { }

}
