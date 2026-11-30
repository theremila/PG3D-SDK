namespace Org.BouncyCastle.Crypto.Digests;

public abstract class LongDigest : IDigest, IMemoable
{
	internal static readonly UInt64[] K; //Field offset: 0x0
	private int MyByteLength; //Field offset: 0x10
	private Byte[] xBuf; //Field offset: 0x18
	private int xBufOff; //Field offset: 0x20
	private long byteCount1; //Field offset: 0x28
	private long byteCount2; //Field offset: 0x30
	internal ulong H1; //Field offset: 0x38
	internal ulong H2; //Field offset: 0x40
	internal ulong H3; //Field offset: 0x48
	internal ulong H4; //Field offset: 0x50
	internal ulong H5; //Field offset: 0x58
	internal ulong H6; //Field offset: 0x60
	internal ulong H7; //Field offset: 0x68
	internal ulong H8; //Field offset: 0x70
	private UInt64[] W; //Field offset: 0x78
	private int wOff; //Field offset: 0x80

	public abstract string AlgorithmName
	{
		 get { } //Length: 0
	}

	private static LongDigest() { }

	internal LongDigest() { }

	internal LongDigest(LongDigest t) { }

	private void AdjustByteCounts() { }

	public override void BlockUpdate(Byte[] input, int inOff, int length) { }

	private static ulong Ch(ulong x, ulong y, ulong z) { }

	public abstract IMemoable Copy() { }

	protected void CopyIn(LongDigest t) { }

	public abstract int DoFinal(Byte[] output, int outOff) { }

	public void Finish() { }

	public abstract string get_AlgorithmName() { }

	public override int GetByteLength() { }

	public abstract int GetDigestSize() { }

	private static ulong Maj(ulong x, ulong y, ulong z) { }

	internal void ProcessBlock() { }

	internal void ProcessLength(long lowW, long hiW) { }

	internal void ProcessWord(Byte[] input, int inOff) { }

	public override void Reset() { }

	public abstract void Reset(IMemoable t) { }

	private static ulong Sigma0(ulong x) { }

	private static ulong Sigma1(ulong x) { }

	private static ulong Sum0(ulong x) { }

	private static ulong Sum1(ulong x) { }

	public override void Update(byte input) { }

}
