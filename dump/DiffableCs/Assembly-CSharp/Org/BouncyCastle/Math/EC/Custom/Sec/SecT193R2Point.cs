namespace Org.BouncyCastle.Math.EC.Custom.Sec;

internal class SecT193R2Point : AbstractF2mPoint
{

	protected private virtual bool CompressionYTilde
	{
		private get { } //Length: 136
	}

	public virtual ECFieldElement YCoord
	{
		 get { } //Length: 265
	}

	public SecT193R2Point(ECCurve curve, ECFieldElement x, ECFieldElement y) { }

	public SecT193R2Point(ECCurve curve, ECFieldElement x, ECFieldElement y, bool withCompression) { }

	internal SecT193R2Point(ECCurve curve, ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression) { }

	public virtual ECPoint Add(ECPoint b) { }

	protected virtual ECPoint Detach() { }

	protected private virtual bool get_CompressionYTilde() { }

	public virtual ECFieldElement get_YCoord() { }

	public virtual ECPoint Negate() { }

	public virtual ECPoint Twice() { }

	public virtual ECPoint TwicePlus(ECPoint b) { }

}
