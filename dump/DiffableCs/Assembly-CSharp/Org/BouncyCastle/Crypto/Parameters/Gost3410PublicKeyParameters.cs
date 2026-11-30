namespace Org.BouncyCastle.Crypto.Parameters;

public class Gost3410PublicKeyParameters : Gost3410KeyParameters
{
	private readonly BigInteger y; //Field offset: 0x28

	public BigInteger Y
	{
		 get { } //Length: 5
	}

	public Gost3410PublicKeyParameters(BigInteger y, Gost3410Parameters parameters) { }

	public Gost3410PublicKeyParameters(BigInteger y, DerObjectIdentifier publicKeyParamSet) { }

	public BigInteger get_Y() { }

}
