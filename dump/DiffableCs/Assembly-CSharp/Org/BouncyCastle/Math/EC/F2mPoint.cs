namespace Org.BouncyCastle.Math.EC;

public class F2mPoint : AbstractF2mPoint
{

	protected private virtual bool CompressionYTilde
	{
		private get { } //Length: 261
	}

	public virtual ECFieldElement YCoord
	{
		 get { } //Length: 327
	}

	public F2mPoint(ECCurve curve, ECFieldElement x, ECFieldElement y) { }

	public F2mPoint(ECCurve curve, ECFieldElement x, ECFieldElement y, bool withCompression) { }

	internal F2mPoint(ECCurve curve, ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression) { }

	[Obsolete("Use ECCurve.Infinity property")]
	public F2mPoint(ECCurve curve) { }

	public virtual ECPoint Add(ECPoint b) { }

	protected virtual ECPoint Detach() { }

	protected private virtual bool get_CompressionYTilde() { }

	public virtual ECFieldElement get_YCoord() { }

	public virtual ECPoint Negate() { }

	public virtual ECPoint Twice() { }

	public virtual ECPoint TwicePlus(ECPoint b) { }

}
