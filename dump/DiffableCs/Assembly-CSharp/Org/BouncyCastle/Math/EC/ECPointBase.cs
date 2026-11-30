namespace Org.BouncyCastle.Math.EC;

public abstract class ECPointBase : ECPoint
{

	protected private ECPointBase(ECCurve curve, ECFieldElement x, ECFieldElement y, bool withCompression) { }

	protected private ECPointBase(ECCurve curve, ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression) { }

	public virtual Byte[] GetEncoded(bool compressed) { }

	public virtual ECPoint Multiply(BigInteger k) { }

}
