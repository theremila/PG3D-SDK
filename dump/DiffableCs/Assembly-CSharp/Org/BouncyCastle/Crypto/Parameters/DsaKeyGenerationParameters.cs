namespace Org.BouncyCastle.Crypto.Parameters;

public class DsaKeyGenerationParameters : KeyGenerationParameters
{
	private readonly DsaParameters parameters; //Field offset: 0x20

	public DsaParameters Parameters
	{
		 get { } //Length: 5
	}

	public DsaKeyGenerationParameters(SecureRandom random, DsaParameters parameters) { }

	public DsaParameters get_Parameters() { }

}
