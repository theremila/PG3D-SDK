namespace Org.BouncyCastle.Crypto.Parameters;

public class MqvPrivateParameters : ICipherParameters
{
	private readonly ECPrivateKeyParameters staticPrivateKey; //Field offset: 0x10
	private readonly ECPrivateKeyParameters ephemeralPrivateKey; //Field offset: 0x18
	private readonly ECPublicKeyParameters ephemeralPublicKey; //Field offset: 0x20

	public override ECPrivateKeyParameters EphemeralPrivateKey
	{
		 get { } //Length: 5
	}

	public override ECPublicKeyParameters EphemeralPublicKey
	{
		 get { } //Length: 5
	}

	public override ECPrivateKeyParameters StaticPrivateKey
	{
		 get { } //Length: 5
	}

	public MqvPrivateParameters(ECPrivateKeyParameters staticPrivateKey, ECPrivateKeyParameters ephemeralPrivateKey) { }

	public MqvPrivateParameters(ECPrivateKeyParameters staticPrivateKey, ECPrivateKeyParameters ephemeralPrivateKey, ECPublicKeyParameters ephemeralPublicKey) { }

	public override ECPrivateKeyParameters get_EphemeralPrivateKey() { }

	public override ECPublicKeyParameters get_EphemeralPublicKey() { }

	public override ECPrivateKeyParameters get_StaticPrivateKey() { }

}
