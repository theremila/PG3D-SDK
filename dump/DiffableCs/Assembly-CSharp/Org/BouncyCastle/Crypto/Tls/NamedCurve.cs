namespace Org.BouncyCastle.Crypto.Tls;

public abstract class NamedCurve
{
	public const int sect163k1; //Field offset: 0x0
	public const int brainpoolP512r1; //Field offset: 0x0
	public const int brainpoolP384r1; //Field offset: 0x0
	public const int brainpoolP256r1; //Field offset: 0x0
	public const int secp521r1; //Field offset: 0x0
	public const int secp384r1; //Field offset: 0x0
	public const int secp256r1; //Field offset: 0x0
	public const int secp256k1; //Field offset: 0x0
	public const int secp224r1; //Field offset: 0x0
	public const int secp224k1; //Field offset: 0x0
	public const int secp192r1; //Field offset: 0x0
	public const int secp192k1; //Field offset: 0x0
	public const int secp160r2; //Field offset: 0x0
	public const int secp160r1; //Field offset: 0x0
	public const int secp160k1; //Field offset: 0x0
	public const int sect571r1; //Field offset: 0x0
	public const int sect571k1; //Field offset: 0x0
	public const int sect409r1; //Field offset: 0x0
	public const int sect409k1; //Field offset: 0x0
	public const int sect283r1; //Field offset: 0x0
	public const int sect283k1; //Field offset: 0x0
	public const int sect239k1; //Field offset: 0x0
	public const int sect233r1; //Field offset: 0x0
	public const int sect233k1; //Field offset: 0x0
	public const int sect193r2; //Field offset: 0x0
	public const int sect193r1; //Field offset: 0x0
	public const int sect163r2; //Field offset: 0x0
	public const int sect163r1; //Field offset: 0x0
	public const int arbitrary_explicit_prime_curves; //Field offset: 0x0
	public const int arbitrary_explicit_char2_curves; //Field offset: 0x0

	protected NamedCurve() { }

	public static bool IsValid(int namedCurve) { }

	public static bool RefersToASpecificNamedCurve(int namedCurve) { }

}
