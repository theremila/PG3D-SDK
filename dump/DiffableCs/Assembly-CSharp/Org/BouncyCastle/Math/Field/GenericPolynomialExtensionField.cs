namespace Org.BouncyCastle.Math.Field;

internal class GenericPolynomialExtensionField : IPolynomialExtensionField, IExtensionField, IFiniteField
{
	protected readonly IFiniteField subfield; //Field offset: 0x10
	protected readonly IPolynomial minimalPolynomial; //Field offset: 0x18

	public override BigInteger Characteristic
	{
		 get { } //Length: 70
	}

	public override int Degree
	{
		 get { } //Length: 70
	}

	public override int Dimension
	{
		 get { } //Length: 124
	}

	public override IPolynomial MinimalPolynomial
	{
		 get { } //Length: 5
	}

	public override IFiniteField Subfield
	{
		 get { } //Length: 5
	}

	internal GenericPolynomialExtensionField(IFiniteField subfield, IPolynomial polynomial) { }

	public virtual bool Equals(object obj) { }

	public override BigInteger get_Characteristic() { }

	public override int get_Degree() { }

	public override int get_Dimension() { }

	public override IPolynomial get_MinimalPolynomial() { }

	public override IFiniteField get_Subfield() { }

	public virtual int GetHashCode() { }

}
