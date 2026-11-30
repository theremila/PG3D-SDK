namespace Org.BouncyCastle.Crypto.Prng;

public interface IRandomGenerator
{

	public void AddSeedMaterial(Byte[] seed) { }

	public void AddSeedMaterial(long seed) { }

	public void NextBytes(Byte[] bytes) { }

	public void NextBytes(Byte[] bytes, int start, int len) { }

}
