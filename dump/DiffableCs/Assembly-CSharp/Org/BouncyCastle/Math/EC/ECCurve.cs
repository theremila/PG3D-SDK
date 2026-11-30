namespace Org.BouncyCastle.Math.EC;

public abstract class ECCurve
{
	internal class Config
	{
		protected ECCurve outer; //Field offset: 0x10
		protected int coord; //Field offset: 0x18
		protected ECEndomorphism endomorphism; //Field offset: 0x20
		protected ECMultiplier multiplier; //Field offset: 0x28

		internal Config(ECCurve outer, int coord, ECEndomorphism endomorphism, ECMultiplier multiplier) { }

		public ECCurve Create() { }

		public Config SetCoordinateSystem(int coord) { }

		public Config SetEndomorphism(ECEndomorphism endomorphism) { }

		public Config SetMultiplier(ECMultiplier multiplier) { }

	}

	public const int COORD_AFFINE; //Field offset: 0x0
	public const int COORD_HOMOGENEOUS; //Field offset: 0x0
	public const int COORD_JACOBIAN; //Field offset: 0x0
	public const int COORD_JACOBIAN_CHUDNOVSKY; //Field offset: 0x0
	public const int COORD_JACOBIAN_MODIFIED; //Field offset: 0x0
	public const int COORD_LAMBDA_AFFINE; //Field offset: 0x0
	public const int COORD_LAMBDA_PROJECTIVE; //Field offset: 0x0
	public const int COORD_SKEWED; //Field offset: 0x0
	protected readonly IFiniteField m_field; //Field offset: 0x10
	protected ECFieldElement m_a; //Field offset: 0x18
	protected ECFieldElement m_b; //Field offset: 0x20
	protected BigInteger m_order; //Field offset: 0x28
	protected BigInteger m_cofactor; //Field offset: 0x30
	protected int m_coord; //Field offset: 0x38
	protected ECEndomorphism m_endomorphism; //Field offset: 0x40
	protected ECMultiplier m_multiplier; //Field offset: 0x48

	public override ECFieldElement A
	{
		 get { } //Length: 5
	}

	public override ECFieldElement B
	{
		 get { } //Length: 5
	}

	public override BigInteger Cofactor
	{
		 get { } //Length: 5
	}

	public override int CoordinateSystem
	{
		 get { } //Length: 4
	}

	public override IFiniteField Field
	{
		 get { } //Length: 5
	}

	public abstract int FieldSize
	{
		 get { } //Length: 0
	}

	public abstract ECPoint Infinity
	{
		 get { } //Length: 0
	}

	public override BigInteger Order
	{
		 get { } //Length: 5
	}

	protected ECCurve(IFiniteField field) { }

	protected override void CheckPoint(ECPoint point) { }

	protected override void CheckPoints(ECPoint[] points) { }

	protected override void CheckPoints(ECPoint[] points, int off, int len) { }

	protected abstract ECCurve CloneCurve() { }

	public override Config Configure() { }

	protected override ECMultiplier CreateDefaultMultiplier() { }

	public override ECPoint CreatePoint(BigInteger x, BigInteger y) { }

	public override ECPoint CreatePoint(BigInteger x, BigInteger y, bool withCompression) { }

	protected private abstract ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression) { }

	protected private abstract ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression) { }

	public override ECPoint DecodePoint(Byte[] encoded) { }

	protected abstract ECPoint DecompressPoint(int yTilde, BigInteger X1) { }

	public override bool Equals(ECCurve other) { }

	public virtual bool Equals(object obj) { }

	public abstract ECFieldElement FromBigInteger(BigInteger x) { }

	public override ECFieldElement get_A() { }

	public override ECFieldElement get_B() { }

	public override BigInteger get_Cofactor() { }

	public override int get_CoordinateSystem() { }

	public override IFiniteField get_Field() { }

	public abstract int get_FieldSize() { }

	public abstract ECPoint get_Infinity() { }

	public override BigInteger get_Order() { }

	public static Int32[] GetAllCoordinateSystems() { }

	public override ECEndomorphism GetEndomorphism() { }

	public virtual int GetHashCode() { }

	public override ECMultiplier GetMultiplier() { }

	public override PreCompInfo GetPreCompInfo(ECPoint point, string name) { }

	public override ECPoint ImportPoint(ECPoint p) { }

	public abstract bool IsValidFieldElement(BigInteger x) { }

	public override void NormalizeAll(ECPoint[] points, int off, int len, ECFieldElement iso) { }

	public override void NormalizeAll(ECPoint[] points) { }

	public override void SetPreCompInfo(ECPoint point, string name, PreCompInfo preCompInfo) { }

	public override bool SupportsCoordinateSystem(int coord) { }

	public override ECPoint ValidatePoint(BigInteger x, BigInteger y, bool withCompression) { }

	public override ECPoint ValidatePoint(BigInteger x, BigInteger y) { }

}
