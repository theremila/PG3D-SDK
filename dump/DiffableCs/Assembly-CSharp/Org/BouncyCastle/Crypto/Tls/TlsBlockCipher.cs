namespace Org.BouncyCastle.Crypto.Tls;

public class TlsBlockCipher : TlsCipher
{
	protected readonly TlsContext context; //Field offset: 0x10
	protected readonly Byte[] randomData; //Field offset: 0x18
	protected readonly bool useExplicitIV; //Field offset: 0x20
	protected readonly bool encryptThenMac; //Field offset: 0x21
	protected readonly IBlockCipher encryptCipher; //Field offset: 0x28
	protected readonly IBlockCipher decryptCipher; //Field offset: 0x30
	protected readonly TlsMac mWriteMac; //Field offset: 0x38
	protected readonly TlsMac mReadMac; //Field offset: 0x40

	public override TlsMac ReadMac
	{
		 get { } //Length: 5
	}

	public override TlsMac WriteMac
	{
		 get { } //Length: 5
	}

	public TlsBlockCipher(TlsContext context, IBlockCipher clientWriteCipher, IBlockCipher serverWriteCipher, IDigest clientWriteDigest, IDigest serverWriteDigest, int cipherKeySize) { }

	protected override int CheckPaddingConstantTime(Byte[] buf, int off, int len, int blockSize, int macSize) { }

	protected override int ChooseExtraPadBlocks(SecureRandom r, int max) { }

	public override Byte[] DecodeCiphertext(long seqNo, byte type, Byte[] ciphertext, int offset, int len) { }

	public override Byte[] EncodePlaintext(long seqNo, byte type, Byte[] plaintext, int offset, int len) { }

	public override TlsMac get_ReadMac() { }

	public override TlsMac get_WriteMac() { }

	public override int GetPlaintextLimit(int ciphertextLimit) { }

	protected override int LowestBitSet(int x) { }

}
