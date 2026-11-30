namespace Org.BouncyCastle.Math.EC.Custom.Sec;

internal class SecP160R1Point : AbstractFpPoint
{

	public SecP160R1Point(ECCurve curve, ECFieldElement x, ECFieldElement y) { }

	public SecP160R1Point(ECCurve curve, ECFieldElement x, ECFieldElement y, bool withCompression) { }

	internal SecP160R1Point(ECCurve curve, ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression) { }

	public virtual ECPoint Add(ECPoint b) { }

	protected virtual ECPoint Detach() { }

	public virtual ECPoint Negate() { }

	public virtual ECPoint ThreeTimes() { }

	public virtual ECPoint Twice() { }

	public virtual ECPoint TwicePlus(ECPoint b) { }

}
