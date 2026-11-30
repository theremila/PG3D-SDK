namespace Org.BouncyCastle.Crypto.Parameters;

public class KeyParameter : ICipherParameters
{
	private readonly Byte[] key; //Field offset: 0x10

	public KeyParameter(Byte[] key) { }

	public KeyParameter(Byte[] key, int keyOff, int keyLen) { }

	public Byte[] GetKey() { }

}
