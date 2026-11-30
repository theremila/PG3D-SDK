namespace Org.BouncyCastle.Crypto.Generators;

internal class DHParametersHelper
{
	private static readonly BigInteger Six; //Field offset: 0x0
	private static readonly Int32[][] primeLists; //Field offset: 0x8
	private static readonly Int32[] primeProducts; //Field offset: 0x10
	private static readonly BigInteger[] BigPrimeProducts; //Field offset: 0x18

	private static DHParametersHelper() { }

	public DHParametersHelper() { }

	private static BigInteger[] ConstructBigPrimeProducts(Int32[] primeProducts) { }

	internal static BigInteger[] GenerateSafePrimes(int size, int certainty, SecureRandom random) { }

	internal static BigInteger SelectGenerator(BigInteger p, BigInteger q, SecureRandom random) { }

}
