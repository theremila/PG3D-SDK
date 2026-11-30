namespace Org.BouncyCastle.Math.EC.Custom.Sec;

internal class SecT571R1Curve : AbstractF2mCurve
{
	private const int SecT571R1_DEFAULT_COORDS; //Field offset: 0x0
	internal static readonly SecT571FieldElement SecT571R1_B; //Field offset: 0x0
	internal static readonly SecT571FieldElement SecT571R1_B_SQRT; //Field offset: 0x8
	protected readonly SecT571R1Point m_infinity; //Field offset: 0x58

	public virtual int FieldSize
	{
		 get { } //Length: 6
	}

	public virtual ECPoint Infinity
	{
		 get { } //Length: 5
	}

	public virtual bool IsKoblitz
	{
		 get { } //Length: 3
	}

	public override bool IsTrinomial
	{
		 get { } //Length: 3
	}

	public override int K1
	{
		 get { } //Length: 6
	}

	public override int K2
	{
		 get { } //Length: 6
	}

	public override int K3
	{
		 get { } //Length: 6
	}

	public override int M
	{
		 get { } //Length: 6
	}

	private static SecT571R1Curve() { }

	public SecT571R1Curve() { }

	protected virtual ECCurve CloneCurve() { }

	protected private virtual ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression) { }

	protected private virtual ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression) { }

	public virtual ECFieldElement FromBigInteger(BigInteger x) { }

	public virtual int get_FieldSize() { }

	public virtual ECPoint get_Infinity() { }

	public virtual bool get_IsKoblitz() { }

	public override bool get_IsTrinomial() { }

	public override int get_K1() { }

	public override int get_K2() { }

	public override int get_K3() { }

	public override int get_M() { }

	public virtual bool SupportsCoordinateSystem(int coord) { }

}
