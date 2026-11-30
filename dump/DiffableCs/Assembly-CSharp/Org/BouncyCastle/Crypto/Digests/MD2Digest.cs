namespace Org.BouncyCastle.Crypto.Digests;

public class MD2Digest : IDigest, IMemoable
{
	private const int DigestLength; //Field offset: 0x0
	private const int BYTE_LENGTH; //Field offset: 0x0
	private static readonly Byte[] S; //Field offset: 0x0
	private Byte[] X; //Field offset: 0x10
	private int xOff; //Field offset: 0x18
	private Byte[] M; //Field offset: 0x20
	private int mOff; //Field offset: 0x28
	private Byte[] C; //Field offset: 0x30
	private int COff; //Field offset: 0x38

	public override string AlgorithmName
	{
		 get { } //Length: 44
	}

	private static MD2Digest() { }

	public MD2Digest() { }

	public MD2Digest(MD2Digest t) { }

	public override void BlockUpdate(Byte[] input, int inOff, int length) { }

	public override IMemoable Copy() { }

	private void CopyIn(MD2Digest t) { }

	public override int DoFinal(Byte[] output, int outOff) { }

	public override string get_AlgorithmName() { }

	public override int GetByteLength() { }

	public override int GetDigestSize() { }

	internal void ProcessBlock(Byte[] m) { }

	internal void ProcessChecksum(Byte[] m) { }

	public override void Reset() { }

	public override void Reset(IMemoable other) { }

	public override void Update(byte input) { }

}
