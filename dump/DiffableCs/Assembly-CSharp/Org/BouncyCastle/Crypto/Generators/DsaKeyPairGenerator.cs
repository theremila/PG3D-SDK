namespace Org.BouncyCastle.Crypto.Generators;

public class DsaKeyPairGenerator : IAsymmetricCipherKeyPairGenerator
{
	private static readonly BigInteger One; //Field offset: 0x0
	private DsaKeyGenerationParameters param; //Field offset: 0x10

	private static DsaKeyPairGenerator() { }

	public DsaKeyPairGenerator() { }

	private static BigInteger CalculatePublicKey(BigInteger p, BigInteger g, BigInteger x) { }

	public override AsymmetricCipherKeyPair GenerateKeyPair() { }

	private static BigInteger GeneratePrivateKey(BigInteger q, SecureRandom random) { }

	public override void Init(KeyGenerationParameters parameters) { }

}
