namespace Org.BouncyCastle.Math.EC.Custom.Sec;

internal class SecT113FieldElement : ECFieldElement
{
	protected private readonly UInt64[] x; //Field offset: 0x10

	public virtual string FieldName
	{
		 get { } //Length: 44
	}

	public virtual int FieldSize
	{
		 get { } //Length: 6
	}

	public virtual bool IsOne
	{
		 get { } //Length: 11
	}

	public virtual bool IsZero
	{
		 get { } //Length: 11
	}

	public override int K1
	{
		 get { } //Length: 6
	}

	public override int K2
	{
		 get { } //Length: 3
	}

	public override int K3
	{
		 get { } //Length: 3
	}

	public override int M
	{
		 get { } //Length: 6
	}

	public override int Representation
	{
		 get { } //Length: 6
	}

	public SecT113FieldElement(BigInteger x) { }

	public SecT113FieldElement() { }

	protected private SecT113FieldElement(UInt64[] x) { }

	public virtual ECFieldElement Add(ECFieldElement b) { }

	public virtual ECFieldElement AddOne() { }

	public virtual ECFieldElement Divide(ECFieldElement b) { }

	public override bool Equals(SecT113FieldElement other) { }

	public virtual bool Equals(ECFieldElement other) { }

	public virtual bool Equals(object obj) { }

	public virtual string get_FieldName() { }

	public virtual int get_FieldSize() { }

	public virtual bool get_IsOne() { }

	public virtual bool get_IsZero() { }

	public override int get_K1() { }

	public override int get_K2() { }

	public override int get_K3() { }

	public override int get_M() { }

	public override int get_Representation() { }

	public virtual int GetHashCode() { }

	public virtual ECFieldElement Invert() { }

	public virtual ECFieldElement Multiply(ECFieldElement b) { }

	public virtual ECFieldElement MultiplyMinusProduct(ECFieldElement b, ECFieldElement x, ECFieldElement y) { }

	public virtual ECFieldElement MultiplyPlusProduct(ECFieldElement b, ECFieldElement x, ECFieldElement y) { }

	public virtual ECFieldElement Negate() { }

	public virtual ECFieldElement Sqrt() { }

	public virtual ECFieldElement Square() { }

	public virtual ECFieldElement SquareMinusProduct(ECFieldElement x, ECFieldElement y) { }

	public virtual ECFieldElement SquarePlusProduct(ECFieldElement x, ECFieldElement y) { }

	public virtual ECFieldElement SquarePow(int pow) { }

	public virtual ECFieldElement Subtract(ECFieldElement b) { }

	public virtual bool TestBitZero() { }

	public virtual BigInteger ToBigInteger() { }

}
