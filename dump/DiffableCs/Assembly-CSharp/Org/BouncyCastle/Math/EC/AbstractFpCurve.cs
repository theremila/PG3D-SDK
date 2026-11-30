namespace Org.BouncyCastle.Math.EC;

public abstract class AbstractFpCurve : ECCurve
{

	protected AbstractFpCurve(BigInteger q) { }

	protected virtual ECPoint DecompressPoint(int yTilde, BigInteger X1) { }

	public virtual bool IsValidFieldElement(BigInteger x) { }

}
