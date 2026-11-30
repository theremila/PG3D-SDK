namespace Org.BouncyCastle.Crypto.Digests;

public class MD5Digest : GeneralDigest
{
	private const int DigestLength; //Field offset: 0x0
	private static readonly int S11; //Field offset: 0x0
	private static readonly int S12; //Field offset: 0x4
	private static readonly int S13; //Field offset: 0x8
	private static readonly int S14; //Field offset: 0xC
	private static readonly int S21; //Field offset: 0x10
	private static readonly int S22; //Field offset: 0x14
	private static readonly int S23; //Field offset: 0x18
	private static readonly int S24; //Field offset: 0x1C
	private static readonly int S31; //Field offset: 0x20
	private static readonly int S32; //Field offset: 0x24
	private static readonly int S33; //Field offset: 0x28
	private static readonly int S34; //Field offset: 0x2C
	private static readonly int S41; //Field offset: 0x30
	private static readonly int S42; //Field offset: 0x34
	private static readonly int S43; //Field offset: 0x38
	private static readonly int S44; //Field offset: 0x3C
	private uint H1; //Field offset: 0x28
	private uint H2; //Field offset: 0x2C
	private uint H3; //Field offset: 0x30
	private uint H4; //Field offset: 0x34
	private UInt32[] X; //Field offset: 0x38
	private int xOff; //Field offset: 0x40

	public virtual string AlgorithmName
	{
		 get { } //Length: 44
	}

	private static MD5Digest() { }

	public MD5Digest() { }

	public MD5Digest(MD5Digest t) { }

	public virtual IMemoable Copy() { }

	private void CopyIn(MD5Digest t) { }

	public virtual int DoFinal(Byte[] output, int outOff) { }

	private static uint F(uint u, uint v, uint w) { }

	private static uint G(uint u, uint v, uint w) { }

	public virtual string get_AlgorithmName() { }

	public virtual int GetDigestSize() { }

	private static uint H(uint u, uint v, uint w) { }

	private static uint K(uint u, uint v, uint w) { }

	internal virtual void ProcessBlock() { }

	internal virtual void ProcessLength(long bitLength) { }

	internal virtual void ProcessWord(Byte[] input, int inOff) { }

	public virtual void Reset(IMemoable other) { }

	public virtual void Reset() { }

	private static uint RotateLeft(uint x, int n) { }

}
