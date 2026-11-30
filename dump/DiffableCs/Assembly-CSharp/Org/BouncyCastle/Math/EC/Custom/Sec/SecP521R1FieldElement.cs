namespace Org.BouncyCastle.Math.EC.Custom.Sec;

internal class SecP521R1FieldElement : ECFieldElement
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
		 get { } //Length: 17
	}

	public virtual bool IsZero
	{
		 get { } //Length: 17
	}

	private static SecP521R1FieldElement() { }

	protected private SecP521R1FieldElement(UInt32[] x) { }

	public SecP521R1FieldElement(BigInteger x) { }

	public SecP521R1FieldElement() { }

	public virtual ECFieldElement Add(ECFieldElement b) { }

	public virtual ECFieldElement AddOne() { }

	public virtual ECFieldElement Divide(ECFieldElement b) { }

	public override bool Equals(SecP521R1FieldElement other) { }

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
