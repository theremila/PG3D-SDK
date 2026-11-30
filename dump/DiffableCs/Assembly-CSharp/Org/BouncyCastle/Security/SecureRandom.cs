namespace Org.BouncyCastle.Security;

public class SecureRandom : Random
{
	private static long counter; //Field offset: 0x0
	private static readonly SecureRandom master; //Field offset: 0x8
	private static readonly double DoubleScale; //Field offset: 0x10
	protected readonly IRandomGenerator generator; //Field offset: 0x20

	private static SecureRandom Master
	{
		private get { } //Length: 79
	}

	private static SecureRandom() { }

	public SecureRandom(IRandomGenerator generator) { }

	[Obsolete("Use GetInstance/SetSeed instead")]
	public SecureRandom(Byte[] seed) { }

	public SecureRandom() { }

	private static DigestRandomGenerator CreatePrng(string digestName, bool autoSeed) { }

	public override Byte[] GenerateSeed(int length) { }

	private static SecureRandom get_Master() { }

	public static SecureRandom GetInstance(string algorithm) { }

	public static SecureRandom GetInstance(string algorithm, bool autoSeed) { }

	public static Byte[] GetNextBytes(SecureRandom secureRandom, int length) { }

	[Obsolete("Call GenerateSeed() on a SecureRandom instance instead")]
	public static Byte[] GetSeed(int length) { }

	public virtual int Next() { }

	public virtual int Next(int maxValue) { }

	public virtual int Next(int minValue, int maxValue) { }

	public virtual void NextBytes(Byte[] buf) { }

	public override void NextBytes(Byte[] buf, int off, int len) { }

	private static long NextCounterValue() { }

	public virtual double NextDouble() { }

	public override int NextInt() { }

	public override long NextLong() { }

	public override void SetSeed(Byte[] seed) { }

	public override void SetSeed(long seed) { }

}
