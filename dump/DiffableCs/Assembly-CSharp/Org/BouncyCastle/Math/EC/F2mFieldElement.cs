namespace Org.BouncyCastle.Math.EC;

public class F2mFieldElement : ECFieldElement
{
	public const int Gnb; //Field offset: 0x0
	public const int Tpb; //Field offset: 0x0
	public const int Ppb; //Field offset: 0x0
	private int representation; //Field offset: 0x10
	private int m; //Field offset: 0x14
	private Int32[] ks; //Field offset: 0x18
	private LongArray x; //Field offset: 0x20

	public virtual int BitLength
	{
		 get { } //Length: 29
	}

	public virtual string FieldName
	{
		 get { } //Length: 44
	}

	public virtual int FieldSize
	{
		 get { } //Length: 4
	}

	public virtual bool IsOne
	{
		 get { } //Length: 29
	}

	public virtual bool IsZero
	{
		 get { } //Length: 29
	}

	public int K1
	{
		 get { } //Length: 38
	}

	public int K2
	{
		 get { } //Length: 51
	}

	public int K3
	{
		 get { } //Length: 51
	}

	public int M
	{
		 get { } //Length: 4
	}

	public int Representation
	{
		 get { } //Length: 4
	}

	public F2mFieldElement(int m, int k1, int k2, int k3, BigInteger x) { }

	public F2mFieldElement(int m, int k, BigInteger x) { }

	private F2mFieldElement(int m, Int32[] ks, LongArray x) { }

	public virtual ECFieldElement Add(ECFieldElement b) { }

	public virtual ECFieldElement AddOne() { }

	public static void CheckFieldElements(ECFieldElement a, ECFieldElement b) { }

	public virtual ECFieldElement Divide(ECFieldElement b) { }

	public override bool Equals(F2mFieldElement other) { }

	public virtual bool Equals(object obj) { }

	public virtual int get_BitLength() { }

	public virtual string get_FieldName() { }

	public virtual int get_FieldSize() { }

	public virtual bool get_IsOne() { }

	public virtual bool get_IsZero() { }

	public int get_K1() { }

	public int get_K2() { }

	public int get_K3() { }

	public int get_M() { }

	public int get_Representation() { }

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
