namespace Org.BouncyCastle.Math.EC;

public class ECAlgorithms
{

	public ECAlgorithms() { }

	internal static ECPoint ImplShamirsTrickJsf(ECPoint P, BigInteger k, ECPoint Q, BigInteger l) { }

	private static ECPoint ImplShamirsTrickWNaf(ECPoint[] preCompP, ECPoint[] preCompNegP, Byte[] wnafP, ECPoint[] preCompQ, ECPoint[] preCompNegQ, Byte[] wnafQ) { }

	internal static ECPoint ImplShamirsTrickWNaf(ECPoint P, BigInteger k, ECPointMap pointMapQ, BigInteger l) { }

	internal static ECPoint ImplShamirsTrickWNaf(ECPoint P, BigInteger k, ECPoint Q, BigInteger l) { }

	internal static ECPoint ImplSumOfMultiplies(ECPoint[] ps, ECPointMap pointMap, BigInteger[] ks) { }

	internal static ECPoint ImplSumOfMultiplies(ECPoint[] ps, BigInteger[] ks) { }

	private static ECPoint ImplSumOfMultiplies(Boolean[] negs, WNafPreCompInfo[] infos, Byte[][] wnafs) { }

	internal static ECPoint ImplSumOfMultipliesGlv(ECPoint[] ps, BigInteger[] ks, GlvEndomorphism glvEndomorphism) { }

	public static ECPoint ImportPoint(ECCurve c, ECPoint p) { }

	public static bool IsF2mCurve(ECCurve c) { }

	public static bool IsF2mField(IFiniteField field) { }

	public static bool IsFpCurve(ECCurve c) { }

	public static bool IsFpField(IFiniteField field) { }

	public static void MontgomeryTrick(ECFieldElement[] zs, int off, int len) { }

	public static void MontgomeryTrick(ECFieldElement[] zs, int off, int len, ECFieldElement scale) { }

	public static ECPoint ReferenceMultiply(ECPoint p, BigInteger k) { }

	public static ECPoint ShamirsTrick(ECPoint P, BigInteger k, ECPoint Q, BigInteger l) { }

	public static ECPoint SumOfMultiplies(ECPoint[] ps, BigInteger[] ks) { }

	public static ECPoint SumOfTwoMultiplies(ECPoint P, BigInteger a, ECPoint Q, BigInteger b) { }

	public static ECPoint ValidatePoint(ECPoint p) { }

}
