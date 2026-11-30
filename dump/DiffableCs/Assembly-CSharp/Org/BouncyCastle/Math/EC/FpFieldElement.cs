namespace Org.BouncyCastle.Math.EC;

public class FpFieldElement : ECFieldElement
{
	private readonly BigInteger q; //Field offset: 0x10
	private readonly BigInteger r; //Field offset: 0x18
	private readonly BigInteger x; //Field offset: 0x20

	public virtual string FieldName
	{
		 get { } //Length: 44
	}

	public virtual int FieldSize
	{
		 get { } //Length: 29
	}

	public BigInteger Q
	{
		 get { } //Length: 5
	}

	public FpFieldElement(BigInteger q, BigInteger x) { }

	internal FpFieldElement(BigInteger q, BigInteger r, BigInteger x) { }

	public virtual ECFieldElement Add(ECFieldElement b) { }

	public virtual ECFieldElement AddOne() { }

	internal static BigInteger CalculateResidue(BigInteger p) { }

	private ECFieldElement CheckSqrt(ECFieldElement z) { }

	public virtual ECFieldElement Divide(ECFieldElement b) { }

	public virtual bool Equals(object obj) { }

	public override bool Equals(FpFieldElement other) { }

	public virtual string get_FieldName() { }

	public virtual int get_FieldSize() { }

	public BigInteger get_Q() { }

	public virtual int GetHashCode() { }

	public virtual ECFieldElement Invert() { }

	private BigInteger[] LucasSequence(BigInteger P, BigInteger Q, BigInteger k) { }

	protected override BigInteger ModAdd(BigInteger x1, BigInteger x2) { }

	protected override BigInteger ModDouble(BigInteger x) { }

	protected override BigInteger ModHalf(BigInteger x) { }

	protected override BigInteger ModHalfAbs(BigInteger x) { }

	protected override BigInteger ModInverse(BigInteger x) { }

	protected override BigInteger ModMult(BigInteger x1, BigInteger x2) { }

	protected override BigInteger ModReduce(BigInteger x) { }

	protected override BigInteger ModSubtract(BigInteger x1, BigInteger x2) { }

	public virtual ECFieldElement Multiply(ECFieldElement b) { }

	public virtual ECFieldElement MultiplyMinusProduct(ECFieldElement b, ECFieldElement x, ECFieldElement y) { }

	public virtual ECFieldElement MultiplyPlusProduct(ECFieldElement b, ECFieldElement x, ECFieldElement y) { }

	public virtual ECFieldElement Negate() { }

	public virtual ECFieldElement Sqrt() { }

	public virtual ECFieldElement Square() { }

	public virtual ECFieldElement SquareMinusProduct(ECFieldElement x, ECFieldElement y) { }

	public virtual ECFieldElement SquarePlusProduct(ECFieldElement x, ECFieldElement y) { }

	public virtual ECFieldElement Subtract(ECFieldElement b) { }

	public virtual BigInteger ToBigInteger() { }

}
