namespace Org.BouncyCastle.Crypto;

public interface IAsymmetricCipherKeyPairGenerator
{

	public AsymmetricCipherKeyPair GenerateKeyPair() { }

	public void Init(KeyGenerationParameters parameters) { }

}
