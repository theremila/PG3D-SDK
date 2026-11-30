namespace Org.BouncyCastle.Math.EC.Multiplier;

public class FixedPointUtilities
{
	public static readonly string PRECOMP_NAME; //Field offset: 0x0

	private static FixedPointUtilities() { }

	public FixedPointUtilities() { }

	public static int GetCombSize(ECCurve c) { }

	public static FixedPointPreCompInfo GetFixedPointPreCompInfo(PreCompInfo preCompInfo) { }

	public static FixedPointPreCompInfo Precompute(ECPoint p, int minWidth) { }

}
