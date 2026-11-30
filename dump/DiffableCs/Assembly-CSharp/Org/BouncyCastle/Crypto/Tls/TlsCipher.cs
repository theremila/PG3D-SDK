namespace Org.BouncyCastle.Crypto.Tls;

public interface TlsCipher
{

	public Byte[] DecodeCiphertext(long seqNo, byte type, Byte[] ciphertext, int offset, int len) { }

	public Byte[] EncodePlaintext(long seqNo, byte type, Byte[] plaintext, int offset, int len) { }

	public int GetPlaintextLimit(int ciphertextLimit) { }

}
