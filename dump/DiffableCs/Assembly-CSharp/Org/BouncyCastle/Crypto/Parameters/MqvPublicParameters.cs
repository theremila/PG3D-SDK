namespace Org.BouncyCastle.Crypto.Parameters;

public class MqvPublicParameters : ICipherParameters
{
	private readonly ECPublicKeyParameters staticPublicKey; //Field offset: 0x10
	private readonly ECPublicKeyParameters ephemeralPublicKey; //Field offset: 0x18

	public override ECPublicKeyParameters EphemeralPublicKey
	{
		 get { } //Length: 5
	}

	public override ECPublicKeyParameters StaticPublicKey
	{
		 get { } //Length: 5
	}

	public MqvPublicParameters(ECPublicKeyParameters staticPublicKey, ECPublicKeyParameters ephemeralPublicKey) { }

	public override ECPublicKeyParameters get_EphemeralPublicKey() { }

	public override ECPublicKeyParameters get_StaticPublicKey() { }

}
