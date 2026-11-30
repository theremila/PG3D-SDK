namespace Org.BouncyCastle.Math.EC.Multiplier;

public class FixedPointCombMultiplier : AbstractECMultiplier
{

	public FixedPointCombMultiplier() { }

	protected override int GetWidthForCombSize(int combSize) { }

	protected virtual ECPoint MultiplyPositive(ECPoint p, BigInteger k) { }

}
