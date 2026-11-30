namespace Org.BouncyCastle.Crypto.Generators;

public class DHKeyPairGenerator : IAsymmetricCipherKeyPairGenerator
{
	private DHKeyGenerationParameters param; //Field offset: 0x10

	public DHKeyPairGenerator() { }

	public override AsymmetricCipherKeyPair GenerateKeyPair() { }

	public override void Init(KeyGenerationParameters parameters) { }

}
