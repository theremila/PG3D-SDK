namespace Org.BouncyCastle.Crypto;

public abstract class BufferedCipherBase : IBufferedCipher
{
	protected static readonly Byte[] EmptyBuffer; //Field offset: 0x0

	public abstract string AlgorithmName
	{
		 get { } //Length: 0
	}

	private static BufferedCipherBase() { }

	protected BufferedCipherBase() { }

	public override int DoFinal(Byte[] input, int inOff, int length, Byte[] output, int outOff) { }

	public override int DoFinal(Byte[] input, Byte[] output, int outOff) { }

	public override int DoFinal(Byte[] output, int outOff) { }

	public abstract Byte[] DoFinal(Byte[] input, int inOff, int length) { }

	public override Byte[] DoFinal(Byte[] input) { }

	public abstract Byte[] DoFinal() { }

	public abstract string get_AlgorithmName() { }

	public abstract int GetBlockSize() { }

	public abstract int GetOutputSize(int inputLen) { }

	public abstract int GetUpdateOutputSize(int inputLen) { }

	public abstract void Init(bool forEncryption, ICipherParameters parameters) { }

	public override int ProcessByte(byte input, Byte[] output, int outOff) { }

	public abstract Byte[] ProcessByte(byte input) { }

	public override Byte[] ProcessBytes(Byte[] input) { }

	public override int ProcessBytes(Byte[] input, int inOff, int length, Byte[] output, int outOff) { }

	public abstract Byte[] ProcessBytes(Byte[] input, int inOff, int length) { }

	public override int ProcessBytes(Byte[] input, Byte[] output, int outOff) { }

	public abstract void Reset() { }

}
