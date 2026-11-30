namespace Org.BouncyCastle.Crypto.Tls;

public class TlsStreamCipher : TlsCipher
{
	protected readonly TlsContext context; //Field offset: 0x10
	protected readonly IStreamCipher encryptCipher; //Field offset: 0x18
	protected readonly IStreamCipher decryptCipher; //Field offset: 0x20
	protected readonly TlsMac writeMac; //Field offset: 0x28
	protected readonly TlsMac readMac; //Field offset: 0x30
	protected readonly bool usesNonce; //Field offset: 0x38

	public TlsStreamCipher(TlsContext context, IStreamCipher clientWriteCipher, IStreamCipher serverWriteCipher, IDigest clientWriteDigest, IDigest serverWriteDigest, int cipherKeySize, bool usesNonce) { }

	protected override void CheckMac(long seqNo, byte type, Byte[] recBuf, int recStart, int recEnd, Byte[] calcBuf, int calcOff, int calcLen) { }

	public override Byte[] DecodeCiphertext(long seqNo, byte type, Byte[] ciphertext, int offset, int len) { }

	public override Byte[] EncodePlaintext(long seqNo, byte type, Byte[] plaintext, int offset, int len) { }

	public override int GetPlaintextLimit(int ciphertextLimit) { }

	protected override void UpdateIV(IStreamCipher cipher, bool forEncryption, long seqNo) { }

}
