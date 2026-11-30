namespace Org.BouncyCastle.Crypto;

public class BufferedBlockCipher : BufferedCipherBase
{
	internal Byte[] buf; //Field offset: 0x10
	internal int bufOff; //Field offset: 0x18
	internal bool forEncryption; //Field offset: 0x1C
	internal IBlockCipher cipher; //Field offset: 0x20

	public virtual string AlgorithmName
	{
		 get { } //Length: 70
	}

	protected BufferedBlockCipher() { }

	public BufferedBlockCipher(IBlockCipher cipher) { }

	public virtual Byte[] DoFinal() { }

	public virtual Byte[] DoFinal(Byte[] input, int inOff, int inLen) { }

	public virtual int DoFinal(Byte[] output, int outOff) { }

	public virtual string get_AlgorithmName() { }

	public virtual int GetBlockSize() { }

	public virtual int GetOutputSize(int length) { }

	public virtual int GetUpdateOutputSize(int length) { }

	public virtual void Init(bool forEncryption, ICipherParameters parameters) { }

	public virtual int ProcessByte(byte input, Byte[] output, int outOff) { }

	public virtual Byte[] ProcessByte(byte input) { }

	public virtual Byte[] ProcessBytes(Byte[] input, int inOff, int length) { }

	public virtual int ProcessBytes(Byte[] input, int inOff, int length, Byte[] output, int outOff) { }

	public virtual void Reset() { }

}
