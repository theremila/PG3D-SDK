namespace Org.BouncyCastle.Crypto.Tls;

public abstract class FiniteFieldDheGroup
{
	public const byte ffdhe2432; //Field offset: 0x0
	public const byte ffdhe3072; //Field offset: 0x0
	public const byte ffdhe4096; //Field offset: 0x0
	public const byte ffdhe6144; //Field offset: 0x0
	public const byte ffdhe8192; //Field offset: 0x0

	protected FiniteFieldDheGroup() { }

	public static bool IsValid(byte group) { }

}
