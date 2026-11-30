namespace Org.BouncyCastle.Math.EC.Multiplier;

public class WTauNafMultiplier : AbstractECMultiplier
{
	internal static readonly string PRECOMP_NAME; //Field offset: 0x0

	private static WTauNafMultiplier() { }

	public WTauNafMultiplier() { }

	private static AbstractF2mPoint MultiplyFromWTnaf(AbstractF2mPoint p, SByte[] u, PreCompInfo preCompInfo) { }

	protected virtual ECPoint MultiplyPositive(ECPoint point, BigInteger k) { }

	private AbstractF2mPoint MultiplyWTnaf(AbstractF2mPoint p, ZTauElement lambda, PreCompInfo preCompInfo, sbyte a, sbyte mu) { }

}
