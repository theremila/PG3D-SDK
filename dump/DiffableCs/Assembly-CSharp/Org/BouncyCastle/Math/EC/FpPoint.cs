namespace Org.BouncyCastle.Math.EC;

public class FpPoint : AbstractFpPoint
{

	public FpPoint(ECCurve curve, ECFieldElement x, ECFieldElement y) { }

	public FpPoint(ECCurve curve, ECFieldElement x, ECFieldElement y, bool withCompression) { }

	internal FpPoint(ECCurve curve, ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression) { }

	public virtual ECPoint Add(ECPoint b) { }

	protected override ECFieldElement CalculateJacobianModifiedW(ECFieldElement Z, ECFieldElement ZSquared) { }

	protected virtual ECPoint Detach() { }

	protected override ECFieldElement DoubleProductFromSquares(ECFieldElement a, ECFieldElement b, ECFieldElement aSquared, ECFieldElement bSquared) { }

	protected override ECFieldElement Eight(ECFieldElement x) { }

	protected override ECFieldElement Four(ECFieldElement x) { }

	protected override ECFieldElement GetJacobianModifiedW() { }

	public virtual ECFieldElement GetZCoord(int index) { }

	public virtual ECPoint Negate() { }

	protected override ECFieldElement Three(ECFieldElement x) { }

	public virtual ECPoint ThreeTimes() { }

	public virtual ECPoint TimesPow2(int e) { }

	public virtual ECPoint Twice() { }

	protected override FpPoint TwiceJacobianModified(bool calculateW) { }

	public virtual ECPoint TwicePlus(ECPoint b) { }

	protected override ECFieldElement Two(ECFieldElement x) { }

}
