namespace Org.BouncyCastle.Crypto.Digests;

public class NullDigest : IDigest
{
	private readonly MemoryStream bOut; //Field offset: 0x10

	public override string AlgorithmName
	{
		 get { } //Length: 44
	}

	public NullDigest() { }

	public override void BlockUpdate(Byte[] inBytes, int inOff, int len) { }

	public override int DoFinal(Byte[] outBytes, int outOff) { }

	public override string get_AlgorithmName() { }

	public override int GetByteLength() { }

	public override int GetDigestSize() { }

	public override void Reset() { }

	public override void Update(byte b) { }

}
