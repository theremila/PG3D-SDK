namespace Org.BouncyCastle.Math.EC;

public abstract class AbstractFpPoint : ECPointBase
{

	protected private virtual bool CompressionYTilde
	{
		private get { } //Length: 60
	}

	protected AbstractFpPoint(ECCurve curve, ECFieldElement x, ECFieldElement y, bool withCompression) { }

	protected AbstractFpPoint(ECCurve curve, ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression) { }

	protected private virtual bool get_CompressionYTilde() { }

	protected virtual bool SatisfiesCurveEquation() { }

	public virtual ECPoint Subtract(ECPoint b) { }

}
