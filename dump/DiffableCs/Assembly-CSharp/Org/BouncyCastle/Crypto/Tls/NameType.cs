namespace Org.BouncyCastle.Crypto.Tls;

public abstract class NameType
{
	public const byte host_name; //Field offset: 0x0

	protected NameType() { }

	public static bool IsValid(byte nameType) { }

}
