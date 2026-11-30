namespace Org.BouncyCastle.Math.EC.Abc;

internal class SimpleBigDecimal
{
	private readonly BigInteger bigInt; //Field offset: 0x10
	private readonly int scale; //Field offset: 0x18

	public int IntValue
	{
		 get { } //Length: 51
	}

	public long LongValue
	{
		 get { } //Length: 51
	}

	public int Scale
	{
		 get { } //Length: 4
	}

	public SimpleBigDecimal(BigInteger bigInt, int scale) { }

	private SimpleBigDecimal(SimpleBigDecimal limBigDec) { }

	public SimpleBigDecimal Add(SimpleBigDecimal b) { }

	public SimpleBigDecimal Add(BigInteger b) { }

	public SimpleBigDecimal AdjustScale(int newScale) { }

	private void CheckScale(SimpleBigDecimal b) { }

	public int CompareTo(BigInteger val) { }

	public int CompareTo(SimpleBigDecimal val) { }

	public SimpleBigDecimal Divide(SimpleBigDecimal b) { }

	public SimpleBigDecimal Divide(BigInteger b) { }

	public virtual bool Equals(object obj) { }

	public BigInteger Floor() { }

	public int get_IntValue() { }

	public long get_LongValue() { }

	public int get_Scale() { }

	public virtual int GetHashCode() { }

	public static SimpleBigDecimal GetInstance(BigInteger val, int scale) { }

	public SimpleBigDecimal Multiply(BigInteger b) { }

	public SimpleBigDecimal Multiply(SimpleBigDecimal b) { }

	public SimpleBigDecimal Negate() { }

	public BigInteger Round() { }

	public SimpleBigDecimal ShiftLeft(int n) { }

	public SimpleBigDecimal Subtract(BigInteger b) { }

	public SimpleBigDecimal Subtract(SimpleBigDecimal b) { }

	public virtual string ToString() { }

}
