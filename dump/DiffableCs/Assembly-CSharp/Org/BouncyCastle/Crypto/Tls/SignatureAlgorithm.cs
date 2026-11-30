namespace Org.BouncyCastle.Crypto.Tls;

public abstract class SignatureAlgorithm
{
	public const byte anonymous; //Field offset: 0x0
	public const byte rsa; //Field offset: 0x0
	public const byte dsa; //Field offset: 0x0
	public const byte ecdsa; //Field offset: 0x0

	protected SignatureAlgorithm() { }

}
