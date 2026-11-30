namespace Org.BouncyCastle.Crypto.Engines;

public sealed class SerpentEngine : SerpentEngineBase
{

	public SerpentEngine() { }

	protected virtual void DecryptBlock(Byte[] input, int inOff, Byte[] output, int outOff) { }

	protected virtual void EncryptBlock(Byte[] input, int inOff, Byte[] output, int outOff) { }

	protected virtual Int32[] MakeWorkingKey(Byte[] key) { }

}
