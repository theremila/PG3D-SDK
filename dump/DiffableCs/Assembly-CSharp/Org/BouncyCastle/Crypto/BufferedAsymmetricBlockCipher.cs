namespace Org.BouncyCastle.Crypto;

public class BufferedAsymmetricBlockCipher : BufferedCipherBase
{
	private readonly IAsymmetricBlockCipher cipher; //Field offset: 0x10
	private Byte[] buffer; //Field offset: 0x18
	private int bufOff; //Field offset: 0x20

	public virtual string AlgorithmName
	{
		 get { } //Length: 70
	}

	public BufferedAsymmetricBlockCipher(IAsymmetricBlockCipher cipher) { }

	public virtual Byte[] DoFinal() { }

	public virtual Byte[] DoFinal(Byte[] input, int inOff, int length) { }

	public virtual string get_AlgorithmName() { }

	public virtual int GetBlockSize() { }

	internal int GetBufferPosition() { }

	public virtual int GetOutputSize(int length) { }

	public virtual int GetUpdateOutputSize(int length) { }

	public virtual void Init(bool forEncryption, ICipherParameters parameters) { }

	public virtual Byte[] ProcessByte(byte input) { }

	public virtual Byte[] ProcessBytes(Byte[] input, int inOff, int length) { }

	public virtual void Reset() { }

}
