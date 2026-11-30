namespace Org.BouncyCastle.Crypto.Digests;

public class ShakeDigest : KeccakDigest, IXof, IDigest
{

	public virtual string AlgorithmName
	{
		 get { } //Length: 71
	}

	public ShakeDigest() { }

	public ShakeDigest(int bitLength) { }

	public ShakeDigest(ShakeDigest source) { }

	private static int CheckBitLength(int bitLength) { }

	public virtual IMemoable Copy() { }

	public virtual int DoFinal(Byte[] output, int outOff) { }

	public override int DoFinal(Byte[] output, int outOff, int outLen) { }

	protected virtual int DoFinal(Byte[] output, int outOff, byte partialByte, int partialBits) { }

	protected override int DoFinal(Byte[] output, int outOff, int outLen, byte partialByte, int partialBits) { }

	public override int DoOutput(Byte[] output, int outOff, int outLen) { }

	public virtual string get_AlgorithmName() { }

}
