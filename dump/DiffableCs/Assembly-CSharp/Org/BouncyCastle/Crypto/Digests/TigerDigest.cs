namespace Org.BouncyCastle.Crypto.Digests;

public class TigerDigest : IDigest, IMemoable
{
	private const int MyByteLength; //Field offset: 0x0
	private static readonly Int64[] t1; //Field offset: 0x0
	private const int DigestLength; //Field offset: 0x0
	private static readonly Int64[] t2; //Field offset: 0x8
	private static readonly Int64[] t3; //Field offset: 0x10
	private static readonly Int64[] t4; //Field offset: 0x18
	private long a; //Field offset: 0x10
	private long b; //Field offset: 0x18
	private long c; //Field offset: 0x20
	private long byteCount; //Field offset: 0x28
	private Byte[] Buffer; //Field offset: 0x30
	private int bOff; //Field offset: 0x38
	private Int64[] x; //Field offset: 0x40
	private int xOff; //Field offset: 0x48

	public override string AlgorithmName
	{
		 get { } //Length: 44
	}

	private static TigerDigest() { }

	public TigerDigest() { }

	public TigerDigest(TigerDigest t) { }

	public override void BlockUpdate(Byte[] input, int inOff, int length) { }

	public override IMemoable Copy() { }

	public override int DoFinal(Byte[] output, int outOff) { }

	private void Finish() { }

	public override string get_AlgorithmName() { }

	public override int GetByteLength() { }

	public override int GetDigestSize() { }

	private void KeySchedule() { }

	private void ProcessBlock() { }

	private void ProcessLength(long bitLength) { }

	private void ProcessWord(Byte[] b, int off) { }

	public override void Reset() { }

	public override void Reset(IMemoable other) { }

	private void RoundABC(long x, long mul) { }

	private void RoundBCA(long x, long mul) { }

	private void RoundCAB(long x, long mul) { }

	private void UnpackWord(long r, Byte[] output, int outOff) { }

	public override void Update(byte input) { }

}
