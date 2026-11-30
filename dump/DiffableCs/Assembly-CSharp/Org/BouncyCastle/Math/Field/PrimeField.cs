namespace Org.BouncyCastle.Math.Field;

internal class PrimeField : IFiniteField
{
	protected readonly BigInteger characteristic; //Field offset: 0x10

	public override BigInteger Characteristic
	{
		 get { } //Length: 5
	}

	public override int Dimension
	{
		 get { } //Length: 6
	}

	internal PrimeField(BigInteger characteristic) { }

	public virtual bool Equals(object obj) { }

	public override BigInteger get_Characteristic() { }

	public override int get_Dimension() { }

	public virtual int GetHashCode() { }

}
