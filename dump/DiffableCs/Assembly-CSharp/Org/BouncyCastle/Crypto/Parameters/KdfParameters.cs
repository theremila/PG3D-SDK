namespace Org.BouncyCastle.Crypto.Parameters;

public class KdfParameters : IDerivationParameters
{
	private Byte[] iv; //Field offset: 0x10
	private Byte[] shared; //Field offset: 0x18

	public KdfParameters(Byte[] shared, Byte[] iv) { }

	public Byte[] GetIV() { }

	public Byte[] GetSharedSecret() { }

}
