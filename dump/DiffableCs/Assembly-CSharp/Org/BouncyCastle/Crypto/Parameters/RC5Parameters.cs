namespace Org.BouncyCastle.Crypto.Parameters;

public class RC5Parameters : KeyParameter
{
	private readonly int rounds; //Field offset: 0x18

	public int Rounds
	{
		 get { } //Length: 4
	}

	public RC5Parameters(Byte[] key, int rounds) { }

	public int get_Rounds() { }

}
