namespace Org.BouncyCastle.Crypto.Digests;

public class Sha3Digest : KeccakDigest
{

	public virtual string AlgorithmName
	{
		 get { } //Length: 71
	}

	public Sha3Digest() { }

	public Sha3Digest(int bitLength) { }

	public Sha3Digest(Sha3Digest source) { }

	private static int CheckBitLength(int bitLength) { }

	public virtual IMemoable Copy() { }

	public virtual int DoFinal(Byte[] output, int outOff) { }

	protected virtual int DoFinal(Byte[] output, int outOff, byte partialByte, int partialBits) { }

	public virtual string get_AlgorithmName() { }

}
