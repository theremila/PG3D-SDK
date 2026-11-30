namespace Org.BouncyCastle.Crypto.Tls;

public class TlsNullCipher : TlsCipher
{
	protected readonly TlsContext context; //Field offset: 0x10
	protected readonly TlsMac writeMac; //Field offset: 0x18
	protected readonly TlsMac readMac; //Field offset: 0x20

	public TlsNullCipher(TlsContext context) { }

	public TlsNullCipher(TlsContext context, IDigest clientWriteDigest, IDigest serverWriteDigest) { }

	public override Byte[] DecodeCiphertext(long seqNo, byte type, Byte[] ciphertext, int offset, int len) { }

	public override Byte[] EncodePlaintext(long seqNo, byte type, Byte[] plaintext, int offset, int len) { }

	public override int GetPlaintextLimit(int ciphertextLimit) { }

}
