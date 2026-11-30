namespace Org.BouncyCastle.Math.EC;

public class FpCurve : AbstractFpCurve
{
	private const int FP_DEFAULT_COORDS; //Field offset: 0x0
	protected readonly BigInteger m_q; //Field offset: 0x50
	protected readonly BigInteger m_r; //Field offset: 0x58
	protected readonly FpPoint m_infinity; //Field offset: 0x60

	public virtual int FieldSize
	{
		 get { } //Length: 29
	}

	public virtual ECPoint Infinity
	{
		 get { } //Length: 5
	}

	public override BigInteger Q
	{
		 get { } //Length: 5
	}

	public FpCurve(BigInteger q, BigInteger a, BigInteger b) { }

	public FpCurve(BigInteger q, BigInteger a, BigInteger b, BigInteger order, BigInteger cofactor) { }

	protected FpCurve(BigInteger q, BigInteger r, ECFieldElement a, ECFieldElement b) { }

	protected FpCurve(BigInteger q, BigInteger r, ECFieldElement a, ECFieldElement b, BigInteger order, BigInteger cofactor) { }

	protected virtual ECCurve CloneCurve() { }

	protected private virtual ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression) { }

	protected private virtual ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression) { }

	public virtual ECFieldElement FromBigInteger(BigInteger x) { }

	public virtual int get_FieldSize() { }

	public virtual ECPoint get_Infinity() { }

	public override BigInteger get_Q() { }

	public virtual ECPoint ImportPoint(ECPoint p) { }

	public virtual bool SupportsCoordinateSystem(int coord) { }

}
