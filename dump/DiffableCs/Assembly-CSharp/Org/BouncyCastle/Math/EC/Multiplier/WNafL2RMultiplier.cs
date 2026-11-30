namespace Org.BouncyCastle.Math.EC.Multiplier;

public class WNafL2RMultiplier : AbstractECMultiplier
{

	public WNafL2RMultiplier() { }

	protected override int GetWindowSize(int bits) { }

	protected virtual ECPoint MultiplyPositive(ECPoint p, BigInteger k) { }

}
