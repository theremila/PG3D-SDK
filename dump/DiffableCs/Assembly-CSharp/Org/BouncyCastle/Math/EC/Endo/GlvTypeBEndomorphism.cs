namespace Org.BouncyCastle.Math.EC.Endo;

public class GlvTypeBEndomorphism : GlvEndomorphism, ECEndomorphism
{
	protected readonly ECCurve m_curve; //Field offset: 0x10
	protected readonly GlvTypeBParameters m_parameters; //Field offset: 0x18
	protected readonly ECPointMap m_pointMap; //Field offset: 0x20

	public override bool HasEfficientPointMap
	{
		 get { } //Length: 3
	}

	public override ECPointMap PointMap
	{
		 get { } //Length: 5
	}

	public GlvTypeBEndomorphism(ECCurve curve, GlvTypeBParameters parameters) { }

	protected override BigInteger CalculateB(BigInteger k, BigInteger g, int t) { }

	public override BigInteger[] DecomposeScalar(BigInteger k) { }

	public override bool get_HasEfficientPointMap() { }

	public override ECPointMap get_PointMap() { }

}
