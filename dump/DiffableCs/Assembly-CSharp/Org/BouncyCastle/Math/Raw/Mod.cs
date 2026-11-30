namespace Org.BouncyCastle.Math.Raw;

internal abstract class Mod
{
	private static readonly SecureRandom RandomSource; //Field offset: 0x0

	private static Mod() { }

	protected Mod() { }

	public static void Add(UInt32[] p, UInt32[] x, UInt32[] y, UInt32[] z) { }

	private static int GetTrailingZeroes(uint x) { }

	private static void InversionResult(UInt32[] p, int ac, UInt32[] a, UInt32[] z) { }

	private static void InversionStep(UInt32[] p, UInt32[] u, int uLen, UInt32[] x, ref int xc) { }

	public static void Invert(UInt32[] p, UInt32[] x, UInt32[] z) { }

	public static UInt32[] Random(UInt32[] p) { }

	public static void Subtract(UInt32[] p, UInt32[] x, UInt32[] y, UInt32[] z) { }

}
