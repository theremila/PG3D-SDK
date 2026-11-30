namespace Org.BouncyCastle.Math.EC.Custom.Djb;

internal class Curve25519Point : AbstractFpPoint
{

	public Curve25519Point(ECCurve curve, ECFieldElement x, ECFieldElement y) { }

	public Curve25519Point(ECCurve curve, ECFieldElement x, ECFieldElement y, bool withCompression) { }

	internal Curve25519Point(ECCurve curve, ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression) { }

	public virtual ECPoint Add(ECPoint b) { }

	protected override Curve25519FieldElement CalculateJacobianModifiedW(Curve25519FieldElement Z, UInt32[] ZSquared) { }

	protected virtual ECPoint Detach() { }

	protected override Curve25519FieldElement GetJacobianModifiedW() { }

	public virtual ECFieldElement GetZCoord(int index) { }

	public virtual ECPoint Negate() { }

	public virtual ECPoint ThreeTimes() { }

	public virtual ECPoint Twice() { }

	protected override Curve25519Point TwiceJacobianModified(bool calculateW) { }

	public virtual ECPoint TwicePlus(ECPoint b) { }

}
