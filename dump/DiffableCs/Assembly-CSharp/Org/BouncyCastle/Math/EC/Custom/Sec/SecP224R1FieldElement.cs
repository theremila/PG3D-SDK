namespace Org.BouncyCastle.Math.EC.Custom.Sec;

internal class SecP224R1FieldElement : ECFieldElement
{
	public static readonly BigInteger Q; //Field offset: 0x0
	protected private readonly UInt32[] x; //Field offset: 0x10

	public virtual string FieldName
	{
		 get { } //Length: 44
	}

	public virtual int FieldSize
	{
		 get { } //Length: 94
	}

	public virtual bool IsOne
	{
		 get { } //Length: 11
	}

	public virtual bool IsZero
	{
		 get { } //Length: 11
	}

	private static SecP224R1FieldElement() { }

	protected private SecP224R1FieldElement(UInt32[] x) { }

	public SecP224R1FieldElement(BigInteger x) { }

	public SecP224R1FieldElement() { }

	public virtual ECFieldElement Add(ECFieldElement b) { }

	public virtual ECFieldElement AddOne() { }

	public virtual ECFieldElement Divide(ECFieldElement b) { }

	public override bool Equals(SecP224R1FieldElement other) { }

	public virtual bool Equals(ECFieldElement other) { }

	public virtual bool Equals(object obj) { }

	public virtual string get_FieldName() { }

	public virtual int get_FieldSize() { }

	public virtual bool get_IsOne() { }

	public virtual bool get_IsZero() { }

	public virtual int GetHashCode() { }

	public virtual ECFieldElement Invert() { }

	private static bool IsSquare(UInt32[] x) { }

	public virtual ECFieldElement Multiply(ECFieldElement b) { }

	public virtual ECFieldElement Negate() { }

	private static void RM(UInt32[] nc, UInt32[] d0, UInt32[] e0, UInt32[] d1, UInt32[] e1, UInt32[] f1, UInt32[] t) { }

	private static void RP(UInt32[] nc, UInt32[] d1, UInt32[] e1, UInt32[] f1, UInt32[] t) { }

	private static void RS(UInt32[] d, UInt32[] e, UInt32[] f, UInt32[] t) { }

	public virtual ECFieldElement Sqrt() { }

	public virtual ECFieldElement Square() { }

	public virtual ECFieldElement Subtract(ECFieldElement b) { }

	public virtual bool TestBitZero() { }

	public virtual BigInteger ToBigInteger() { }

	private static bool TrySqrt(UInt32[] nc, UInt32[] r, UInt32[] t) { }

}
