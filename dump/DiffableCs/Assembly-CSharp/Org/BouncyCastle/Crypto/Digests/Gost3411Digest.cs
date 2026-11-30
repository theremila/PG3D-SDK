namespace Org.BouncyCastle.Crypto.Digests;

public class Gost3411Digest : IDigest, IMemoable
{
	private const int DIGEST_LENGTH; //Field offset: 0x0
	private static readonly Byte[] C2; //Field offset: 0x0
	private Byte[] H; //Field offset: 0x10
	private Byte[] L; //Field offset: 0x18
	private Byte[] M; //Field offset: 0x20
	private Byte[] Sum; //Field offset: 0x28
	private Byte[][] C; //Field offset: 0x30
	private Byte[] xBuf; //Field offset: 0x38
	private int xBufOff; //Field offset: 0x40
	private ulong byteCount; //Field offset: 0x48
	private readonly IBlockCipher cipher; //Field offset: 0x50
	private Byte[] sBox; //Field offset: 0x58
	private Byte[] K; //Field offset: 0x60
	private Byte[] a; //Field offset: 0x68
	internal Int16[] wS; //Field offset: 0x70
	internal Int16[] w_S; //Field offset: 0x78
	internal Byte[] S; //Field offset: 0x80
	internal Byte[] U; //Field offset: 0x88
	internal Byte[] V; //Field offset: 0x90
	internal Byte[] W; //Field offset: 0x98

	public override string AlgorithmName
	{
		 get { } //Length: 44
	}

	private static Gost3411Digest() { }

	public Gost3411Digest() { }

	public Gost3411Digest(Byte[] sBoxParam) { }

	public Gost3411Digest(Gost3411Digest t) { }

	private Byte[] A(Byte[] input) { }

	public override void BlockUpdate(Byte[] input, int inOff, int length) { }

	public override IMemoable Copy() { }

	private static void cpyBytesToShort(Byte[] S, Int16[] wS) { }

	private static void cpyShortToBytes(Int16[] wS, Byte[] S) { }

	public override int DoFinal(Byte[] output, int outOff) { }

	private void E(Byte[] key, Byte[] s, int sOff, Byte[] input, int inOff) { }

	private void finish() { }

	private void fw(Byte[] input) { }

	public override string get_AlgorithmName() { }

	public override int GetByteLength() { }

	public override int GetDigestSize() { }

	private static Byte[][] MakeC() { }

	private Byte[] P(Byte[] input) { }

	private void processBlock(Byte[] input, int inOff) { }

	public override void Reset(IMemoable other) { }

	public override void Reset() { }

	private void sumByteArray(Byte[] input) { }

	public override void Update(byte input) { }

}
