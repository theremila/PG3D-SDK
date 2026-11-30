namespace Org.BouncyCastle.Math.EC;

public abstract class AbstractF2mPoint : ECPointBase
{

	protected AbstractF2mPoint(ECCurve curve, ECFieldElement x, ECFieldElement y, bool withCompression) { }

	protected AbstractF2mPoint(ECCurve curve, ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression) { }

	protected virtual bool SatisfiesCurveEquation() { }

	public virtual ECPoint ScaleX(ECFieldElement scale) { }

	public virtual ECPoint ScaleY(ECFieldElement scale) { }

	public virtual ECPoint Subtract(ECPoint b) { }

	public override AbstractF2mPoint Tau() { }

	public override AbstractF2mPoint TauPow(int pow) { }

}
