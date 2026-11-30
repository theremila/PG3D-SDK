namespace Org.BouncyCastle.Asn1.Iana;

public abstract class IanaObjectIdentifiers
{
	public static readonly DerObjectIdentifier IsakmpOakley; //Field offset: 0x0
	public static readonly DerObjectIdentifier HmacMD5; //Field offset: 0x8
	public static readonly DerObjectIdentifier HmacSha1; //Field offset: 0x10
	public static readonly DerObjectIdentifier HmacTiger; //Field offset: 0x18
	public static readonly DerObjectIdentifier HmacRipeMD160; //Field offset: 0x20

	private static IanaObjectIdentifiers() { }

	protected IanaObjectIdentifiers() { }

}
