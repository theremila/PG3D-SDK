namespace Org.BouncyCastle.Math.Field;

internal class GF2Polynomial : IPolynomial
{
	protected readonly Int32[] exponents; //Field offset: 0x10

	public override int Degree
	{
		 get { } //Length: 48
	}

	internal GF2Polynomial(Int32[] exponents) { }

	public virtual bool Equals(object obj) { }

	public override int get_Degree() { }

	public override Int32[] GetExponentsPresent() { }

	public virtual int GetHashCode() { }

}
