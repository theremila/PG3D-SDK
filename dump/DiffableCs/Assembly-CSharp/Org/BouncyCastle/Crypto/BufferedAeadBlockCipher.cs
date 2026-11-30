namespace Org.BouncyCastle.Crypto;

public class BufferedAeadBlockCipher : BufferedCipherBase
{
	private readonly IAeadBlockCipher cipher; //Field offset: 0x10

	public virtual string AlgorithmName
	{
		 get { } //Length: 70
	}

	public BufferedAeadBlockCipher(IAeadBlockCipher cipher) { }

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
