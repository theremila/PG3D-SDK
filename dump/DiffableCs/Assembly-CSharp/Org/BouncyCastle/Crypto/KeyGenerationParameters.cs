namespace Org.BouncyCastle.Crypto;

public class KeyGenerationParameters
{
	private SecureRandom random; //Field offset: 0x10
	private int strength; //Field offset: 0x18

	public SecureRandom Random
	{
		 get { } //Length: 5
	}

	public int Strength
	{
		 get { } //Length: 4
	}

	public KeyGenerationParameters(SecureRandom random, int strength) { }

	public SecureRandom get_Random() { }

	public int get_Strength() { }

}
