namespace Org.BouncyCastle.Math.Field;

public interface IExtensionField : IFiniteField
{

	public int Degree
	{
		 get { } //Length: 0
	}

	public IFiniteField Subfield
	{
		 get { } //Length: 0
	}

	public int get_Degree() { }

	public IFiniteField get_Subfield() { }

}
