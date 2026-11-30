namespace Org.BouncyCastle.Crypto.Digests;

public class Sha384Digest : LongDigest
{
	private const int DigestLength; //Field offset: 0x0

	public virtual string AlgorithmName
	{
		 get { } //Length: 44
	}

	public Sha384Digest() { }

	public Sha384Digest(Sha384Digest t) { }

	public virtual IMemoable Copy() { }

	public virtual int DoFinal(Byte[] output, int outOff) { }

	public virtual string get_AlgorithmName() { }

	public virtual int GetDigestSize() { }

	public virtual void Reset() { }

	public virtual void Reset(IMemoable other) { }

}
