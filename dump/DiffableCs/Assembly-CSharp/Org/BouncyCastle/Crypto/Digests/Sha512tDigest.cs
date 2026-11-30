namespace Org.BouncyCastle.Crypto.Digests;

public class Sha512tDigest : LongDigest
{
	private const ulong A5; //Field offset: 0x0
	private readonly int digestLength; //Field offset: 0x88
	private ulong H1t; //Field offset: 0x90
	private ulong H2t; //Field offset: 0x98
	private ulong H3t; //Field offset: 0xA0
	private ulong H4t; //Field offset: 0xA8
	private ulong H5t; //Field offset: 0xB0
	private ulong H6t; //Field offset: 0xB8
	private ulong H7t; //Field offset: 0xC0
	private ulong H8t; //Field offset: 0xC8

	public virtual string AlgorithmName
	{
		 get { } //Length: 86
	}

	public Sha512tDigest(int bitLength) { }

	public Sha512tDigest(Sha512tDigest t) { }

	public virtual IMemoable Copy() { }

	public virtual int DoFinal(Byte[] output, int outOff) { }

	public virtual string get_AlgorithmName() { }

	public virtual int GetDigestSize() { }

	public virtual void Reset() { }

	public virtual void Reset(IMemoable other) { }

	private void tIvGenerate(int bitLength) { }

	private static void UInt32_To_BE(uint n, Byte[] bs, int off, int max) { }

	private static void UInt64_To_BE(ulong n, Byte[] bs, int off, int max) { }

}
