namespace Org.BouncyCastle.Crypto.Prng;

public class CryptoApiRandomGenerator : IRandomGenerator
{
	private readonly RandomNumberGenerator rndProv; //Field offset: 0x10

	public CryptoApiRandomGenerator() { }

	public CryptoApiRandomGenerator(RandomNumberGenerator rng) { }

	public override void AddSeedMaterial(Byte[] seed) { }

	public override void AddSeedMaterial(long seed) { }

	public override void NextBytes(Byte[] bytes) { }

	public override void NextBytes(Byte[] bytes, int start, int len) { }

}
