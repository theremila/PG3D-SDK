namespace Org.BouncyCastle.Crypto.Prng;

public class DigestRandomGenerator : IRandomGenerator
{
	private const long CYCLE_COUNT; //Field offset: 0x0
	private long stateCounter; //Field offset: 0x10
	private long seedCounter; //Field offset: 0x18
	private IDigest digest; //Field offset: 0x20
	private Byte[] state; //Field offset: 0x28
	private Byte[] seed; //Field offset: 0x30

	public DigestRandomGenerator(IDigest digest) { }

	public override void AddSeedMaterial(Byte[] inSeed) { }

	public override void AddSeedMaterial(long rSeed) { }

	private void CycleSeed() { }

	private void DigestAddCounter(long seedVal) { }

	private void DigestDoFinal(Byte[] result) { }

	private void DigestUpdate(Byte[] inSeed) { }

	private void GenerateState() { }

	public override void NextBytes(Byte[] bytes) { }

	public override void NextBytes(Byte[] bytes, int start, int len) { }

}
