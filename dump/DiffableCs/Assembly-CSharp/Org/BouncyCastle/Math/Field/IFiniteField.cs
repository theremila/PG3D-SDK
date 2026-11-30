namespace Org.BouncyCastle.Math.Field;

public interface IFiniteField
{

	public BigInteger Characteristic
	{
		 get { } //Length: 0
	}

	public int Dimension
	{
		 get { } //Length: 0
	}

	public BigInteger get_Characteristic() { }

	public int get_Dimension() { }

}
