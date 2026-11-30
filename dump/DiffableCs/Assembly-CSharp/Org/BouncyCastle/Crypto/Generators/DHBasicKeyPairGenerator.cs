namespace Org.BouncyCastle.Crypto.Generators;

public class DHBasicKeyPairGenerator : IAsymmetricCipherKeyPairGenerator
{
	private DHKeyGenerationParameters param; //Field offset: 0x10

	public DHBasicKeyPairGenerator() { }

	public override AsymmetricCipherKeyPair GenerateKeyPair() { }

	public override void Init(KeyGenerationParameters parameters) { }

}
