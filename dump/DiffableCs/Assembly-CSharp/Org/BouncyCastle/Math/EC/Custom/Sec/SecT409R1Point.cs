namespace Org.BouncyCastle.Math.EC.Custom.Sec;

internal class SecT409R1Point : AbstractF2mPoint
{

	protected private virtual bool CompressionYTilde
	{
		private get { } //Length: 136
	}

	public virtual ECFieldElement YCoord
	{
		 get { } //Length: 265
	}

	public SecT409R1Point(ECCurve curve, ECFieldElement x, ECFieldElement y) { }

	public SecT409R1Point(ECCurve curve, ECFieldElement x, ECFieldElement y, bool withCompression) { }

	internal SecT409R1Point(ECCurve curve, ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression) { }

	public virtual ECPoint Add(ECPoint b) { }

	protected virtual ECPoint Detach() { }

	protected private virtual bool get_CompressionYTilde() { }

	public virtual ECFieldElement get_YCoord() { }

	public virtual ECPoint Negate() { }

	public virtual ECPoint Twice() { }

	public virtual ECPoint TwicePlus(ECPoint b) { }

}
