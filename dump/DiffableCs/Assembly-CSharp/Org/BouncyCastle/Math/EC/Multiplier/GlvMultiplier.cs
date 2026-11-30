namespace Org.BouncyCastle.Math.EC.Multiplier;

public class GlvMultiplier : AbstractECMultiplier
{
	protected readonly ECCurve curve; //Field offset: 0x10
	protected readonly GlvEndomorphism glvEndomorphism; //Field offset: 0x18

	public GlvMultiplier(ECCurve curve, GlvEndomorphism glvEndomorphism) { }

	protected virtual ECPoint MultiplyPositive(ECPoint p, BigInteger k) { }

}
