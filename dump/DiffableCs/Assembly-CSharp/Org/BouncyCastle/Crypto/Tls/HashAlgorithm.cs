namespace Org.BouncyCastle.Crypto.Tls;

public abstract class HashAlgorithm
{
	public const byte none; //Field offset: 0x0
	public const byte md5; //Field offset: 0x0
	public const byte sha1; //Field offset: 0x0
	public const byte sha224; //Field offset: 0x0
	public const byte sha256; //Field offset: 0x0
	public const byte sha384; //Field offset: 0x0
	public const byte sha512; //Field offset: 0x0

	protected HashAlgorithm() { }

	public static string GetName(byte hashAlgorithm) { }

	public static string GetText(byte hashAlgorithm) { }

	public static bool IsPrivate(byte hashAlgorithm) { }

}
