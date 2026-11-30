namespace Org.BouncyCastle.Crypto.Digests;

public abstract class GeneralDigest : IDigest, IMemoable
{
	private const int BYTE_LENGTH; //Field offset: 0x0
	private Byte[] xBuf; //Field offset: 0x10
	private int xBufOff; //Field offset: 0x18
	private long byteCount; //Field offset: 0x20

	public abstract string AlgorithmName
	{
		 get { } //Length: 0
	}

	internal GeneralDigest() { }

	internal GeneralDigest(GeneralDigest t) { }

	public override void BlockUpdate(Byte[] input, int inOff, int length) { }

	public abstract IMemoable Copy() { }

	protected void CopyIn(GeneralDigest t) { }

	public abstract int DoFinal(Byte[] output, int outOff) { }

	public void Finish() { }

	public abstract string get_AlgorithmName() { }

	public override int GetByteLength() { }

	public abstract int GetDigestSize() { }

	internal abstract void ProcessBlock() { }

	internal abstract void ProcessLength(long bitLength) { }

	internal abstract void ProcessWord(Byte[] input, int inOff) { }

	public override void Reset() { }

	public abstract void Reset(IMemoable t) { }

	public override void Update(byte input) { }

}
