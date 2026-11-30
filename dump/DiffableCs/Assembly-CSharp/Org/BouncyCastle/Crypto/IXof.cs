namespace Org.BouncyCastle.Crypto;

public interface IXof : IDigest
{

	public int DoFinal(Byte[] output, int outOff, int outLen) { }

	public int DoOutput(Byte[] output, int outOff, int outLen) { }

}
