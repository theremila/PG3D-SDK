namespace Org.BouncyCastle.Math.EC.Custom.Djb;

internal class Curve25519FieldElement : ECFieldElement
{
	public static readonly BigInteger Q; //Field offset: 0x0
	private static readonly UInt32[] PRECOMP_POW2; //Field offset: 0x8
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

	private static Curve25519FieldElement() { }

	protected private Curve25519FieldElement(UInt32[] x) { }

	public Curve25519FieldElement(BigInteger x) { }

	public Curve25519FieldElement() { }

	public virtual ECFieldElement Add(ECFieldElement b) { }

	public virtual ECFieldElement AddOne() { }

	public virtual ECFieldElement Divide(ECFieldElement b) { }

	public override bool Equals(Curve25519FieldElement other) { }

	public virtual bool Equals(ECFieldElement other) { }

	public virtual bool Equals(object obj) { }

	public virtual string get_FieldName() { }

	public virtual int get_FieldSize() { }

	public virtual bool get_IsOne() { }

	public virtual bool get_IsZero() { }

	public virtual int GetHashCode() { }

	public virtual ECFieldElement Invert() { }

	public virtual ECFieldElement Multiply(ECFieldElement b) { }

	public virtual ECFieldElement Negate() { }

	public virtual ECFieldElement Sqrt() { }

	public virtual ECFieldElement Square() { }

	public virtual ECFieldElement Subtract(ECFieldElement b) { }

	public virtual bool TestBitZero() { }

	public virtual BigInteger ToBigInteger() { }

}
