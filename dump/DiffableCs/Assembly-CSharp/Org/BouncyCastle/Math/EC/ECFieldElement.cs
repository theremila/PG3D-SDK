namespace Org.BouncyCastle.Math.EC;

public abstract class ECFieldElement
{

	public override int BitLength
	{
		 get { } //Length: 47
	}

	public abstract string FieldName
	{
		 get { } //Length: 0
	}

	public abstract int FieldSize
	{
		 get { } //Length: 0
	}

	public override bool IsOne
	{
		 get { } //Length: 34
	}

	public override bool IsZero
	{
		 get { } //Length: 45
	}

	protected ECFieldElement() { }

	public abstract ECFieldElement Add(ECFieldElement b) { }

	public abstract ECFieldElement AddOne() { }

	public abstract ECFieldElement Divide(ECFieldElement b) { }

	public override bool Equals(ECFieldElement other) { }

	public virtual bool Equals(object obj) { }

	public override int get_BitLength() { }

	public abstract string get_FieldName() { }

	public abstract int get_FieldSize() { }

	public override bool get_IsOne() { }

	public override bool get_IsZero() { }

	public override Byte[] GetEncoded() { }

	public virtual int GetHashCode() { }

	public abstract ECFieldElement Invert() { }

	public abstract ECFieldElement Multiply(ECFieldElement b) { }

	public override ECFieldElement MultiplyMinusProduct(ECFieldElement b, ECFieldElement x, ECFieldElement y) { }

	public override ECFieldElement MultiplyPlusProduct(ECFieldElement b, ECFieldElement x, ECFieldElement y) { }

	public abstract ECFieldElement Negate() { }

	public abstract ECFieldElement Sqrt() { }

	public abstract ECFieldElement Square() { }

	public override ECFieldElement SquareMinusProduct(ECFieldElement x, ECFieldElement y) { }

	public override ECFieldElement SquarePlusProduct(ECFieldElement x, ECFieldElement y) { }

	public override ECFieldElement SquarePow(int pow) { }

	public abstract ECFieldElement Subtract(ECFieldElement b) { }

	public override bool TestBitZero() { }

	public abstract BigInteger ToBigInteger() { }

	public virtual string ToString() { }

}
