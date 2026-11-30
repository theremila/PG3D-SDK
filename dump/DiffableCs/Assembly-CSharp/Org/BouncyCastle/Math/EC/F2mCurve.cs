namespace Org.BouncyCastle.Math.EC;

public class F2mCurve : AbstractF2mCurve
{
	private const int F2M_DEFAULT_COORDS; //Field offset: 0x0
	private readonly int m; //Field offset: 0x58
	private readonly int k1; //Field offset: 0x5C
	private readonly int k2; //Field offset: 0x60
	private readonly int k3; //Field offset: 0x64
	protected readonly F2mPoint m_infinity; //Field offset: 0x68

	public virtual int FieldSize
	{
		 get { } //Length: 4
	}

	[Obsolete("Use 'Cofactor' property instead")]
	public BigInteger H
	{
		 get { } //Length: 5
	}

	public virtual ECPoint Infinity
	{
		 get { } //Length: 5
	}

	public int K1
	{
		 get { } //Length: 4
	}

	public int K2
	{
		 get { } //Length: 4
	}

	public int K3
	{
		 get { } //Length: 4
	}

	public int M
	{
		 get { } //Length: 4
	}

	[Obsolete("Use 'Order' property instead")]
	public BigInteger N
	{
		 get { } //Length: 5
	}

	public F2mCurve(int m, int k, BigInteger a, BigInteger b) { }

	public F2mCurve(int m, int k, BigInteger a, BigInteger b, BigInteger order, BigInteger cofactor) { }

	public F2mCurve(int m, int k1, int k2, int k3, BigInteger a, BigInteger b) { }

	public F2mCurve(int m, int k1, int k2, int k3, BigInteger a, BigInteger b, BigInteger order, BigInteger cofactor) { }

	protected F2mCurve(int m, int k1, int k2, int k3, ECFieldElement a, ECFieldElement b, BigInteger order, BigInteger cofactor) { }

	protected virtual ECCurve CloneCurve() { }

	protected virtual ECMultiplier CreateDefaultMultiplier() { }

	protected private virtual ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression) { }

	protected private virtual ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression) { }

	public virtual ECFieldElement FromBigInteger(BigInteger x) { }

	public virtual int get_FieldSize() { }

	public BigInteger get_H() { }

	public virtual ECPoint get_Infinity() { }

	public int get_K1() { }

	public int get_K2() { }

	public int get_K3() { }

	public int get_M() { }

	public BigInteger get_N() { }

	public bool IsTrinomial() { }

	public virtual bool SupportsCoordinateSystem(int coord) { }

}
