namespace Org.BouncyCastle.Crypto.Generators;

internal class DHKeyGeneratorHelper
{
	internal static readonly DHKeyGeneratorHelper Instance; //Field offset: 0x0

	private static DHKeyGeneratorHelper() { }

	private DHKeyGeneratorHelper() { }

	internal BigInteger CalculatePrivate(DHParameters dhParams, SecureRandom random) { }

	internal BigInteger CalculatePublic(DHParameters dhParams, BigInteger x) { }

}
