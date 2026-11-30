namespace Org.BouncyCastle.Crypto.Parameters;

public class DHKeyGenerationParameters : KeyGenerationParameters
{
	private readonly DHParameters parameters; //Field offset: 0x20

	public DHParameters Parameters
	{
		 get { } //Length: 5
	}

	public DHKeyGenerationParameters(SecureRandom random, DHParameters parameters) { }

	public DHParameters get_Parameters() { }

	internal static int GetStrength(DHParameters parameters) { }

}
