namespace Org.BouncyCastle.Math.EC;

public abstract class ECPoint
{
	protected static ECFieldElement[] EMPTY_ZS; //Field offset: 0x0
	protected private readonly ECCurve m_curve; //Field offset: 0x10
	protected private readonly ECFieldElement m_x; //Field offset: 0x18
	protected private readonly ECFieldElement m_y; //Field offset: 0x20
	protected private readonly ECFieldElement[] m_zs; //Field offset: 0x28
	protected private readonly bool m_withCompression; //Field offset: 0x30
	protected private IDictionary m_preCompTable; //Field offset: 0x38

	public override ECFieldElement AffineXCoord
	{
		 get { } //Length: 56
	}

	public override ECFieldElement AffineYCoord
	{
		 get { } //Length: 56
	}

	protected private abstract bool CompressionYTilde
	{
		private get { } //Length: 0
	}

	public override ECCurve Curve
	{
		 get { } //Length: 5
	}

	protected override int CurveCoordinateSystem
	{
		 get { } //Length: 34
	}

	public bool IsCompressed
	{
		 get { } //Length: 5
	}

	public bool IsInfinity
	{
		 get { } //Length: 19
	}

	protected private ECFieldElement RawXCoord
	{
		private get { } //Length: 5
	}

	protected private ECFieldElement RawYCoord
	{
		private get { } //Length: 5
	}

	protected private ECFieldElement[] RawZCoords
	{
		private get { } //Length: 5
	}

	[Obsolete("Use AffineXCoord, or Normalize() and XCoord, instead")]
	public override ECFieldElement X
	{
		 get { } //Length: 60
	}

	public override ECFieldElement XCoord
	{
		 get { } //Length: 5
	}

	[Obsolete("Use AffineYCoord, or Normalize() and YCoord, instead")]
	public override ECFieldElement Y
	{
		 get { } //Length: 60
	}

	public override ECFieldElement YCoord
	{
		 get { } //Length: 5
	}

	private static ECPoint() { }

	protected ECPoint(ECCurve curve, ECFieldElement x, ECFieldElement y, bool withCompression) { }

	internal ECPoint(ECCurve curve, ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression) { }

	public abstract ECPoint Add(ECPoint b) { }

	protected override void CheckNormalized() { }

	protected override ECPoint CreateScaledPoint(ECFieldElement sx, ECFieldElement sy) { }

	protected abstract ECPoint Detach() { }

	public virtual bool Equals(object obj) { }

	public override bool Equals(ECPoint other) { }

	public override ECFieldElement get_AffineXCoord() { }

	public override ECFieldElement get_AffineYCoord() { }

	protected private abstract bool get_CompressionYTilde() { }

	public override ECCurve get_Curve() { }

	protected override int get_CurveCoordinateSystem() { }

	public bool get_IsCompressed() { }

	public bool get_IsInfinity() { }

	protected private ECFieldElement get_RawXCoord() { }

	protected private ECFieldElement get_RawYCoord() { }

	protected private ECFieldElement[] get_RawZCoords() { }

	public override ECFieldElement get_X() { }

	public override ECFieldElement get_XCoord() { }

	public override ECFieldElement get_Y() { }

	public override ECFieldElement get_YCoord() { }

	public ECPoint GetDetachedPoint() { }

	public abstract Byte[] GetEncoded(bool compressed) { }

	public override Byte[] GetEncoded() { }

	public virtual int GetHashCode() { }

	protected static ECFieldElement[] GetInitialZCoords(ECCurve curve) { }

	public override ECFieldElement GetZCoord(int index) { }

	public override ECFieldElement[] GetZCoords() { }

	public override bool IsNormalized() { }

	public bool IsValid() { }

	public abstract ECPoint Multiply(BigInteger b) { }

	public abstract ECPoint Negate() { }

	public override ECPoint Normalize() { }

	internal override ECPoint Normalize(ECFieldElement zInv) { }

	protected private bool SatisfiesCofactor() { }

	protected abstract bool SatisfiesCurveEquation() { }

	public override ECPoint ScaleX(ECFieldElement scale) { }

	public override ECPoint ScaleY(ECFieldElement scale) { }

	public abstract ECPoint Subtract(ECPoint b) { }

	public override ECPoint ThreeTimes() { }

	public override ECPoint TimesPow2(int e) { }

	public virtual string ToString() { }

	public abstract ECPoint Twice() { }

	public override ECPoint TwicePlus(ECPoint b) { }

}
