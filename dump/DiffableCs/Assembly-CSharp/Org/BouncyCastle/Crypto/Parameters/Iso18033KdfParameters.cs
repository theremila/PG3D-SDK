namespace Org.BouncyCastle.Crypto.Parameters;

public class Iso18033KdfParameters : IDerivationParameters
{
	private Byte[] seed; //Field offset: 0x10

	public Iso18033KdfParameters(Byte[] seed) { }

	public Byte[] GetSeed() { }

}
