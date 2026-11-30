namespace Org.BouncyCastle.Math.Field;

public interface IPolynomialExtensionField : IExtensionField, IFiniteField
{

	public IPolynomial MinimalPolynomial
	{
		 get { } //Length: 0
	}

	public IPolynomial get_MinimalPolynomial() { }

}
