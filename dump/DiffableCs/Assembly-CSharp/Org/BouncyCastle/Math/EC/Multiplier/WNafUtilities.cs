namespace Org.BouncyCastle.Math.EC.Multiplier;

public abstract class WNafUtilities
{
	public static readonly string PRECOMP_NAME; //Field offset: 0x0
	private static readonly Int32[] DEFAULT_WINDOW_SIZE_CUTOFFS; //Field offset: 0x8
	private static readonly Byte[] EMPTY_BYTES; //Field offset: 0x10
	private static readonly Int32[] EMPTY_INTS; //Field offset: 0x18
	private static readonly ECPoint[] EMPTY_POINTS; //Field offset: 0x20

	private static WNafUtilities() { }

	protected WNafUtilities() { }

	public static Int32[] GenerateCompactNaf(BigInteger k) { }

	public static Int32[] GenerateCompactWindowNaf(int width, BigInteger k) { }

	public static Byte[] GenerateJsf(BigInteger g, BigInteger h) { }

	public static Byte[] GenerateNaf(BigInteger k) { }

	public static Byte[] GenerateWindowNaf(int width, BigInteger k) { }

	public static int GetNafWeight(BigInteger k) { }

	public static int GetWindowSize(int bits, Int32[] windowSizeCutoffs) { }

	public static int GetWindowSize(int bits) { }

	public static WNafPreCompInfo GetWNafPreCompInfo(ECPoint p) { }

	public static WNafPreCompInfo GetWNafPreCompInfo(PreCompInfo preCompInfo) { }

	public static ECPoint MapPointWithPrecomp(ECPoint p, int width, bool includeNegated, ECPointMap pointMap) { }

	public static WNafPreCompInfo Precompute(ECPoint p, int width, bool includeNegated) { }

	private static ECPoint[] ResizeTable(ECPoint[] a, int length) { }

	private static Byte[] Trim(Byte[] a, int length) { }

	private static Int32[] Trim(Int32[] a, int length) { }

}
