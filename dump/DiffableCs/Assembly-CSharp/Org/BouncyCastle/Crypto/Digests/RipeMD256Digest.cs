namespace Org.BouncyCastle.Crypto.Digests;

public class RipeMD256Digest : GeneralDigest
{
	private const int DigestLength; //Field offset: 0x0
	private int H0; //Field offset: 0x28
	private int H1; //Field offset: 0x2C
	private int H2; //Field offset: 0x30
	private int H3; //Field offset: 0x34
	private int H4; //Field offset: 0x38
	private int H5; //Field offset: 0x3C
	private int H6; //Field offset: 0x40
	private int H7; //Field offset: 0x44
	private Int32[] X; //Field offset: 0x48
	private int xOff; //Field offset: 0x50

	public virtual string AlgorithmName
	{
		 get { } //Length: 44
	}

	public RipeMD256Digest() { }

	public RipeMD256Digest(RipeMD256Digest t) { }

	public virtual IMemoable Copy() { }

	private void CopyIn(RipeMD256Digest t) { }

	public virtual int DoFinal(Byte[] output, int outOff) { }

	private int F1(int x, int y, int z) { }

	private int F1(int a, int b, int c, int d, int x, int s) { }

	private int F2(int x, int y, int z) { }

	private int F2(int a, int b, int c, int d, int x, int s) { }

	private int F3(int a, int b, int c, int d, int x, int s) { }

	private int F3(int x, int y, int z) { }

	private int F4(int a, int b, int c, int d, int x, int s) { }

	private int F4(int x, int y, int z) { }

	private int FF1(int a, int b, int c, int d, int x, int s) { }

	private int FF2(int a, int b, int c, int d, int x, int s) { }

	private int FF3(int a, int b, int c, int d, int x, int s) { }

	private int FF4(int a, int b, int c, int d, int x, int s) { }

	public virtual string get_AlgorithmName() { }

	public virtual int GetDigestSize() { }

	internal virtual void ProcessBlock() { }

	internal virtual void ProcessLength(long bitLength) { }

	internal virtual void ProcessWord(Byte[] input, int inOff) { }

	public virtual void Reset() { }

	public virtual void Reset(IMemoable other) { }

	private int RL(int x, int n) { }

	private void UnpackWord(int word, Byte[] outBytes, int outOff) { }

}
