namespace Org.BouncyCastle.Crypto.Tls;

public class ServerDHParams
{
	protected readonly DHPublicKeyParameters mPublicKey; //Field offset: 0x10

	public override DHPublicKeyParameters PublicKey
	{
		 get { } //Length: 5
	}

	public ServerDHParams(DHPublicKeyParameters publicKey) { }

	public override void Encode(Stream output) { }

	public override DHPublicKeyParameters get_PublicKey() { }

	public static ServerDHParams Parse(Stream input) { }

}
