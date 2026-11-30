namespace Org.BouncyCastle.Crypto.Paddings;

public class PaddedBufferedBlockCipher : BufferedBlockCipher
{
	private readonly IBlockCipherPadding padding; //Field offset: 0x28

	public PaddedBufferedBlockCipher(IBlockCipher cipher, IBlockCipherPadding padding) { }

	public PaddedBufferedBlockCipher(IBlockCipher cipher) { }

	public virtual int DoFinal(Byte[] output, int outOff) { }

	public virtual int GetOutputSize(int length) { }

	public virtual int GetUpdateOutputSize(int length) { }

	public virtual void Init(bool forEncryption, ICipherParameters parameters) { }

	public virtual int ProcessByte(byte input, Byte[] output, int outOff) { }

	public virtual int ProcessBytes(Byte[] input, int inOff, int length, Byte[] output, int outOff) { }

}
