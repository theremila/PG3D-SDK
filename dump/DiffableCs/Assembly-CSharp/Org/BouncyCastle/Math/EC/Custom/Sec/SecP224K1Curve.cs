namespace Org.BouncyCastle.Math.EC.Custom.Sec;

internal class SecP224K1Curve : AbstractFpCurve
{
	public static readonly BigInteger q; //Field offset: 0x0
	private const int SECP224K1_DEFAULT_COORDS; //Field offset: 0x0
	protected readonly SecP224K1Point m_infinity; //Field offset: 0x50

	public virtual int FieldSize
	{
		 get { } //Length: 94
	}

	public virtual ECPoint Infinity
	{
		 get { } //Length: 5
	}

	public override BigInteger Q
	{
		 get { } //Length: 78
	}

	private static SecP224K1Curve() { }

	public SecP224K1Curve() { }

	protected virtual ECCurve CloneCurve() { }

	protected private virtual ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression) { }

	protected private virtual ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression) { }

	public virtual ECFieldElement FromBigInteger(BigInteger x) { }

	public virtual int get_FieldSize() { }

	public virtual ECPoint get_Infinity() { }

	public override BigInteger get_Q() { }

	public virtual bool SupportsCoordinateSystem(int coord) { }

}
