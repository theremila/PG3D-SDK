namespace Org.BouncyCastle.Crypto.Signers;

public class IsoTrailers
{
	public const int TRAILER_IMPLICIT; //Field offset: 0x0
	public const int TRAILER_RIPEMD160; //Field offset: 0x0
	public const int TRAILER_RIPEMD128; //Field offset: 0x0
	public const int TRAILER_SHA1; //Field offset: 0x0
	public const int TRAILER_SHA256; //Field offset: 0x0
	public const int TRAILER_SHA512; //Field offset: 0x0
	public const int TRAILER_SHA384; //Field offset: 0x0
	public const int TRAILER_WHIRLPOOL; //Field offset: 0x0
	public const int TRAILER_SHA224; //Field offset: 0x0
	public const int TRAILER_SHA512_224; //Field offset: 0x0
	public const int TRAILER_SHA512_256; //Field offset: 0x0
	private static readonly IDictionary trailerMap; //Field offset: 0x0

	private static IsoTrailers() { }

	public IsoTrailers() { }

	private static IDictionary CreateTrailerMap() { }

	public static int GetTrailer(IDigest digest) { }

	public static bool NoTrailerAvailable(IDigest digest) { }

}
