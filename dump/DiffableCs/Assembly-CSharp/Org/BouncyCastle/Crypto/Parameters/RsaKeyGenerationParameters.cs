namespace Org.BouncyCastle.Crypto.Parameters;

public class RsaKeyGenerationParameters : KeyGenerationParameters
{
	private readonly BigInteger publicExponent; //Field offset: 0x20
	private readonly int certainty; //Field offset: 0x28

	public int Certainty
	{
		 get { } //Length: 4
	}

	public BigInteger PublicExponent
	{
		 get { } //Length: 5
	}

	public RsaKeyGenerationParameters(BigInteger publicExponent, SecureRandom random, int strength, int certainty) { }

	public virtual bool Equals(object obj) { }

	public int get_Certainty() { }

	public BigInteger get_PublicExponent() { }

	public virtual int GetHashCode() { }

}
