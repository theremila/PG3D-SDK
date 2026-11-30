namespace Org.BouncyCastle.Math.EC.Custom.Sec;

internal class SecP256R1Point : AbstractFpPoint
{

	public SecP256R1Point(ECCurve curve, ECFieldElement x, ECFieldElement y) { }

	public SecP256R1Point(ECCurve curve, ECFieldElement x, ECFieldElement y, bool withCompression) { }

	internal SecP256R1Point(ECCurve curve, ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression) { }

	public virtual ECPoint Add(ECPoint b) { }

	protected virtual ECPoint Detach() { }

	public virtual ECPoint Negate() { }

	public virtual ECPoint ThreeTimes() { }

	public virtual ECPoint Twice() { }

	public virtual ECPoint TwicePlus(ECPoint b) { }

}
