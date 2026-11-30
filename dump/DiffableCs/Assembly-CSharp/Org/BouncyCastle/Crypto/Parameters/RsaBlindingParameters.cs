namespace Org.BouncyCastle.Crypto.Parameters;

public class RsaBlindingParameters : ICipherParameters
{
	private readonly RsaKeyParameters publicKey; //Field offset: 0x10
	private readonly BigInteger blindingFactor; //Field offset: 0x18

	public BigInteger BlindingFactor
	{
		 get { } //Length: 5
	}

	public RsaKeyParameters PublicKey
	{
		 get { } //Length: 5
	}

	public RsaBlindingParameters(RsaKeyParameters publicKey, BigInteger blindingFactor) { }

	public BigInteger get_BlindingFactor() { }

	public RsaKeyParameters get_PublicKey() { }

}
