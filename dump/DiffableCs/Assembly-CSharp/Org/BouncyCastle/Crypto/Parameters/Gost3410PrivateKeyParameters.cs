namespace Org.BouncyCastle.Crypto.Parameters;

public class Gost3410PrivateKeyParameters : Gost3410KeyParameters
{
	private readonly BigInteger x; //Field offset: 0x28

	public BigInteger X
	{
		 get { } //Length: 5
	}

	public Gost3410PrivateKeyParameters(BigInteger x, Gost3410Parameters parameters) { }

	public Gost3410PrivateKeyParameters(BigInteger x, DerObjectIdentifier publicKeyParamSet) { }

	public BigInteger get_X() { }

}
