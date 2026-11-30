namespace Org.BouncyCastle.Crypto.Digests;

public class Sha224Digest : GeneralDigest
{
	private const int DigestLength; //Field offset: 0x0
	internal static readonly UInt32[] K; //Field offset: 0x0
	private uint H1; //Field offset: 0x28
	private uint H2; //Field offset: 0x2C
	private uint H3; //Field offset: 0x30
	private uint H4; //Field offset: 0x34
	private uint H5; //Field offset: 0x38
	private uint H6; //Field offset: 0x3C
	private uint H7; //Field offset: 0x40
	private uint H8; //Field offset: 0x44
	private UInt32[] X; //Field offset: 0x48
	private int xOff; //Field offset: 0x50

	public virtual string AlgorithmName
	{
		 get { } //Length: 44
	}

	private static Sha224Digest() { }

	public Sha224Digest() { }

	public Sha224Digest(Sha224Digest t) { }

	private static uint Ch(uint x, uint y, uint z) { }

	public virtual IMemoable Copy() { }

	private void CopyIn(Sha224Digest t) { }

	public virtual int DoFinal(Byte[] output, int outOff) { }

	public virtual string get_AlgorithmName() { }

	public virtual int GetDigestSize() { }

	private static uint Maj(uint x, uint y, uint z) { }

	internal virtual void ProcessBlock() { }

	internal virtual void ProcessLength(long bitLength) { }

	internal virtual void ProcessWord(Byte[] input, int inOff) { }

	public virtual void Reset() { }

	public virtual void Reset(IMemoable other) { }

	private static uint Sum0(uint x) { }

	private static uint Sum1(uint x) { }

	private static uint Theta0(uint x) { }

	private static uint Theta1(uint x) { }

}
