namespace Org.BouncyCastle.Math.EC;

public abstract class AbstractF2mCurve : ECCurve
{
	private BigInteger[] si; //Field offset: 0x50

	public override bool IsKoblitz
	{
		 get { } //Length: 142
	}

	protected AbstractF2mCurve(int m, int k1, int k2, int k3) { }

	private static IFiniteField BuildField(int m, int k1, int k2, int k3) { }

	public virtual ECPoint CreatePoint(BigInteger x, BigInteger y, bool withCompression) { }

	protected virtual ECPoint DecompressPoint(int yTilde, BigInteger X1) { }

	public override bool get_IsKoblitz() { }

	internal override BigInteger[] GetSi() { }

	public static BigInteger Inverse(int m, Int32[] ks, BigInteger x) { }

	public virtual bool IsValidFieldElement(BigInteger x) { }

	private ECFieldElement SolveQuadradicEquation(ECFieldElement beta) { }

}
