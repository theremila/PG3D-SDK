namespace Org.BouncyCastle.Math.EC.Abc;

internal class Tnaf
{
	private static readonly BigInteger MinusOne; //Field offset: 0x0
	public const sbyte Width; //Field offset: 0x0
	public const sbyte Pow2Width; //Field offset: 0x0
	private static readonly BigInteger MinusTwo; //Field offset: 0x8
	private static readonly BigInteger MinusThree; //Field offset: 0x10
	private static readonly BigInteger Four; //Field offset: 0x18
	public static readonly ZTauElement[] Alpha0; //Field offset: 0x20
	public static readonly SByte[][] Alpha0Tnaf; //Field offset: 0x28
	public static readonly ZTauElement[] Alpha1; //Field offset: 0x30
	public static readonly SByte[][] Alpha1Tnaf; //Field offset: 0x38

	private static Tnaf() { }

	public Tnaf() { }

	public static SimpleBigDecimal ApproximateDivisionByN(BigInteger k, BigInteger s, BigInteger vm, sbyte a, int m, int c) { }

	public static BigInteger[] GetLucas(sbyte mu, int k, bool doV) { }

	public static sbyte GetMu(AbstractF2mCurve curve) { }

	public static sbyte GetMu(ECFieldElement curveA) { }

	public static sbyte GetMu(int curveA) { }

	public static AbstractF2mPoint[] GetPreComp(AbstractF2mPoint p, sbyte a) { }

	protected static int GetShiftsForCofactor(BigInteger h) { }

	public static BigInteger[] GetSi(int fieldSize, int curveA, BigInteger cofactor) { }

	public static BigInteger[] GetSi(AbstractF2mCurve curve) { }

	public static BigInteger GetTw(sbyte mu, int w) { }

	public static AbstractF2mPoint MultiplyFromTnaf(AbstractF2mPoint p, SByte[] u) { }

	public static AbstractF2mPoint MultiplyRTnaf(AbstractF2mPoint p, BigInteger k) { }

	public static AbstractF2mPoint MultiplyTnaf(AbstractF2mPoint p, ZTauElement lambda) { }

	public static SimpleBigDecimal Norm(sbyte mu, SimpleBigDecimal u, SimpleBigDecimal v) { }

	public static BigInteger Norm(sbyte mu, ZTauElement lambda) { }

	public static ZTauElement PartModReduction(BigInteger k, int m, sbyte a, BigInteger[] s, sbyte mu, sbyte c) { }

	public static ZTauElement Round(SimpleBigDecimal lambda0, SimpleBigDecimal lambda1, sbyte mu) { }

	public static AbstractF2mPoint Tau(AbstractF2mPoint p) { }

	public static SByte[] TauAdicNaf(sbyte mu, ZTauElement lambda) { }

	public static SByte[] TauAdicWNaf(sbyte mu, ZTauElement lambda, sbyte width, BigInteger pow2w, BigInteger tw, ZTauElement[] alpha) { }

}
