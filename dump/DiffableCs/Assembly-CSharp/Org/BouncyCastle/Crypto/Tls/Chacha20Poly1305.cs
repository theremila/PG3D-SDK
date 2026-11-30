namespace Org.BouncyCastle.Crypto.Tls;

public class Chacha20Poly1305 : TlsCipher
{
	private static readonly Byte[] Zeroes; //Field offset: 0x0
	protected readonly TlsContext context; //Field offset: 0x10
	protected readonly ChaCha7539Engine encryptCipher; //Field offset: 0x18
	protected readonly ChaCha7539Engine decryptCipher; //Field offset: 0x20
	protected readonly Byte[] encryptIV; //Field offset: 0x28
	protected readonly Byte[] decryptIV; //Field offset: 0x30

	private static Chacha20Poly1305() { }

	public Chacha20Poly1305(TlsContext context) { }

	protected override Byte[] CalculateNonce(long seqNo, Byte[] iv) { }

	protected override Byte[] CalculateRecordMac(KeyParameter macKey, Byte[] additionalData, Byte[] buf, int off, int len) { }

	public override Byte[] DecodeCiphertext(long seqNo, byte type, Byte[] ciphertext, int offset, int len) { }

	public override Byte[] EncodePlaintext(long seqNo, byte type, Byte[] plaintext, int offset, int len) { }

	protected override KeyParameter GenerateRecordMacKey(IStreamCipher cipher) { }

	protected override Byte[] GetAdditionalData(long seqNo, byte type, int len) { }

	public override int GetPlaintextLimit(int ciphertextLimit) { }

	protected override KeyParameter InitRecord(IStreamCipher cipher, bool forEncryption, long seqNo, Byte[] iv) { }

	protected override void UpdateRecordMacLength(IMac mac, int len) { }

	protected override void UpdateRecordMacText(IMac mac, Byte[] buf, int off, int len) { }

}
