namespace Org.BouncyCastle.Crypto;

public class BufferedIesCipher : BufferedCipherBase
{
	private readonly IesEngine engine; //Field offset: 0x10
	private bool forEncryption; //Field offset: 0x18
	private MemoryStream buffer; //Field offset: 0x20

	public virtual string AlgorithmName
	{
		 get { } //Length: 44
	}

	public BufferedIesCipher(IesEngine engine) { }

	public virtual Byte[] DoFinal() { }

	public virtual Byte[] DoFinal(Byte[] input, int inOff, int length) { }

	public virtual string get_AlgorithmName() { }

	public virtual int GetBlockSize() { }

	public virtual int GetOutputSize(int inputLen) { }

	public virtual int GetUpdateOutputSize(int inputLen) { }

	public virtual void Init(bool forEncryption, ICipherParameters parameters) { }

	public virtual Byte[] ProcessByte(byte input) { }

	public virtual Byte[] ProcessBytes(Byte[] input, int inOff, int length) { }

	public virtual void Reset() { }

}
