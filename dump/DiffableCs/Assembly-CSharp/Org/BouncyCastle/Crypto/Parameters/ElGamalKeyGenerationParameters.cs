namespace Org.BouncyCastle.Crypto.Parameters;

public class ElGamalKeyGenerationParameters : KeyGenerationParameters
{
	private readonly ElGamalParameters parameters; //Field offset: 0x20

	public ElGamalParameters Parameters
	{
		 get { } //Length: 5
	}

	public ElGamalKeyGenerationParameters(SecureRandom random, ElGamalParameters parameters) { }

	public ElGamalParameters get_Parameters() { }

	internal static int GetStrength(ElGamalParameters parameters) { }

}
