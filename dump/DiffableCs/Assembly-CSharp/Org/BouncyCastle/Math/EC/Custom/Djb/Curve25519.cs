namespace Org.BouncyCastle.Math.EC.Custom.Djb;

internal class Curve25519 : AbstractFpCurve
{
	public static readonly BigInteger q; //Field offset: 0x0
	private const int Curve25519_DEFAULT_COORDS; //Field offset: 0x0
	protected readonly Curve25519Point m_infinity; //Field offset: 0x50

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

	private static Curve25519() { }

	public Curve25519() { }

	protected virtual ECCurve CloneCurve() { }

	protected private virtual ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression) { }

	protected private virtual ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression) { }

	public virtual ECFieldElement FromBigInteger(BigInteger x) { }

	public virtual int get_FieldSize() { }

	public virtual ECPoint get_Infinity() { }

	public override BigInteger get_Q() { }

	public virtual bool SupportsCoordinateSystem(int coord) { }

}
